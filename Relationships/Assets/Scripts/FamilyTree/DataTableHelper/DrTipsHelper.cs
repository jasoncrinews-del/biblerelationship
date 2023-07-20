using System;
using System.Collections.Generic;
using CasualFramework;

namespace Assets.Scripts.FamilyTree.DataTableHelper
{
    public static class DRtipsHelper
    {
        public static Dictionary<int /*ID*/, string /*ÄÚÈÝ*/> GetTipsById(int[] ids)
        {
            var result = new Dictionary<int, string>();

            var table = ShareIt.GF.Entry.DataTable.GetDataTable<DRtips>();
            if (table == null)
            {
                throw new Exception("DRtips±í¶ªÊ§");
            }

            var records = table.GetDataRows(tip => Array.Exists(ids, x => x == tip.Id));

            foreach (var record in records)
            {
                result.TryAdd(record.Id, ShareIt.GF.Entry.Localization.GetString(record.Local_KEY));
            }

            return result;
        }
    }
}