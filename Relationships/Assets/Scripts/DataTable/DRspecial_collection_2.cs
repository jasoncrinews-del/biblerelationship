//------------------------------------------------------------
// Game Framework
// Copyright © 2013-2021 Jiang Yin. All rights reserved.
// Homepage: https://gameframework.cn/
// Feedback: mailto:ellan@gameframework.cn
//------------------------------------------------------------
// 此文件由工具自动生成，请勿直接修改。
// 生成时间：2023-04-27 16:07:47.991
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
    public class DRspecial_collection_2 : DataRowBase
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
        /// 获取显示顺序。
        /// </summary>
        public int Display_Order
        {
            get;
            private set;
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
        /// 获取购买渠道类型。
        /// </summary>
        public int GetPriceType
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取收藏册购买价格。
        /// </summary>
        public int GetPrice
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
            Display_Order = int.Parse(columnStrings[index++]);
            CollectionPic_Path = columnStrings[index++];
            CollectionPic_X_Offset = float.Parse(columnStrings[index++]);
            CollectionPic_Y_Offset = float.Parse(columnStrings[index++]);
            CollectionName = columnStrings[index++];
            LevelInfo_begin = int.Parse(columnStrings[index++]);
            LevelInfo_End = int.Parse(columnStrings[index++]);
            GetPriceType = int.Parse(columnStrings[index++]);
            GetPrice = int.Parse(columnStrings[index++]);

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
                    Display_Order = binaryReader.Read7BitEncodedInt32();
                    CollectionPic_Path = binaryReader.ReadString();
                    CollectionPic_X_Offset = binaryReader.ReadSingle();
                    CollectionPic_Y_Offset = binaryReader.ReadSingle();
                    CollectionName = binaryReader.ReadString();
                    LevelInfo_begin = binaryReader.Read7BitEncodedInt32();
                    LevelInfo_End = binaryReader.Read7BitEncodedInt32();
                    GetPriceType = binaryReader.Read7BitEncodedInt32();
                    GetPrice = binaryReader.Read7BitEncodedInt32();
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
