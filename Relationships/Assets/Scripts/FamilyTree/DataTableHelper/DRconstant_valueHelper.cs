using System;
using CasualFramework;
using UnityEngine;

namespace Assets.Scripts.FamilyTree.DataTableHelper
{
    /// <summary>
    /// 全局常量
    /// </summary>
    public class DRconstant_valueHelper : MonoBehaviour
    {
        private static int? _maxBlood = null;

        private static int _interstitialCount = 0;

        /// <summary>
        /// 血量上限
        /// </summary>
        public static int INITIAL_LOVE_CHANCE()
        {
            if (_maxBlood is not null)
            {
                return _maxBlood.Value;
            }

            var table = ShareIt.GF.Entry.DataTable.GetDataTable<DRconstant_value>();
            if (table == null)
            {
                throw new Exception("DRconstant_value表丢失");
            }

            var row = table.GetDataRow(row => row.KEY == "INITIAL_LOVE_CHANCE");
            if (row == null)
            {
                throw new Exception("DRconstant_value丢失KEY");
            }

            _maxBlood = int.Parse(row.PARAMS);
            return _maxBlood.Value;
        }

        /// <summary>
        /// 提示需要看广告的次数
        /// </summary>
        public static int TIPS_AD_TIMES()
        {
            var table = ShareIt.GF.Entry.DataTable.GetDataTable<DRconstant_value>();
            if (table == null)
            {
                throw new Exception("DRconstant_value表丢失");
            }

            var row = table.GetDataRow(row => row.KEY == "TIPS_AD_TIMES");
            if (row == null)
            {
                throw new Exception("DRconstant_value丢失KEY");
            }


            return int.Parse(row.PARAMS);
        }

        /// <summary>
        /// 是否需要显示插屏
        /// </summary>
        /// <param name="level"></param>
        public static bool NeedShowInterstitial(int level, int playLevelCount)
        {
            var table = ShareIt.GF.Entry.DataTable.GetDataTable<DRconstant_value>();
            if (table == null)
            {
                return false;
            }

            var row = int.Parse(table.GetDataRow(row => row.KEY == "INTER_AD_NEW_PROTECT_STAGE_1").PARAMS);
            if (level <= row)
            {
                var s1 = int.Parse(table.GetDataRow(row => row.KEY == "INTER_AD_NEW_PROTECT_STAGE_1_FREQ").PARAMS);
                if (s1 != 0 && (playLevelCount - _interstitialCount >= s1))
                {
                    _interstitialCount = playLevelCount;
                    return true;
                }
                return false;
            }
            else
            {
                var s2 = int.Parse(table.GetDataRow(row => row.KEY == "INTER_AD_NEW_PROTECT_STAGE_2_FREQ").PARAMS);
                if (playLevelCount - _interstitialCount >= s2)
                {
                    _interstitialCount = playLevelCount;
                    return true;
                }
                return false;
            }
        }
    }
}