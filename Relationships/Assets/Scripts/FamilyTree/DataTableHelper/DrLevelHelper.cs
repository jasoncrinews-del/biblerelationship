using System;
using System.Collections.Generic;
using CasualFramework;
using Sirenix.Utilities;

namespace Assets.Scripts.FamilyTree.DataTableHelper
{
    /// <summary>
    /// 关卡配表辅助类
    /// </summary>
    public static class DRlevelHelper
    {
        /// <summary>
        /// 直接获取关卡全部配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static DRlevel GetLevel(int id)
        {
            var table = ShareIt.GF.Entry.DataTable.GetDataTable<DRlevel>();
            if (table == null)
            {
                throw new Exception("DRlevel表丢失");
            }

            return table.GetDataRow(id);
        }

        /// <summary>
        /// 获取子关卡
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="index">此处1对应数组中的0</param>
        /// <returns></returns>
        public static DRsub_level GetSubLevelByIndex(this DRlevel dt, int index)
        {
            var ids = Array.ConvertAll(dt.SubLevelID.Split(','), int.Parse);
            if (index <= 0 || index > ids.Length)
            {
                throw new Exception("小节索引超出了范围");
            }

            return DRsub_levelHelper.GetSummary(ids[index - 1]);
        }

        /// <summary>
        /// 获取子关卡的数量
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static int GetSubLevelCount(this DRlevel dt)
        {
            return dt.SubLevelID.Split(',').Length;
        }


        /// <summary>
        /// 关卡ID范围
        /// </summary>
        /// <returns></returns>
        public static Tuple<int, int> GetLevelIdRange()
        {
            var table = ShareIt.GF.Entry.DataTable.GetDataTable<DRlevel>();
            if (table == null)
            {
                throw new Exception("DRlevel表丢失");
            }

            return new Tuple<int, int>(table.MinIdDataRow.Id, table.MaxIdDataRow.Id);
        }


        /// <summary>
        /// 关卡包含的小节列表
        /// </summary>
        /// <returns></returns>
        private static int[] GetSummaries(int level)
        {
            var table = ShareIt.GF.Entry.DataTable.GetDataTable<DRlevel>();
            if (table == null)
            {
                throw new Exception("DRlevel表丢失");
            }

            var record = table.GetDataRow(level);
            if (record == null)
            {
                throw new Exception($"DRlevel表丢失Id={level}的记录");
            }

            return Array.ConvertAll(record.SubLevelID.Split(','), int.Parse);
        }

        /// <summary>
        /// 错误造成伤害
        /// </summary>
        /// <param name="level"></param>
        /// <returns></returns>
        public static int GetWrongHurt(int level)
        {
            var table = ShareIt.GF.Entry.DataTable.GetDataTable<DRlevel>();
            if (table == null)
            {
                throw new Exception("DRlevel表丢失");
            }

            var record = table.GetDataRow(level);
            if (record == null)
            {
                throw new Exception($"DRlevel表丢失Id={level}的记录");
            }

            return record.Wrong_Cost;
        }

        /// <summary>
        /// 胜利奖励礼包ID
        /// </summary>
        /// <param name="level"></param>
        /// <returns></returns>
        public static int GetRightReward(int level)
        {
            var table = ShareIt.GF.Entry.DataTable.GetDataTable<DRlevel>();
            if (table == null)
            {
                throw new Exception("DRlevel表丢失");
            }

            var record = table.GetDataRow(level);
            if (record == null)
            {
                throw new Exception($"DRlevel表丢失Id={level}的记录");
            }

            return record.Pass_Reward;
        }

        /// <summary>
        /// 提示一次的花费
        /// </summary>
        /// <param name="level"></param>
        /// <returns></returns>
        public static int GetCostPerTip(int level)
        {
            var table = ShareIt.GF.Entry.DataTable.GetDataTable<DRlevel>();
            if (table == null)
            {
                throw new Exception("DRlevel表丢失");
            }

            var record = table.GetDataRow(level);
            if (record == null)
            {
                throw new Exception($"DRlevel表丢失Id={level}的记录");
            }

            return record.Tips_Price;
        }

        /// <summary>
        /// 获取小节的配置
        /// </summary>
        /// <param name="level"></param>
        /// <param name="summary"></param>
        /// <returns></returns>
        public static DRsub_level GetSubLevel(int level, int summary)
        {
            var summaries = GetSummaries(level);

            if (summary <= 0 || summary > summaries.Length)
            {
                return null;
            }

            return DRsub_levelHelper.GetSummary(summaries[summary - 1]);
        }

        /// <summary>
        /// 所有用到的
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static HashSet<string> GetUsedItemsName(this DRlevel dt)
        {
            var result = new HashSet<string>();
            var data = DRsub_levelHelper.GetSummaries(GetSummaries(dt.Id));
            data.ForEach(it =>
            {
                var p1 = it.GetDisplayPeople();
                var p2 = it.GetDisplayLine();
                var p3 = it.GetMissPeople();
                var p4 = it.GetMissLine();

                result.AddRange(p1.Values);
                result.AddRange(p2);
                result.AddRange(p3.Values);
                result.AddRange(p4);
            });
            return result;
        }
    }
}