namespace Assets.Scripts.FamilyTree.Part
{
    /// <summary>
    /// 管理人物列表
    /// </summary>
    internal sealed class MainFormHint : MainFormPart
    {
        /// <summary>
        /// 显示指引
        /// </summary>
        /// <param name="gameMgr"></param>
        internal void ShowHint(GameManager gameMgr)
        {
            gameObject.SetActive(false);

            var level = gameMgr.Save.Level;
            var stage = gameMgr.Save.Summary;

            var key = $"p_{level}_{stage}";
            for (var i = 0; i < transform.childCount; ++i)
            {
                var child = transform.GetChild(i);
                if (child.name == key)
                {
                    gameObject.SetActive(true);
                    child.gameObject.SetActive(true);
                }
                else
                {
                    child.gameObject.SetActive(false);
                }
            }
        }

        /// <summary>
        /// 隐藏指引
        /// </summary>
        /// <param name="gameMgr"></param>
        internal void HideHint(GameManager gameMgr)
        {
            gameObject.SetActive(false);
        }
    }
}