//------------------------------------------------------------
// Game Framework
// Copyright © 2013-2021 Jiang Yin. All rights reserved.
// Homepage: https://gameframework.cn/
// Feedback: mailto:ellan@gameframework.cn
//------------------------------------------------------------
// 此文件由工具自动生成，请勿直接修改。
// 生成时间：2023-07-21 13:36:26.259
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
    public class DRlevel : DataRowBase
    {
        private int m_Id = 0;

        /// <summary>
        /// 获取关卡ID。
        /// </summary>
        public override int Id
        {
            get
            {
                return m_Id;
            }
        }

        /// <summary>
        /// 获取子关卡ID。
        /// </summary>
        public string SubLevelID
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取错误操作扣除的内容。
        /// </summary>
        public int Wrong_Cost
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取通关奖励内容。
        /// </summary>
        public int Pass_Reward
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取提示花费广告次数。
        /// </summary>
        public int Tips_Price
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取prefab名字。
        /// </summary>
        public string Prefab_Name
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
            SubLevelID = columnStrings[index++];
            Wrong_Cost = int.Parse(columnStrings[index++]);
            Pass_Reward = int.Parse(columnStrings[index++]);
            Tips_Price = int.Parse(columnStrings[index++]);
            Prefab_Name = columnStrings[index++];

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
                    SubLevelID = binaryReader.ReadString();
                    Wrong_Cost = binaryReader.Read7BitEncodedInt32();
                    Pass_Reward = binaryReader.Read7BitEncodedInt32();
                    Tips_Price = binaryReader.Read7BitEncodedInt32();
                    Prefab_Name = binaryReader.ReadString();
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
