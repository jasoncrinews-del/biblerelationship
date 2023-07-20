//------------------------------------------------------------
// Game Framework
// Copyright © 2013-2021 Jiang Yin. All rights reserved.
// Homepage: https://gameframework.cn/
// Feedback: mailto:ellan@gameframework.cn
//------------------------------------------------------------
// 此文件由工具自动生成，请勿直接修改。
// 生成时间：2023-04-27 16:07:47.971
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
    public class DRdaily_level : DataRowBase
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
        /// 获取切割方式。
        /// </summary>
        public string Design
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取正确格数。
        /// </summary>
        public int Correct_Num
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取奖励显示类型。
        /// </summary>
        public int Reward_display_type
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取难度的奖励内容。
        /// </summary>
        public string Reward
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
            Design = columnStrings[index++];
            Correct_Num = int.Parse(columnStrings[index++]);
            Reward_display_type = int.Parse(columnStrings[index++]);
            Reward = columnStrings[index++];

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
                    Design = binaryReader.ReadString();
                    Correct_Num = binaryReader.Read7BitEncodedInt32();
                    Reward_display_type = binaryReader.Read7BitEncodedInt32();
                    Reward = binaryReader.ReadString();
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
