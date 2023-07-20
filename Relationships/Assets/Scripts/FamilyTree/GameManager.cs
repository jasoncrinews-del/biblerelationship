using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.FamilyTree.DataTableHelper;
using Assets.Scripts.FamilyTree.UIForms;
using CasualFramework;
using GameAnalyticsSDK;
using LionStudios.Suite.Analytics;
using ShareIt.Base;
using Singleton;
using UnityEngine;

namespace Assets.Scripts.FamilyTree
{
    internal sealed class GameManager : MonoSingletonDontDestroy<GameManager>
    {
        #region 变量

        internal enum EGameStatus
        {
            Running,
            Complete,
        }

        /// <summary>
        /// 每个小节已经拼好的人物ID (每小节开始时重置)
        /// </summary>
        public List<int> CorrectPeopleId { get; private set; } = new();

        /// <summary>
        /// 当前关卡(每关卡开始前重置)
        /// </summary>
        public DRlevel LevelData { get; private set; }

        /// <summary>
        /// 当前小节(每小节开始前重置)
        /// </summary>
        public DRsub_level SubLevelData { get; private set; }

        /// <summary>
        /// 存档
        /// </summary>
        public SaveFile Save { get; private set; }

        /// <summary>
        /// 游戏状态
        /// </summary>
        public EGameStatus GameStatus { get; private set; }

        /// <summary>
        /// 每重玩一次加1
        /// </summary>
        public int PlayLevelCount { get; private set; }

        /// <summary>
        /// 重试次数
        /// </summary>
        private int _retryCount;

        #endregion


        #region 生命周期


        #endregion


        #region 对外接口

        /// <summary>
        /// 开始 示例：GameManager.Instance.StartGame();
        /// </summary>
        public void StartGame()
        {
            // 显示Loading
            if (SplashUI.Instance != null)
            {
                SplashUI.Instance.gameObject.SetActive(true);
            }

            // 读存档
            Save = SaveMgr<SaveFile>.Instance.Get();

            if (!Save.Initialized)
            {
                Save.Initialized = true;
                Save.Blood = DRconstant_valueHelper.INITIAL_LOVE_CHANCE();
            }

            // 重新开始
            Restart();
        }

        /// <summary>
        /// 提示列表中是否有已经达成条目
        /// </summary>
        /// <param name="condition">某条目需要拼好的人</param>
        /// <returns></returns>
        public bool IsHintComplete(int[] condition)
        {
            return condition.All(i => CorrectPeopleId.Contains(i));
        }

        #endregion


        #region 自身功能

        /// <summary>
        /// 重新开始关卡
        /// </summary>
        private void Restart()
        {
            // 清状态
            GameStatus = EGameStatus.Running;
            Save.Summary = 1; // 策划需求是：小节进度不保存
            CorrectPeopleId.Clear();
            LevelData = DRlevelHelper.GetLevel(Save.Level);
            SubLevelData = LevelData.GetSubLevelByIndex(Save.Summary);

            // 打开游戏界面
            UIManager.OpenUIForm(UIFormId.MainForm, null, uiForm =>
            {
                if (uiForm == null)
                {
                    throw new Exception("打开界面失败");
                }

                // 初始化
                if (uiForm.TryGetComponent<MainForm>(out var sc))
                {
                    sc.ReloadLevel(this, IsAvatarRight, OnAvatarDragEnd);
                    SoundManager.PlaySound("1");
                }

                // 全局通知
                MessageManager.Fire(MessageId.UpdateBlood);
                MessageManager.Fire(MessageId.UpdateProgress);
                MessageManager.Fire(MessageId.UpdateLevel);

                if (SplashUI.Instance != null)
                {
                    SplashUI.Instance.gameObject.SetActive(false);
                }
            });

            ShareIt.Instance.TrackingManager.TrackEvent("level_start", new Dictionary<object, object>()
            {
                { "level_id",Save.Level },
            });

            ShareIt.Instance.TrackingManager.TrackProgress("Progression", GAProgressionStatus.Start, Save.Level.ToString(), "-1");

            LionAnalytics.LevelStart(Save.Level);
        }

        /// <summary>
        /// 进入下一个大关
        /// </summary>
        /// <returns>是否进入成功</returns>
        private bool TryEnterNextLevel()
        {
            if (Save.Blood <= 0)
            {
                // 血扣完了
                return false;
            }

            if (Save.Summary >= LevelData.GetSubLevelCount()) // 所有子关卡都结束，那么才能进入下一关卡
            {
                if (Save.Level < DRlevelHelper.GetLevelIdRange().Item2)
                {
                    Save.Level += 1;
                }

                Save.Summary = 1;
                return true;
            }

            return false;
        }

