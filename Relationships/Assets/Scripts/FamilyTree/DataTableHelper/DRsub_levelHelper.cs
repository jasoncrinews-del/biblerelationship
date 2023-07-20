using System;
using System.Collections.Generic;
using System.Linq;
using CasualFramework;
using UnityEngine;

namespace Assets.Scripts.FamilyTree.DataTableHelper
{
    /// <summary>
    /// 小节辅助类
    /// </summary>
    public static class DRsub_levelHelper
    {
        /// <summary>
        /// 获取提示ID列表
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public static Tips[] GetTips(this DRsub_level record)
        {
            var result = new List<Tips>();

            // 获取替换文本
            var rep = new Dictionary<int, string[]>();
            foreach (var s in record.Para_list.Split(';'))
            {
                var p = s.Split('_');

                if (int.TryParse(p[0], out var id))
                {
                    rep.TryAdd(id, DRpeopleHelper.GetPeopleNames(Array.ConvertAll(p[1].Split(','), int.Parse)));
                }
            }

            // 获取提示映射
            var func = new Dictionary<int, int[]>();
            foreach (var s in record.Tips_condition.Split(';'))
            {
                var p = s.Split('_');

                if (int.TryParse(p[0], out var id))
                {
                    func.TryAdd(id, Array.ConvertAll(p[1].Split(','), int.Parse));
                }
            }

            // 获取原始文本
            var tips = DRtipsHelper.GetTipsById(Array.ConvertAll(record.Tips.Split('_'), int.Parse));

            // 使用替换文本替换原始文本
            foreach (var tip in tips)
            {
                if (rep.TryGetValue(tip.Key, out var format))
                {
                    try
                    {
                        result.Add(new Tips()
                        {
                            Id = tip.Key,
                            Text = string.Format(tip.Value, format),
                            People = func[tip.Key],
                        });
                    }
                    catch
                    {
                        UnityEngine.Debug.LogError($"-----------------{tip.Key}");
                    }
                }
            }

            return result.ToArray();
        }

        /// <summary>
        /// 获取缺失的人物头像
        /// </summary>
        /// <returns></returns>
        public static DRpeople[] GetMissPeopleAvatarCfg(this DRsub_level record)
        {
            var dict = record.GetMissPeople();
            return DRpeopleHelper.GetPeople(dict.Keys.ToArray());
        }

        /// <summary>
        /// 获取显示的人物头像
        /// </summary>
        /// <returns></returns>
        public static DRpeople[] GetDisplayPeopleAvatarCfg(this DRsub_level record)
        {
            var dict = record.GetDisplayPeople();
            return DRpeopleHelper.GetPeople(dict.Keys.ToArray());
        }

        /// <summary>
        /// 获取某个关卡的全部小节
        /// </summary>
        /// <param name="summaryIds"></param>
        /// <returns></returns>
        public static DRsub_level[] GetSummaries(int[] summaryIds)
        {
            var table = ShareIt.GF.Entry.DataTable.GetDataTable<DRsub_level>();
            if (table == null)
            {
                throw new Exception("DRsub_level表丢失");
            }


            return table.GetDataRows(obj => Array.Exists(summaryIds, x => obj.Id == x));
        }

        /// <summary>
        /// 获取某个小节
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static DRsub_level GetSummary(int id)
        {
            var table = ShareIt.GF.Entry.DataTable.GetDataTable<DRsub_level>();
            if (table == null)
            {
                throw new Exception("DRsub_level表丢失");
            }

            var record = table.GetDataRow(id);
            if (record == null)
            {
                throw new Exception($"DRsub_level表丢失Id={id}的记录");
            }

            return record;
        }

        /// <summary>
        /// 获取小节显示的人物
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public static Dictionary<int /*人物ID*/, string /*位置ID*/> GetDisplayPeople(this DRsub_level record)
        {
            var id = record.Display_People.Split(',');
            var value = record.Display_People_Name_Unity.Split(',');

            if (id.Length != value.Length)
            {
                throw new Exception("人物和位置对不上");
            }

            var result = new Dictionary<int, string>();

            for (var i = 0; i < value.Length; ++i)
            {
                if (int.TryParse(id[i], out var v))
                {
                    result.TryAdd(v, value[i]);
                }
            }

            return result;
        }

        /// <summary>
        /// 获取小节需要玩家补充的人物
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public static Dictionary<int /*人物ID*/, string /*位置ID*/> GetMissPeople(this DRsub_level record)
        {
            var id = record.Miss_People.Split(',');
            var value = record.Miss_People_Name_Unity.Split(',');

            if (id.Length != value.Length)
            {
                throw new Exception("人物和位置对不上");
            }

            var result = new Dictionary<int, string>();

            for (var i = 0; i < value.Length; ++i)
            {
                if (int.TryParse(id[i], out var v))
                {
                    result.TryAdd(v, value[i]);
                }
            }

            return result;
        }

        /// <summary>
        /// 获取小节显示的线段
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public static string[] GetDisplayLine(this DRsub_level record)
        {
            return record.Display_Line.Split(',');
        }

        /// <summary>
        /// 获取小节灰掉的线段
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public static string[] GetMissLine(this DRsub_level record)
        {
            return record.Miss_Line.Split(',');
        }
    }

    public class Tips
    {
        /// <summary>
        /// 提示信息Id
        /// </summary>
        public int Id;

        /// <summary>
        /// 提示信息文本
        /// </summary>
        public string Text;

        /// <summary>
        /// 描述的人物Id
        /// </summary>
        public int[] People;
    }
}