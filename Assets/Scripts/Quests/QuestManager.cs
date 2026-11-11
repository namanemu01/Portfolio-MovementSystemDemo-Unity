using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MovementStstem
{
    //Day6 任务状态：未接取 → 进行中 → 已完成
    public enum QuestState
    {
        NotStarted,   //未接取
        InProgress,   //进行中
        Completed,    //已完成
    }

    //Day6 任务管理器：管任务状态、订阅敌人死亡事件、更新进度、通知 UI
    public class QuestManager : MonoBehaviour
    {
        [field: SerializeField] //引用过来里面的数据
        public QuestSO CurrentQuest {  get; private set; }

        //运行时变化的数据不需要手动改
        public int CurrentKillCount {  get; private set; }

        //当前任务状态，UI 面板后面会读它来显示不同界面
        public QuestState State { get; private set; } = QuestState.NotStarted;

        //任务完成时对外广播，UI 弹窗后面订阅它（和敌人死亡的 OnDied 同一个套路）
        public event Action OnQuestCompleted;

        private void Start()
        {
            //目前没有"接取"环节，开局自动进入进行中；
            //等接了 UI 接取按钮，这里改成由按钮调用 AcceptQuest()
            State = QuestState.InProgress;
        }

        /// <summary>
        /// 添加订阅 Registers是注册登记的意思
        /// </summary>
        /// <param name="enemy"></param>
        public void RegisterEnemy(Enemy enemy)
        {
            //意为把在敌人死这个方法挂载到在敌人死了发出消息这个时候，敌人发布死亡通知时顺便执行这个方法。
            enemy.OnDied += OnEnemyDied;
            
        }
   
        #region ReMethod
        private void OnEnemyDied(Enemy enemy)
        {
            //只有进行中的任务才计数，已完成后再杀怪不累加（修 6/5 的 bug）
            if (State != QuestState.InProgress)
            {
                enemy.OnDied -= OnEnemyDied;
                return;
            }

            //进度封顶：达到目标数量后不再 +1，显示最多就是 5/5
            if (CurrentKillCount < CurrentQuest.TargetKillCount)
            {
                CurrentKillCount++;
            }

            enemy.OnDied -= OnEnemyDied;

            Debug.Log($"当前击杀数{CurrentKillCount}/{CurrentQuest.TargetKillCount}");

            //达到目标数量：任务完成，只触发一次
            if (CurrentKillCount >= CurrentQuest.TargetKillCount)
            {
                CompleteQuest();
            }
        }

        //完成任务：切状态 + 广播事件（现在先打日志，UI 弹窗订阅这个事件即可）
        private void CompleteQuest()
        {
            State = QuestState.Completed;
            Debug.Log($"任务【{CurrentQuest.Title}】完成！");
            OnQuestCompleted?.Invoke();
        }

        //后面 UI 接取按钮会调用这里，把任务从未接取切到进行中
        public void AcceptQuest()
        {
            if (State != QuestState.NotStarted)
            {
                return;
            }

            State = QuestState.InProgress;
        }
        #endregion
    }
}