        /// <summary>
        /// 进入下一小节
        /// </summary>
        /// <returns>是否进入成功</returns>
        private bool TryEnterNextSubLevel()
        {
            if (Save.Blood <= 0)
            {
                // 血扣完了
                return false;
            }

            if (Save.Summary < LevelData.GetSubLevelCount())
            {
                Save.Summary += 1;
                return true;
            }

            return false;
        }

        /// <summary>
        /// 头像拖拽结束
        /// </summary>
        private void OnAvatarDragEnd()
        {
            if (GameStatus == EGameStatus.Complete)
            {
                return;
            }

            do
            {
                if (Save.Blood <= 0)
                {
                    // 全局更新血量
                    Save.Blood = 0;
                    GameStatus = EGameStatus.Complete;
                    MessageManager.Fire(MessageId.UpdateBlood);
                    _retryCount += 1;

                    // 结算
                    UIManager.OpenUIForm(UIFormId.MainForm, null, form =>
                    {
                        var sc = form.GetComponent<MainForm>();
                        sc.Settlement(this, () =>
                        {
                            Save.Blood += 1;
                            PlayLevelCount += 1;
                            GameStatus = EGameStatus.Running;
                            MessageManager.Fire(MessageId.UpdateBlood);
                            MessageManager.Fire(MessageId.UpdateProgress);
                            LionAnalytics.LevelRestart(Save.Level, _retryCount);
                        });
                    });

                    ShareIt.Instance.TrackingManager.TrackEvent("level_fail", new Dictionary<object, object>()
                    {
                        { "level_id",Save.Level },
                    });

                    ShareIt.Instance.TrackingManager.TrackProgress("Progression", GAProgressionStatus.Fail, Save.Level.ToString(), "-1");

                    LionAnalytics.LevelFail(Save.Level, _retryCount);
                    break;
                }

                // 达成本小节
                if (CorrectPeopleId.Count == SubLevelData.GetMissPeople().Count)
                {
                    // 是否可以进行下一个小节
                    if (TryEnterNextSubLevel())
                    {
                        // 进入下一小节
                        UIManager.OpenUIForm(UIFormId.MainForm, null, form =>
                        {
                            // 更新至下一小节配置
                            CorrectPeopleId.Clear();
                            SubLevelData = LevelData.GetSubLevelByIndex(Save.Summary);

                            var sc = form.GetComponent<MainForm>();
                            sc.NextSubLevel(this);
                        });
                        break;
                    }

                    // 是否可以进行下一个大关
                    if (TryEnterNextLevel())
                    {
                        PlayLevelCount += 1;
                        GameStatus = EGameStatus.Complete;
                        UIManager.OpenUIForm(UIFormId.MainForm, null, form =>
                        {
                            // 结算
                            var sc = form.GetComponent<MainForm>();
                            sc.Settlement(this, Restart);
                        });

                        ShareIt.Instance.TrackingManager.TrackEvent("level_pass", new Dictionary<object, object>()
                        {
                            { "level_id",Save.Level },
                        });

                        ShareIt.Instance.TrackingManager.TrackProgress("Progression", GAProgressionStatus.Complete, Save.Level.ToString(), "-1");
                        LionAnalytics.LevelComplete(Save.Level, _retryCount);
                        _retryCount = 0;
                        break;
                    }

                    throw new Exception("游戏无法继续下去");
                }

                // 否则继续游戏
            } while (false);
        }

        /// <summary>
        /// 判断头像是否拖拽对了
        /// </summary>
        /// <returns></returns>
        private bool IsAvatarRight(int peopleId, string posName)
        {
            // 头像和位置的对应关系
            var posInfo = SubLevelData.GetMissPeople();
            if (!posInfo.ContainsKey(peopleId))
            {
                SoundManager.PlaySound("4");
                return false;
            }

            // 判断是否正确
            if (posInfo[peopleId] == posName)
            {
                if (!CorrectPeopleId.Contains(peopleId))
                {
                    CorrectPeopleId.Add(peopleId);
                }
                SoundManager.PlaySound("3");
                return true;
            }

            // 错了要扣血
            Save.Blood = Mathf.Clamp(Save.Blood - 1, 0, int.MaxValue);
            SoundManager.PlaySound("4");
            return false;
        }

        private void OnApplicationPause()
        {
            ShareIt.Instance.TrackingManager.TrackProgress("Progression", GAProgressionStatus.Undefined, Save.Level.ToString(), "-1");
        }

        #endregion     
    }
}