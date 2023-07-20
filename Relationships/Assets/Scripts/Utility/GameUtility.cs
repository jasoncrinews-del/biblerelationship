using System;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using UnityEngine;
using System.Security.Cryptography;
using DG.Tweening;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using Random = UnityEngine.Random;

// using Org.BouncyCastle.Crypto.Parameters;
// using Org.BouncyCastle.Security;

public static class GameUtility
{
    public static T SerializerClone<T>(T obj)
    {
        T newObject;
        using (MemoryStream memoryStream = new MemoryStream())
        {
            DataContractSerializer formatter = new DataContractSerializer(obj.GetType());
            formatter.WriteObject(memoryStream, obj);
            memoryStream.Seek(0, SeekOrigin.Begin);
            newObject = (T)formatter.ReadObject(memoryStream);                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   
        }
        return newObject;
    }

    public static bool isCanCloseUI=false;

    private static byte[] rijndaelKey; //Rijndael加密密钥
    public static string RijndaelKeyStr
    {
        get { return Convert.ToBase64String(rijndaelKey); }
    }

    private static string rsaPublicKey = "MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQCCaxis3zbb17ECKza4uwcd7WyjqZGCoHhx0qWI+5QThi7VolytJ+t159jcu/R8IHesTuayfWexq6ryZxzimdm3HihPjJk7Ff+n+t+GQ1rGYzCFtZXXNH+o0YXqV/FT/sgJBc5ADL6ltbGNGp0EqCTUHy3BbLxjL4+nDbGrjYorQQIDAQAB";
    private static string rsaPrivateKey = "MIICdgIBADANBgkqhkiG9w0BAQEFAASCAmAwggJcAgEAAoGBAJf0IS7OZk402+VCbrAoY/clCCkGeFCb83CDed8Z/VAJYNKm+W9t42f+5CCi+NN0EGSjRS4L8X/vgWDg53umEALbyStQlO3boBx/Zm+01Ae6ho1XaOkKk5FiYTPEZMwc5G4VCMzfwLwAiSoCX0BbqhBsykQVlYGVdrPt/uRYyuA5AgMBAAECgYB02HJnxqkevEDXYyUwam6sThqfSW1dNv6UZ1VgvGBwmjWM5n7qM4rpnjQX8Jn8J8SvTmlVBjQXV7maIHeAOmsWRuKB8vsDq1tahZr0wf5JOaT1n40M/rK7SwRF0/r8zE725i5QUdsqXK0a4mcIw8p7bJrIiREIkmDfoHkSAz/izQJBANlAbvP1UU0jQl0aPIYCjO/VCRrv6eVcmSvBTKfgL9cbHy6keSVE0h3hJWT7YvwiJFyJ/i7WxEoD5owlCn0/PkMCQQCzDjsCuFt8lgyBlA2GrKT4ZBfIk7v8VqHoXcoAoWYw2S05iw77Ui5vFkDf7TfthGFfWUFQoxtWFA6/i630q8XTAkARjyyomS5eDriBb+puZmxfwhc/Tx7Xg/l5WOFKPEuBllaZ3X9RLNPSyGzOUac5e8T2mcyqmn85AEG1GBVV9DOjAkEAsSugikV/CNyzzTeA1sRXjAwGWIqN1Nan5/N9oHgTVLxf+nM1RMqBdZvQX4Iq99MoQh9f+Hkb4GWCXlfIrbOVzwJACJxRtBjVb6o3HqxLHB+1KcFRL9uhpXQNxvL3A/hTj3pLpwZTgSpIYwWBzdG30g8e84s4K5l9ZNjWOZ7YuCV5cQ==";
    private const int MAX_ENCRYPT_BLOCK = 117;
    private const int MAX_DECRYPT_BLOCK = 128;
    
    public static Transform FindChild(Transform parent, string childName)
    {
        Transform trans = parent.transform.Find(childName);
        if (!trans)
        {
            for (int i = 0; i < parent.childCount; ++i)
            {
                trans = FindChild(parent.GetChild(i), childName);
                if (trans != null)
                {
                    return trans;
                }
            }
        }
        else
        {
            return trans;
        }

        return null;
    }
    
