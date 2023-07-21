//------------------------------------------------------------
// Game Framework
// Copyright © 2013-2021 Jiang Yin. All rights reserved.
// Homepage: https://gameframework.cn/
// Feedback: mailto:ellan@gameframework.cn
//------------------------------------------------------------
// 此文件由工具自动生成，请勿直接修改。
// 生成时间：2023-07-21 11:55:18.231
//------------------------------------------------------------

using GameFramework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityGameFramework.Runtime;

namespace CasualFramework
{
    /// <summary>
    /// 。
    /// </summary>
    public class DRsub_level : DataRowBase
    {
        private int m_Id = 0;

        /// <summary>
        /// 获取子关卡ID。
        /// </summary>
        public override int Id
        {
            get
            {
                return m_Id;
            }
        }

        /// <summary>
        /// 获取显示的人物。
        /// </summary>
        public string Display_People
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取关系图具体标识名。
        /// </summary>
        public string Display_People_Name_Unity
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取显示的线段。
        /// </summary>
        public string Display_Line
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取缺失的人物。
        /// </summary>
        public string Miss_People
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取关系图具体位置标识名。
        /// </summary>
        public string Miss_People_Name_Unity
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取缺失的线段。
        /// </summary>
        public string Miss_Line
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取提示。
        /// </summary>
        public string Tips
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取提示文本中参数值。
        /// </summary>
        public string Para_list
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取提示对应人物的关系。
        /// </summary>
        public string Tips_condition
        {
            get;
            private set;
        }

        public override bool ParseDataRow(string dataRowString, object userData)
        {
            string[] columnStrings = dataRowString.Split(DataTableExtension.DataSplitSeparators);
            for (int i = 0; i < columnStrings.Length; i++)
            {
                columnStrings[i] = columnStrings[i].Trim(DataTableExtension.DataTrimSeparators);
            }

            int index = 0;
            index++;
            m_Id = int.Parse(columnStrings[index++]);
            Display_People = columnStrings[index++];
            Display_People_Name_Unity = columnStrings[index++];
            Display_Line = columnStrings[index++];
            Miss_People = columnStrings[index++];
            Miss_People_Name_Unity = columnStrings[index++];
            Miss_Line = columnStrings[index++];
            Tips = columnStrings[index++];
            Para_list = columnStrings[index++];
            Tips_condition = columnStrings[index++];

            GeneratePropertyArray();
            return true;
        }

        public override bool ParseDataRow(byte[] dataRowBytes, int startIndex, int length, object userData)
        {
            using (MemoryStream memoryStream = new MemoryStream(dataRowBytes, startIndex, length, false))
            {
                using (BinaryReader binaryReader = new BinaryReader(memoryStream, Encoding.UTF8))
                {
                    m_Id = binaryReader.Read7BitEncodedInt32();
                    Display_People = binaryReader.ReadString();
                    Display_People_Name_Unity = binaryReader.ReadString();
                    Display_Line = binaryReader.ReadString();
                    Miss_People = binaryReader.ReadString();
                    Miss_People_Name_Unity = binaryReader.ReadString();
                    Miss_Line = binaryReader.ReadString();
                    Tips = binaryReader.ReadString();
                    Para_list = binaryReader.ReadString();
                    Tips_condition = binaryReader.ReadString();
                }
            }

            GeneratePropertyArray();
            return true;
        }

        private void GeneratePropertyArray()
        {

        }
    }
}
