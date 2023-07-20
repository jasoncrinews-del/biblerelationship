//------------------------------------------------------------
// Game Framework
// Copyright © 2013-2021 Jiang Yin. All rights reserved.
// Homepage: https://gameframework.cn/
// Feedback: mailto:ellan@gameframework.cn
//------------------------------------------------------------
// 此文件由工具自动生成，请勿直接修改。
// 生成时间：2023-04-27 16:07:47.974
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
    public class DRmain_chapter : DataRowBase
    {
        private int m_Id = 0;

        /// <summary>
        /// 获取章节ID。
        /// </summary>
        public override int Id
        {
            get
            {
                return m_Id;
            }
        }

        /// <summary>
        /// 获取章节主页图片。
        /// </summary>
        public string ChapterPic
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
        /// 获取当前章节奖励要求的星星数量。
        /// </summary>
        public int ChapterReward_StarNum
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取章节奖励内容。
        /// </summary>
        public int ChapterReward
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取提示花费金币的价格。
        /// </summary>
        public int Tips_Price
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
            ChapterPic = columnStrings[index++];
            LevelInfo_begin = int.Parse(columnStrings[index++]);
            LevelInfo_End = int.Parse(columnStrings[index++]);
            ChapterReward_StarNum = int.Parse(columnStrings[index++]);
            ChapterReward = int.Parse(columnStrings[index++]);
            Tips_Price = int.Parse(columnStrings[index++]);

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
                    ChapterPic = binaryReader.ReadString();
                    LevelInfo_begin = binaryReader.Read7BitEncodedInt32();
                    LevelInfo_End = binaryReader.Read7BitEncodedInt32();
                    ChapterReward_StarNum = binaryReader.Read7BitEncodedInt32();
                    ChapterReward = binaryReader.Read7BitEncodedInt32();
                    Tips_Price = binaryReader.Read7BitEncodedInt32();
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