    //快捷找到对应节点脚本
    public static T FindChild<T>(Transform parent, string childName) where T : class
    {
        Transform ret = FindChild(parent, childName);
        if (ret == null)
        {
            return null;
        }

        return ret.GetComponent<T>();
    }
    
    public static bool IsAndroid()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        return true;
#else
        return false;
#endif
    }
    
    public static bool IsIOS()
    {
#if UNITY_IOS && !UNITY_EDITOR
        return true;
#else
        return false;
#endif
    }

    /// <summary>
    /// 生成RSA公钥，私钥
    /// </summary>
    public static void CreateRSAKey()
    {
        RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
        using (StreamWriter writer = new StreamWriter(Path.Combine(Application.dataPath, "PrivateKey.xml"),false))  //这个文件要保密...
        {
            writer.WriteLine(rsa.ToXmlString(true));
        }
        using (StreamWriter writer = new StreamWriter(Path.Combine(Application.dataPath, "PublicKey.xml"),false))
        {
            writer.WriteLine(rsa.ToXmlString(false));
      
        }
    }

    // public static void InitRSAKey()
    // {
    //     rsaPublicKey = RSAPublicKeyJava2DotNet(rsaPublicKey);
    //     rsaPrivateKey = RSAPrivateKeyJava2DotNet(rsaPrivateKey);
    // }
    
    /// <summary>
    /// RSA加密
    /// </summary>
    /// <param name="content"></param>
    /// <returns></returns>
    public static string RSAEncrypt(string content)
    {
        RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
        rsa.FromXmlString(rsaPublicKey);
        byte[] cipherbytes = rsa.Encrypt(Encoding.UTF8.GetBytes(content), false);
        
        return Convert.ToBase64String(cipherbytes);
    }

    /// <summary>
    /// RSA解密
    /// </summary>
    /// <param name="content"></param>
    /// <returns></returns>
    public static string RSADecrypt(string content)
    {
        RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
        rsa.FromXmlString(rsaPrivateKey);
        byte[] cipherbytes = rsa.Decrypt(Convert.FromBase64String(content), false);
        
        return Encoding.UTF8.GetString(cipherbytes);
    }
    
    /// <summary>
    /// RSA加密(java公钥)
    /// </summary>
    /// <param name="publickey"></param>
    /// <param name="content"></param>
    /// <returns></returns>
    // public static string RSAJavaEncrypt(string publickey, string content)
    // {
    //     string xmlKey = RSAPublicKeyJava2DotNet(publickey);
    //     RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
    //     rsa.FromXmlString(xmlKey);
    //     byte[] cipherbytes = rsa.Encrypt(Encoding.UTF8.GetBytes(content), false);
    //
    //     return Convert.ToBase64String(cipherbytes);
    // }

    /// <summary>    
    /// RSA公钥格式转换，java->.net    
    /// </summary>    
    /// <param name="publicKey">java生成的公钥</param>    
    /// <returns></returns>    
    // public static string RSAPublicKeyJava2DotNet(string publicKey)    
    // {    
    //     RsaKeyParameters publicKeyParam = (RsaKeyParameters)PublicKeyFactory.CreateKey(Convert.FromBase64String(publicKey));    
    //     return string.Format("<RSAKeyValue><Modulus>{0}</Modulus><Exponent>{1}</Exponent></RSAKeyValue>",    
    //         Convert.ToBase64String(publicKeyParam.Modulus.ToByteArrayUnsigned()),    
    //         Convert.ToBase64String(publicKeyParam.Exponent.ToByteArrayUnsigned()));    
    // }

    /// <summary>    
    /// RSA私钥格式转换，java->.net    
    /// </summary>    
    /// <param name="privateKey">java生成的私钥</param>    
    /// <returns></returns>    
    // public static string RSAPrivateKeyJava2DotNet(string privateKey)
    // {
    //     RsaPrivateCrtKeyParameters privateKeyParam =
    //         (RsaPrivateCrtKeyParameters) PrivateKeyFactory.CreateKey(Convert.FromBase64String(privateKey));
    //     return string.Format(
    //         "<RSAKeyValue><Modulus>{0}</Modulus><Exponent>{1}</Exponent><P>{2}</P><Q>{3}</Q><DP>{4}</DP><DQ>{5}</DQ><InverseQ>{6}</InverseQ><D>{7}</D></RSAKeyValue>",
    //         Convert.ToBase64String(privateKeyParam.Modulus.ToByteArrayUnsigned()),
    //         Convert.ToBase64String(privateKeyParam.PublicExponent.ToByteArrayUnsigned()),
    //         Convert.ToBase64String(privateKeyParam.P.ToByteArrayUnsigned()),
    //         Convert.ToBase64String(privateKeyParam.Q.ToByteArrayUnsigned()),
    //         Convert.ToBase64String(privateKeyParam.DP.ToByteArrayUnsigned()),
    //         Convert.ToBase64String(privateKeyParam.DQ.ToByteArrayUnsigned()),
    //         Convert.ToBase64String(privateKeyParam.QInv.ToByteArrayUnsigned()),
    //         Convert.ToBase64String(privateKeyParam.Exponent.ToByteArrayUnsigned()));
    // }

    /// <summary>
    /// 生成Rijndael密钥
    /// </summary>
    /// <returns></returns>
    public static void CreateRijndaelKey()
    {
        rijndaelKey = Encoding.UTF8.GetBytes("sla9$#G&&*(DSdPO<~_+fdxzv48mJSFW");
    }

    /// <summary>
    /// 加密  返回加密后的结果
    /// </summary>
    /// <param name="toE">需要加密的数据内容</param>
    /// <returns></returns>
    public static string Encrypt(string toE)
    {
        //byte[] keyArray = Encoding.UTF8.GetBytes("sla9$#G&&*(DSdPO<~_+fdxzv48mJSFW");
        SymmetricAlgorithm rDel = SymmetricAlgorithm.Create();
        rDel.Key = rijndaelKey;//keyArray;
        rDel.Mode = CipherMode.ECB;
        rDel.Padding = PaddingMode.PKCS7;
        ICryptoTransform cTransform = rDel.CreateEncryptor();

        byte[] toEncryptArray = Encoding.UTF8.GetBytes(toE);
        byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);

        return Convert.ToBase64String(resultArray, 0, resultArray.Length);
    }
    
    public static byte[] Encrypt(byte[] toE)
    {
        SymmetricAlgorithm rDel = SymmetricAlgorithm.Create();
        rDel.Key = rijndaelKey;
        rDel.Mode = CipherMode.ECB;
        rDel.Padding = PaddingMode.PKCS7;
        ICryptoTransform cTransform = rDel.CreateEncryptor();
        
        byte[] resultArray = cTransform.TransformFinalBlock(toE, 0, toE.Length);

        return resultArray;
    }

    /// <summary>
    /// 解密  返回解密后的结果
    /// </summary>
    /// <param name="toD">加密的数据内容</param>
    /// <returns></returns>
    public static string Decrypt(string toD)
    {
        //byte[] keyArray = Encoding.UTF8.GetBytes("sla9$#G&&*(DSdPO<~_+fdxzv48mJSFW");
        SymmetricAlgorithm rDel = SymmetricAlgorithm.Create();
        rDel.Key = rijndaelKey;//keyArray;
        rDel.Mode = CipherMode.ECB;
        rDel.Padding = PaddingMode.PKCS7;
        ICryptoTransform cTransform = rDel.CreateDecryptor();

        byte[] toEncryptArray = Convert.FromBase64String(toD);
        byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);

        return Encoding.UTF8.GetString(resultArray);
    }
    
    public static byte[] Decrypt(byte[] toD)
    {
        SymmetricAlgorithm rDel = SymmetricAlgorithm.Create();
        rDel.Key = rijndaelKey;//keyArray;
        rDel.Mode = CipherMode.ECB;
        rDel.Padding = PaddingMode.PKCS7;
        ICryptoTransform cTransform = rDel.CreateDecryptor();
        
        byte[] resultArray = cTransform.TransformFinalBlock(toD, 0, toD.Length);

        return resultArray;
    }

    /// <summary>
    /// 用MD5加密字符串
    /// </summary>
    /// <param name="password">待加密的字符串</param>
    /// <returns></returns>
    public static string MD5Encrypt(string password)
    {
        if (string.IsNullOrEmpty(password))
            return "";
        
        MD5CryptoServiceProvider md5Hasher = new MD5CryptoServiceProvider();
        byte[] hashedDataBytes;
        hashedDataBytes = md5Hasher.ComputeHash(Encoding.UTF8.GetBytes(password));
        StringBuilder tmp = new StringBuilder();
        foreach (byte i in hashedDataBytes)
        {
            tmp.Append(i.ToString("x2"));
        }
        return tmp.ToString();
    }

    /// <summary>
    /// 加密签名
    /// </summary>
    public static string MD5Sign(string sign)
    {
        return MD5Encrypt(sign).ToUpper();
    }

    /// <summary>
    /// 判断是否是IphoneX以上的机型 
    /// </summary>
    /// <param name="IsMore"></param>
    /// <returns></returns>
    public static bool IsIphoneXOrMore()
    {
        string modelStr = SystemInfo.deviceModel;
        // iPhoneX:"iPhone10,3","iPhone10,6"  iPhoneXR:"iPhone11,8"  iPhoneXS:"iPhone11,2"  iPhoneXS Max:"iPhone11,6","iPhone11,4"
        bool IsIphoneXDevice = modelStr.Equals("iPhone10,3") || modelStr.Equals("iPhone10,6") || modelStr.Equals("iPhone11,8") || modelStr.Equals("iPhone11,2") || modelStr.Equals("iPhone11,6") || modelStr.Equals("iPhone11,4");
        return IsIphoneXDevice;
    }

    /// <summary>
    /// 判读6P，7P，8P
    /// </summary>
    /// <returns></returns>
    public static bool IsPlus()
    {
        string modelStr = SystemInfo.deviceModel;
        bool IsIphoneXDevice = modelStr.Equals("iPhone7,1") || modelStr.Equals("iPhone8,2") || modelStr.Equals("iPhone9,4") || modelStr.Equals("iPhone9,2") || modelStr.Equals("iPhone10,2") || modelStr.Equals("iPhone10,5");
        return IsIphoneXDevice;
    }

    public static bool HasNotch()
    {
        string modelStr = SystemInfo.deviceModel;
        bool isIphoneXDevice = false;
        if (Application.platform == RuntimePlatform.IPhonePlayer)
        {
            // iPhoneX:"iPhone10,3","iPhone10,6"
            isIphoneXDevice = modelStr.StartsWith("iPhone") && modelStr.CompareTo("iPhone10,3") >= 0 && modelStr.Length >= ("iPhone10,3").Length;
            //Debug.Log("IsIphoneXDevice="+IsIphoneXDevice);
        }
        // if (SDKManager.instance != null)
        // {
        //     IsIphoneXDevice = IsIphoneXDevice || SDKManager.instance.hasNotch;
        // }

        return isIphoneXDevice;
    }

    /// <summary>
    /// 判断是否为pad设备
    /// </summary>
    /// <returns></returns>
    public static bool isPad()
    {
        float device_width = Screen.width;
        float device_height = Screen.height;
        float device_aspect = device_width / device_height;
        return  device_aspect >= 0.7 ? true : false;
    }
    
    public static bool isWideScreen()
    {
        if ((float)Screen.width / Screen.height > 0.6)
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// 垃圾回收
    /// </summary>
    public static void GC()
    {
        Resources.UnloadUnusedAssets();
        System.GC.Collect();
    }

    /**加*/
    //rate:几率数组（%），  total：几率总和（100%）
    // Debug.Log(rand(new int[] { 10, 5, 15, 20, 30, 5, 5,10 }, 100));
    public static int Rand(int[] rate, int total)
    {
        int r = UnityEngine.Random.Range(1, total + 1);
        int t = 0;
        for (int i = 0; i < rate.Length; i++)
        {
            t += rate[i];
            if (r < t)
            {
                return i;
            }
        }
        return 0;
    }

    public static bool HasComponent(Transform tran,string type)
    {
        return tran.GetComponent(type) != null;
    }

    public static EventTriggerListener.VoidDelegate GetEventTriggerClickAction(Transform tran)
    {
        EventTriggerListener listener = tran.GetComponent<EventTriggerListener>();
        if (listener == null)
        {
            return null;
        }
        else
        {
            return listener.onClick;
        }
    }

    /// <summary>
    /// 删除字符串的指定字符
    /// </summary>
    /// <param name="name"></param>
    /// <param name="delete"></param>
    /// <returns></returns>
    public static string getShortName(string name,string delete)
    {
        name = name.Replace(delete, "");
        return name;
    }

    /// <summary>
    /// 获取Content的区域
    /// </summary>
    /// <param name="obj"></param>
    /// <returns></returns>
    public static Vector2 GetPreferredSize(GameObject obj)
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate(obj.GetComponent<RectTransform>());
        return new Vector2(LayoutUtility.GetPreferredSize(obj.GetComponent<RectTransform>(), 0), LayoutUtility.GetPreferredSize(obj.GetComponent<RectTransform>(), 1));
    }

    /// <summary>
    /// 比较版本号，格式xx.xx.xx
    /// </summary>
    /// <param name="str1">当前版本号</param>
    /// <param name="str2">目标版本号</param>
    /// <param name="s">分隔符</param>
    /// <returns></returns>
    public static int CompareVersion(string str1, string str2, char s)
    {
        List<string> v1 = new List<string>(str1.Split(s));
        List<string> v2 = new List<string>(str2.Split(s));
        int len = Mathf.Max(v1.Count, v2.Count);

        while (v1.Count < len)
        {
            v1.Add("0");
        };
        while (v2.Count < len)
        {
            v2.Add("0");
        };

        for (int i = 0; i < len; i++)
        {
            int num1 = int.Parse(v1[i]);
            int num2 = int.Parse(v2[i]);

            if (num1 > num2)
            {
                return 1;
            }
            else if (num1 < num2)
            {
                return -1;
            }
        }

        return 0;
    }
    
    //    --- 保留几位小数
    //--- nNum 源数字
    //--- n 小数位数
    public static float GetPreciseDecimal(float nNum, int n)
    {
        return Mathf.Floor(nNum * Mathf.Pow(10, n)) / Mathf.Pow(10, n);
    }

    public static string GetFormatMoneyString(float nNum)
    {
        //--金币及钻石数额显示规则：
        //--1.<1000显示具体数值;
        //--2.>=1000且<1000000（1百万）显示"??.??K"，小数点后最多保留2位;
        //--3.（>=1百万）&<(1千万)显示“??.??万”，小数点后最多保留2位;
        //--4.（>=1千万）&<(1亿)显示“??.??百万”，小数点后最多保留2位;
        //--5.（>=1亿）&< 极限值 显示“??.??亿”，小数点后最多保留2位;
        float tempNum = 0;
        string suffix = "";
        if (nNum < 100000)
        {
            tempNum = Mathf.Floor(nNum);
        }
        else if (nNum >= 100000 && nNum < 1000000)
        {
            tempNum = GetPreciseDecimal(nNum / 1000f, 2);
            suffix = "K";
        }
        else if (nNum >= 1000000 && nNum < 10000000)
        {
            tempNum = GetPreciseDecimal(nNum / 10000, 2);
            suffix = "万";
        }
        else if (nNum >= 10000000 && nNum < 100000000)
        {
            tempNum = GetPreciseDecimal(nNum / 1000000, 2);
            suffix = "百万";
        }
        else if (nNum >= 100000000)
        {
            tempNum = GetPreciseDecimal(nNum / 100000000, 2);
            suffix = "亿";
        }
        return tempNum + suffix;
        //float inter = Mathf.Floor(tempNum);
        //float temp = (tempNum - inter) * 10;
        //float xiao1 = Mathf.Floor(temp);
        //temp = (temp - xiao1) * 10;
        //float xiao2 = Mathf.Floor(temp);
        //if (xiao1 == 0 && xiao2 == 0)
        //    return inter + "" + suffix;
        //else if (!(xiao1 == 0) && (xiao2 == 0))
        //    return inter + "." + xiao1 + suffix;
        //else
        //    return inter + "." + xiao1 + xiao2 + suffix;
    }

    /// <summary>
    /// 根据指定的 Assets下的文件路径 返回这个路径下的所有文件名//
    /// </summary>
    /// <returns>文件名数组</returns>
    /// <param name="path">Assets下“一"级路径</param>
    /// <param name="pattern">筛选文件后缀名的条件. ""空字符串则进行后缀名不筛选</param>
    /// <param name="isSubcatalog">是否遍历子文件夹</param>
    public static List<string> GetObjectNameToArray(string path, string pattern="", bool isSubcatalog=false)
    {   
        List<string> nameArray = new List<string>();
        string objPath = Application.dataPath + "/" + path;  
        string[] directoryEntries;  
        try   
        {  
            //返回指定的目录中文件和子目录的名称的数组或空数组
            directoryEntries = System.IO.Directory.GetFileSystemEntries(objPath);   
 
            for (int i = 0; i < directoryEntries.Length ; i ++) {  
                string p = directoryEntries[i];  
                //得到要求目录下的文件或者文件夹（一级的）
                //Debug.Log("GetObjectNameToArray path="+p);
                string[] tempPaths = SplitWithString(p,"/Assets/"+path+"\\"); 
                //Debug.Log("GetObjectNameToArray tempPaths="+tempPaths[1]);
                //tempPaths 分割后的不可能为空,只要directoryEntries不为空
                if (tempPaths[1].EndsWith(".meta"))
                    continue;
                string[] pathSplit = SplitWithString(tempPaths[1],"."); 
                //Debug.Log("GetObjectNameToArray pathSplit="+pathSplit[0]);
                //文件
                if (pathSplit.Length > 1)
                {
                    if (pattern == "")
                    {
                        nameArray.Add(pathSplit[0]);
                    } else
                    {
                        if (tempPaths[1].EndsWith(pattern))
                        {
                            nameArray.Add(pathSplit[0]);
                        }
                    }
                }
                //遍历子目录下
                else
                {
                    if (isSubcatalog)
                    {
                        GetObjectNameToArray(path+"/"+pathSplit[0], pattern);   
                    }
                }
            }
        }  
        catch (System.IO.DirectoryNotFoundException)   
        {  
            Debug.Log("The path encapsulated in the " + objPath + "Directory object does not exist.");  
        }
        
        return nameArray;
    }  

    
    public static string[] SplitWithString(string sourceString, string splitString){
        List<string> arrayList = new List<string>();  
        string s = string.Empty;  
        while (sourceString.IndexOf(splitString) > -1)  //分割
        {  
            s = sourceString.Substring(0, sourceString.IndexOf(splitString));  
            sourceString = sourceString.Substring(sourceString.IndexOf(splitString) + splitString.Length);  
            arrayList.Add(s);  
        } 
        arrayList.Add(sourceString); 
        return arrayList.ToArray();  
    }
    
    public static string CountdownTime(float time)
    {
        if (time < 0)
        {
            time = 0;
        }

        int day = Mathf.FloorToInt(time / 86400);
        int hour = Mathf.FloorToInt(time / 3600) % 24;
        int minute = Mathf.FloorToInt(time / 60) % 60;
        int second = Mathf.FloorToInt(time) % 60;
        string str = "";
        if (day > 0)
        {
            str = day + "天" + hour + "小时"; 
        } else
        {
            string sHour = string.Format("{0:D2}", hour);
            string sMinute = string.Format("{0:D2}", minute);
            string sSecond = string.Format("{0:D2}", second);
            str = sHour + ":"+ sMinute + ":" + sSecond;  
        }

        return str;
    }

    public static string CountdownTime(int time)
    {
        if (time < 0)
        {
            time = 0;
        }

        int day = time / 86400;
        int hour = (time / 3600) % 24;
        int minute = (time / 60) % 60;
        int second = time % 60;
        string str = day > 0 ? $"{day} Day {hour} Hour" : $"{hour:D2}:{minute:D2}:{second:D2}";

        return str;
    }

    //获取当前时间戳毫秒级
    public static long GetCurrentTimestamp()
    {
        return (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000) / 10000;
    }

    public static void ExitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#endif
    }

    /// <summary>
    /// 随机打乱顺序
    /// </summary>
    /// <param name="array"></param>
    public static void Shuffle(int[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            var index = Random.Range(0, i + 1);
            (array[i], array[index]) = (array[index], array[i]);
        }
    }
}