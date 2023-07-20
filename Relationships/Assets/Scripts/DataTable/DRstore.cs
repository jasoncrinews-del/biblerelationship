//------------------------------------------------------------
// Game Framework
// Copyright © 2013-2021 Jiang Yin. All rights reserved.
// Homepage: https://gameframework.cn/
// Feedback: mailto:ellan@gameframework.cn
//------------------------------------------------------------
// 此文件由工具自动生成，请勿直接修改。
// 生成时间：2023-04-27 16:07:47.999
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
    public class DRstore : DataRowBase
    {
        private int m_Id = 0;

        /// <summary>
        /// 获取唯一id。
        /// </summary>
        public override int Id
        {
            get
            {
                return m_Id;
            }
        }

        /// <summary>
        /// 获取商品展示类型。
        /// </summary>
        public int Display_Type
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取显示顺序。
        /// </summary>
        public int Order
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取购买上限。
        /// </summary>
        public int User_Limit
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取商品名字。
        /// </summary>
        public string Good_Name
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取商品详情描述。
        /// </summary>
        public string Good_Info_Desc
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取物品id。
        /// </summary>
        public int Goods_Id
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取现金类型。
        /// </summary>
        public int Cash_Type
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取现金图标地址。
        /// </summary>
        public string Cash_Type_IconPath
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取买一个的原价。
        /// </summary>
        public float Buy1_Origin_Price
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取买一个的折扣。
        /// </summary>
        public float Buy1_Discount
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取买一个的现价。
        /// </summary>
        public float Buy1_Cur_Price
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取线上IAP_ID。
        /// </summary>
        public string KPI_NAME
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
            Display_Type = int.Parse(columnStrings[index++]);
            Order = int.Parse(columnStrings[index++]);
            User_Limit = int.Parse(columnStrings[index++]);
            Good_Name = columnStrings[index++];
            Good_Info_Desc = columnStrings[index++];
            Goods_Id = int.Parse(columnStrings[index++]);
            Cash_Type = int.Parse(columnStrings[index++]);
            Cash_Type_IconPath = columnStrings[index++];
            Buy1_Origin_Price = float.Parse(columnStrings[index++]);
            Buy1_Discount = float.Parse(columnStrings[index++]);
            Buy1_Cur_Price = float.Parse(columnStrings[index++]);
            KPI_NAME = columnStrings[index++];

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
                    Display_Type = binaryReader.Read7BitEncodedInt32();
                    Order = binaryReader.Read7BitEncodedInt32();
                    User_Limit = binaryReader.Read7BitEncodedInt32();
                    Good_Name = binaryReader.ReadString();
                    Good_Info_Desc = binaryReader.ReadString();
                    Goods_Id = binaryReader.Read7BitEncodedInt32();
                    Cash_Type = binaryReader.Read7BitEncodedInt32();
                    Cash_Type_IconPath = binaryReader.ReadString();
                    Buy1_Origin_Price = binaryReader.ReadSingle();
                    Buy1_Discount = binaryReader.ReadSingle();
                    Buy1_Cur_Price = binaryReader.ReadSingle();
                    KPI_NAME = binaryReader.ReadString();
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
