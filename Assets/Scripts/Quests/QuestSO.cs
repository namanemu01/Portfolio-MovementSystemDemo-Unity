using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MovementStstem
{
    //Day6 任务数据：一条任务配一个 .asset 资产， QuestManager 运行时读取
    [CreateAssetMenu(fileName = "Quest", menuName = "Custom/Quests/Quest", order = 0)]
    public class QuestSO : ScriptableObject
    {
        [field:Header("任务标题")]
        [field: SerializeField] public string Title { get; private set; }

        [field: Header("任务描述")]
        [field: SerializeField] public string Description { get; private set; }

        [field: Header("目标击杀数量")]
        [field: SerializeField] public int TargetKillCount { get; private set; }

        [field: Header("奖励描述")]
        [field: SerializeField] public string RewardDescription { get; private set; }
    }
}
