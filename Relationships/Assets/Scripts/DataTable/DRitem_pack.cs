//------------------------------------------------------------
// Game Framework
// Copyright © 2013-2021 Jiang Yin. All rights reserved.
// Homepage: https://gameframework.cn/
// Feedback: mailto:ellan@gameframework.cn
//------------------------------------------------------------
// 此文件由工具自动生成，请勿直接修改。
// 生成时间：2023-07-21 11:55:18.215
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
    public class DRitem_pack : DataRowBase
    {
        private int m_Id = 0;

        /// <summary>
        /// 获取礼包ID。
        /// </summary>
        public override int Id
        {
            get
            {
                return m_Id;
            }
        }

        /// <summary>
        /// 获取item表的ID。
        /// </summary>
        public string item_ID
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取item数量。
        /// </summary>
        public string item_Num
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取礼包图标。
        /// </summary>
        public string Pack_Icon
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取礼包名。
        /// </summary>
        public string Pack_Name
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取礼包描述。
        /// </summary>
        public string Pack_Des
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
            item_ID = columnStrings[index++];
            item_Num = columnStrings[index++];
            Pack_Icon = columnStrings[index++];
            Pack_Name = columnStrings[index++];
            Pack_Des = columnStrings[index++];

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
                    item_ID = binaryReader.ReadString();
                    item_Num = binaryReader.ReadString();
                    Pack_Icon = binaryReader.ReadString();
                    Pack_Name = binaryReader.ReadString();
                    Pack_Des = binaryReader.ReadString();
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
