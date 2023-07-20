using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using UnityEditor;

namespace ExcelToUnity
{
    public class DataTableGenerator : Editor
    {
        private const string luaTag = "LUA";
        private const string csTag = "CS";

        private const string prefix = "DT";
        
        private const string sourceDir = "../Design/configs";
        private const string outDir = "./Assets/DataTables";

        private static List<string> txtFiles;
        
        [MenuItem("Tools/ExcelToUnity ^#E", false, 5)]
        static void Generate()
        {
            if (!Directory.Exists(sourceDir))
            {
                LogUtil.Error("Excel资源路径不存在：" + sourceDir);
                return;
            }
            
            if (!Directory.Exists(outDir))
            {
                LogUtil.Error("Excel输出路径不存在：" + outDir);
                return;
            }

            CreateAssets(sourceDir, outDir);
        }

        private static void CreateAssets(string sourceDir, string outDir)
        {
            try
            {
                DeleteFiles(outDir);

                txtFiles = new List<string>();
                List<string> fileNames = ReadExcelToAssets(sourceDir);
                int index = 0;
                int count = fileNames.Count;
                foreach (string fileName in fileNames)
                {
                    ++index;
                    EditorUtility.DisplayProgressBar("表格转换中...", string.Format("({0}/{1}) ", index, count),
                        (float)index / count);

                    List<DataTable> tabs = ReadExcel(fileName);
                    foreach (DataTable data in tabs)
                    {
                        CreateAsset(data);
                    }
                }

                CreateCS();

                LogUtil.Debug("ExcelToUnity Finished!");
            }
            catch (Exception ex)
            {
                LogUtil.Error(ex.ToString());
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        private static void DeleteFiles(string outDir)
        {
            string[] files = Directory.GetFiles(outDir);
            foreach (string fls in files)
            {
                if (fls.EndsWith(".txt"))
                {
                    File.Delete(fls);
                }
            }

            //string[] dirs = Directory.GetDirectories(outDir);
            //foreach (string ds in dirs)
            //{
            //    DirectoryInfo dInfo = new DirectoryInfo(ds);
            //    DeleteFile(dInfo.FullName);
            //}
        }

        private static List<string> ReadExcelToAssets(string file)
        {
            List<string> list = new List<string>();
            string[] files = Directory.GetFiles(file);
            foreach (string str in files)
            {
                string fileName = str.Replace("\\", "/");
                if ((fileName.EndsWith(".xls") || fileName.EndsWith(".xlsx")) && !Path.GetFileName(fileName).StartsWith("~$"))
                {
                    list.Add(fileName);
                }
            }
            return list;
        }

        private static List<DataTable> ReadExcel(string excelFilePath)
        {
            List<DataTable> list = new List<DataTable>();
            try
            {
                DataSet result = NPOIClass.ExcelToDataSet(excelFilePath);

                if (result != null && result.Tables.Count > 0)
                {
                    DataTable data = result.Tables[0];  //只取第一个工作表

                    if (data != null && data.Rows.Count > 4 && data.Columns.Count > 1)
                    {
                        string tag = data.Rows[0][0] as string;
                        if (tag != null && (tag == luaTag || tag == csTag))
                        {
                            list.Add(data);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                LogUtil.Error(string.Format("{0} {1}", excelFilePath, ex.ToString()));
            }
            return list;

        }

        private static void CreateAsset(DataTable data)
        {
            if (data == null
               || data.Rows.Count < 5
               || data.Columns.Count < 2
               || string.IsNullOrEmpty(data.TableName))
            {
                return;
            }

            LogUtil.Debug(data.TableName + "---Rows:" + data.Rows.Count + "---Columns:" + data.Columns.Count);

            string tag = data.Rows[0][0] as string;
            if(tag == luaTag)
            {
                string tbName = "DT" + data.TableName;
                string path = Path.Combine(outDir, tbName + ".lua");
                CreateLua(data, path, tbName);
            }
            else
            {
                txtFiles.Add(data.TableName);
                string path = Path.Combine(outDir, data.TableName + ".txt");
                CreateTxt(data, path);
            }
        }

        private static void CreateLua(DataTable data, string path, string tbName)
        {
            StringBuilder luaStr = new StringBuilder();
            BeginDes(luaStr, data.Rows[0][1].ToString());
            luaStr.AppendLine();
            luaStr.AppendLine("local Data = {");

            DataRow nameRow = data.Rows[1];
            DataRow typeRow = data.Rows[2];

            for (int i = 4; i < data.Rows.Count; i++)
            {
                DataRow row = data.Rows[i];

                try
                {
                    if (typeRow[0].ToString() == "int")
                    {
                        luaStr.AppendLine(string.Format("\t[{0}] = {{", int.Parse(row[0].ToString()).ToString()));
                    }
                    else if (typeRow[0].ToString() == "string")
                    {
                        luaStr.AppendLine(string.Format("\t[\"{0}\"] = {{", row[0].ToString()));
                    }
                    else
                    {
                        LogUtil.Error(string.Format("{0} first column must int or string!", data.TableName));
                    }
                }
                catch(Exception ex)
                {
                    LogUtil.Error(string.Format("{0} row:{1}, column:0 {2}", data.TableName, i, ex.ToString()));
                }

                for (int j = 0; j < data.Columns.Count; j++)
                {
                    string name = nameRow[j].ToString();
                    if (string.IsNullOrWhiteSpace(name) || name == "#")
                    {
                        //注释列
                        continue;
                    }

                    object value = row[j];
                    string type = typeRow[j].ToString();

                    if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                    {
                        if (j == 0)
                        {
                            break;
                        }

                        value = GetDefault(type);
                        if (value == null)
                        {
                            LogUtil.Error(string.Format("{0} row:{1}, column:{2} is unknown", data.TableName, i, j));
                        }
                    }

                    try
                    {
                        if (type == "int")
                        {
                            luaStr.AppendLine(string.Format("\t\t{0} = {1},", nameRow[j].ToString(), int.Parse(value.ToString())));
                        }
                        else if (type == "float")
                        {
                            luaStr.AppendLine(string.Format("\t\t{0} = {1},", nameRow[j].ToString(), float.Parse(value.ToString())));
                        }
                        else if (type == "string")
                        {
                            luaStr.AppendLine(string.Format("\t\t{0} = \"{1}\",", nameRow[j].ToString(), value.ToString()));
                        }
                        else if (type == "bool")
                        {
                            luaStr.AppendLine(string.Format("\t\t{0} = {1},", nameRow[j].ToString(), bool.Parse(value.ToString()).ToString().ToLower()));
                        }
                        else if (type == "Vector2")
                        {
                            string[] sps = value.ToString().Split(',');
                            luaStr.AppendLine(string.Format("\t\t{0} = {{", nameRow[j].ToString()));
                            for (int m = 1; m < 3; m++)
                            {
                                luaStr.AppendLine(string.Format("\t\t\t[{0}] = {1},", m, float.Parse(sps[m-1].ToString())));
                            }
                            luaStr.AppendLine("\t\t},");
                        }
                        else if (type == "Vector3")
                        {
                            string[] sps = value.ToString().Split(',');
                            luaStr.AppendLine(string.Format("\t\t{0} = {{", nameRow[j].ToString()));
                            for (int m = 1; m < 4; m++)
                            {
                                luaStr.AppendLine(string.Format("\t\t\t[{0}] = {1},", m, float.Parse(sps[m-1].ToString())));
                            }
                            luaStr.AppendLine("\t\t},");
                        }
                        else if (type == "Color")
                        {
                            string[] sps = value.ToString().Split(',');
                            luaStr.AppendLine(string.Format("\t\t{0} = {{", nameRow[j].ToString()));
                            for (int m = 1; m < 5; m++)
                            {
                                luaStr.AppendLine(string.Format("\t\t\t[{0}] = {1},", m, float.Parse(sps[m-1].ToString())));
                            }
                            luaStr.AppendLine("\t\t},");
                        }
                        else if (type == "Color32")
                        {
                            string[] sps = value.ToString().Split(',');
                            luaStr.AppendLine(string.Format("\t\t{0} = {{", nameRow[j].ToString()));
                            for (int m = 1; m < 5; m++)
                            {
                                luaStr.AppendLine(string.Format("\t\t\t[{0}] = {1},", m, byte.Parse(sps[m-1].ToString())));
                            }
                            luaStr.AppendLine("\t\t},");
                        }
                    }
                    catch(Exception ex)
                    {
                        LogUtil.Error(string.Format("{0} row:{1}, column:{2} {3}", data.TableName, i, j, ex.ToString()));
                    }
                }

                luaStr.AppendLine("\t},");
            }

            luaStr.AppendLine("}");

            luaStr.AppendLine("\n" + tbName + " = Util.Readonly(Data) return " + tbName);

            using (StreamWriter sw = new StreamWriter(path, false, Encoding.UTF8))
            {
                sw.Write(luaStr);
                sw.Flush();
                sw.Close();
            }
        }

        private static void CreateTxt(DataTable data, string path)
        {
            DataRow nameRow = data.Rows[1];
            DataRow typeRow = data.Rows[2];

            StringBuilder firstStr = new StringBuilder();
            firstStr.Append("#\t" + data.Rows[0][1].ToString());
            for (int j = 1; j < data.Columns.Count; j++)
            {
                string name = nameRow[j].ToString();
                if (string.IsNullOrWhiteSpace(name) || name == "#")
                {
                    //注释列
                    continue;
                }
                firstStr.Append("\t ");
            }

            StringBuilder txtStr = new StringBuilder();
            txtStr.AppendLine(firstStr.ToString());

            for (int i = 1; i < data.Rows.Count; i++)
            {
                DataRow row = data.Rows[i];
                StringBuilder rowStr = new StringBuilder();
                bool isValid = true;

                for (int j = 0; j < data.Columns.Count; j++)
                {
                    string name = nameRow[j].ToString();
                    if (string.IsNullOrWhiteSpace(name) || name == "#")
                    {
                        //注释列
                        continue;
                    }

                    object value = row[j];

                    if (i < 4)
                    {
                        if (j == 0)
                        {
                            rowStr.Append("#\t" + value.ToString());
                        }
                        else
                        {
                            rowStr.Append("\t" + value.ToString());
                        }
                    }
                    else
                    {
                        string type = typeRow[j].ToString();

                        if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                        {
                            if (j == 0)
                            {
                                isValid = false;
                                break;
                            }

                            value = GetDefault(type);
                            if (value == null)
                            {
                                LogUtil.Error(string.Format("{0} row:{1}, column:{2} is unknown", data.TableName, i, j));
                            }
                        }

                        rowStr.Append("\t" + value.ToString());
                    }
                }

                if (isValid)
                    txtStr.AppendLine(rowStr.ToString());
            }

            using (StreamWriter sw = new StreamWriter(path, false, Encoding.UTF8))
            {
                sw.Write(txtStr);
                sw.Flush();
                sw.Close();
            }
        }

        private static void CreateCS()
        {
            StringBuilder csStr = new StringBuilder();
            BeginDes(csStr, "DataTableNames");
            csStr.Replace("--[[", "/").Replace("]]", "/");
            csStr.AppendLine();
            csStr.AppendLine("public class DataTableNames");
            csStr.AppendLine("{");
            csStr.AppendLine("   public static readonly string[] Names = new string[]");
            csStr.AppendLine("   {");
            foreach (string item in txtFiles)
            {
                csStr.AppendLine("      \"" + item + "\",");
            }
            csStr.AppendLine("   };");
            csStr.AppendLine("}");

            string path = Path.Combine(outDir, "DataTableNames.cs");
            using (StreamWriter sw = new StreamWriter(path, false, Encoding.UTF8))
            {
                sw.Write(csStr);
                sw.Flush();
                sw.Close();
            }
        }

        private static object GetDefault(string type)
        {
            object value = null;
            if (type == "int")
            {
                value = 0;
            }
            else if (type == "float")
            {
                value = 0;
            }
            else if (type == "string")
            {
                value = "";
            }
            else if (type == "bool")
            {
                value = false;
            }
            else if (type == "Vector2")
            {
                value = "0,0";
            }
            else if (type == "Vector3")
            {
                value = "0,0,0";
            }
            else if (type == "Color")
            {
                value = "0,0,0,0";
            }
            else if (type == "Color32")
            {
                value = "0,0,0,0";
            }

            return value;
        }

        private static void BeginDes(StringBuilder sb, string tbName)
        {
            sb.AppendLine("--[[********************************************************************************");
            sb.AppendLine("* " + tbName);
            sb.AppendLine("* Copyright © 2023 FeiJie Lu. All Rights Reserved.");
            sb.AppendLine("* 此文件由工具自动生成，请勿直接修改。");
            //sb.AppendLine("* 生成时间：" + DateTime.UtcNow.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine("************************************************************************************]]");
        }
    }
}
