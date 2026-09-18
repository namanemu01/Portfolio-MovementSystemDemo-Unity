using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MovementStstem
{
    //Day6 任务管理器：管任务状态、订阅敌人死亡事件、更新进度、通知 UI
    public class QuestManager : MonoBehaviour
    {
        [field: SerializeField] //引用过来里面的数据
        public QuestSO CurrentQuest {  get; private set; }

        //运行时变化的数据不需要手动改
        public int CurrentKillCount {  get; private set; }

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
            CurrentKillCount++;

            enemy.OnDied -= OnEnemyDied;

            Debug.Log($"当前击杀数{CurrentKillCount}/{CurrentQuest.TargetKillCount}");
        }

        #endregion
    }
}
