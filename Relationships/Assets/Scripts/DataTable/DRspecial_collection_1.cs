//------------------------------------------------------------
// Game Framework
// Copyright © 2013-2021 Jiang Yin. All rights reserved.
// Homepage: https://gameframework.cn/
// Feedback: mailto:ellan@gameframework.cn
//------------------------------------------------------------
// 此文件由工具自动生成，请勿直接修改。
// 生成时间：2023-04-27 16:07:47.989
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
    public class DRspecial_collection_1 : DataRowBase
    {
        private int m_Id = 0;

        /// <summary>
        /// 获取收藏册ID。
        /// </summary>
        public override int Id
        {
            get
            {
                return m_Id;
            }
        }

        /// <summary>
        /// 获取收藏册封面图片所在地址。
        /// </summary>
        public string CollectionPic_Path
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取封面图x值偏移。
        /// </summary>
        public float CollectionPic_X_Offset
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取封面图y值偏移。
        /// </summary>
        public float CollectionPic_Y_Offset
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取收藏册名字。
        /// </summary>
        public string CollectionName
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取收藏册介绍1。
        /// </summary>
        public string CollectionDes1
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取收藏册介绍2。
        /// </summary>
        public string CollectionDes2
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取收藏册显示时长。
        /// </summary>
        public string DisplayTimeLimit
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取起始关卡ID。
        /// </summary>
        public int LevelInfo_begin
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取结束关卡ID。
        /// </summary>
        public int LevelInfo_End
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取收藏册购买美金价格。
        /// </summary>
        public float GetPrice
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取收藏册购买价格商品id。
        /// </summary>
        public string GetPrice_KPI_NAME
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
            CollectionPic_Path = columnStrings[index++];
            CollectionPic_X_Offset = float.Parse(columnStrings[index++]);
            CollectionPic_Y_Offset = float.Parse(columnStrings[index++]);
            CollectionName = columnStrings[index++];
            CollectionDes1 = columnStrings[index++];
            CollectionDes2 = columnStrings[index++];
            DisplayTimeLimit = columnStrings[index++];
            LevelInfo_begin = int.Parse(columnStrings[index++]);
            LevelInfo_End = int.Parse(columnStrings[index++]);
            GetPrice = float.Parse(columnStrings[index++]);
            GetPrice_KPI_NAME = columnStrings[index++];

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
                    CollectionPic_Path = binaryReader.ReadString();
                    CollectionPic_X_Offset = binaryReader.ReadSingle();
                    CollectionPic_Y_Offset = binaryReader.ReadSingle();
                    CollectionName = binaryReader.ReadString();
                    CollectionDes1 = binaryReader.ReadString();
                    CollectionDes2 = binaryReader.ReadString();
                    DisplayTimeLimit = binaryReader.ReadString();
                    LevelInfo_begin = binaryReader.Read7BitEncodedInt32();
                    LevelInfo_End = binaryReader.Read7BitEncodedInt32();
                    GetPrice = binaryReader.ReadSingle();
                    GetPrice_KPI_NAME = binaryReader.ReadString();
                }
            }

            GeneratePropertyArray();
            return true;
        }

        private KeyValuePair<int, string>[] m_CollectionDes = null;

        public int CollectionDesCount
        {
            get
            {
                return m_CollectionDes.Length;
            }
        }

        public string GetCollectionDes(int id)
        {
            foreach (KeyValuePair<int, string> i in m_CollectionDes)
            {
                if (i.Key == id)
                {
                    return i.Value;
                }
            }

            throw new GameFrameworkException(GameFramework.Utility.Text.Format("GetCollectionDes with invalid id '{0}'.", id.ToString()));
        }

        public string GetCollectionDesAt(int index)
        {
            if (index < 0 || index >= m_CollectionDes.Length)
            {
                throw new GameFrameworkException(GameFramework.Utility.Text.Format("GetCollectionDesAt with invalid index '{0}'.", index.ToString()));
            }

            return m_CollectionDes[index].Value;
        }

        private void GeneratePropertyArray()
        {
            m_CollectionDes = new KeyValuePair<int, string>[]
            {
                new KeyValuePair<int, string>(1, CollectionDes1),
                new KeyValuePair<int, string>(2, CollectionDes2),
            };
        }
    }
}
