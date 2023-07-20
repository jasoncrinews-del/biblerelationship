//------------------------------------------------------------
// Game Framework
// Copyright © 2013-2021 Jiang Yin. All rights reserved.
// Homepage: https://gameframework.cn/
// Feedback: mailto:ellan@gameframework.cn
//------------------------------------------------------------
// 此文件由工具自动生成，请勿直接修改。
// 生成时间：2023-04-27 16:07:47.997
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
    public class DRspecial_level : DataRowBase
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
        /// 获取关卡图片所在文件名。
        /// </summary>
        public string LevelPic_FileName
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取关卡图片。
        /// </summary>
        public string LevelPic
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取Normal切割方式。
        /// </summary>
        public string Normal_Design
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取Normal正确格数。
        /// </summary>
        public int Normal_Correct_Num
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取Normal难度的奖励内容。
        /// </summary>
        public string Normal_Reward
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取Hard切割方式。
        /// </summary>
        public string Hard_Design
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取Hard正确格数。
        /// </summary>
        public int Hard_Correct_Num
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取Hard难度的奖励内容。
        /// </summary>
        public string Hard_Reward
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取Expert切割方式。
        /// </summary>
        public string Expert_Design
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取Expert正确格数。
        /// </summary>
        public int Expert_Correct_Num
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取Expert难度的奖励内容。
        /// </summary>
        public string Expert_Reward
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
            LevelPic_FileName = columnStrings[index++];
            LevelPic = columnStrings[index++];
            Normal_Design = columnStrings[index++];
            Normal_Correct_Num = int.Parse(columnStrings[index++]);
            Normal_Reward = columnStrings[index++];
            Hard_Design = columnStrings[index++];
            Hard_Correct_Num = int.Parse(columnStrings[index++]);
            Hard_Reward = columnStrings[index++];
            Expert_Design = columnStrings[index++];
            Expert_Correct_Num = int.Parse(columnStrings[index++]);
            Expert_Reward = columnStrings[index++];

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
                    LevelPic_FileName = binaryReader.ReadString();
                    LevelPic = binaryReader.ReadString();
                    Normal_Design = binaryReader.ReadString();
                    Normal_Correct_Num = binaryReader.Read7BitEncodedInt32();
                    Normal_Reward = binaryReader.ReadString();
                    Hard_Design = binaryReader.ReadString();
                    Hard_Correct_Num = binaryReader.Read7BitEncodedInt32();
                    Hard_Reward = binaryReader.ReadString();
                    Expert_Design = binaryReader.ReadString();
                    Expert_Correct_Num = binaryReader.Read7BitEncodedInt32();
                    Expert_Reward = binaryReader.ReadString();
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
