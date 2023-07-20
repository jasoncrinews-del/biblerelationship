using System;
using System.Collections.Generic;
using System.Linq;
using CasualFramework;
using UnityEngine;

namespace Assets.Scripts.FamilyTree.DataTableHelper
{
    public static class DRpeopleHelper
    {
        /// <summary>
        /// 获取人物的名字
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public static string[] GetPeopleNames(int[] ids)
        {
            var records = GetPeople(ids);

            return records.Select(record => record.People_Name).ToArray();
        }

        /// <summary>
        /// 获取人物
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public static DRpeople[] GetPeople(int[] ids)
        {
            var table = ShareIt.GF.Entry.DataTable.GetDataTable<DRpeople>();
            if (table == null)
            {
                throw new Exception("DRpeople表丢失");
            }

            var records = table.GetDataRows(record => Array.Exists(ids, x => x == record.Id));

            var result = new List<DRpeople> { };

            foreach (var it in ids)
            {
                var find = records.First(p => p.Id == it);
                if (find != null)
                {
                    result.Add(find);
                }
            }
            return result.ToArray();
        }

        /// <summary>
        /// 获取人物的头像
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="action"></param>
        public static void GetPeopleAvatar(this DRpeople dt, Action<Sprite> action)
        {
            var file = $"Assets/GameMain/Textures/Role/{dt.People_Icon}";
            ShareIt.Instance.PoolManager.PopObject(file, obj =>
            {
                switch (obj)
                {
                    case Texture2D t:
                    {
                        var img = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f));
                        action?.Invoke(img);
                        break;
                    }
                    case Sprite spr:
                        action?.Invoke(spr);
                        break;
                }
            });
        }
    }
}