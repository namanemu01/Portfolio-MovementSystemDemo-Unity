using System;
using UnityEngine;

namespace MovementStstem
{

    /// <summary>
    /// Day3 负责连招 与简单框架，虽说现在还没框架
    /// </summary>
    [Serializable]//显示在so上
    public class PlayerAttackData 
    {
        //这里面就装
        [field: SerializeField] public string AttackName { get; private set; }
        [field: SerializeField] public float Damage { get; private set; } = 10f;
        [field: SerializeField] public float StaminaCost { get; private set; } = 15f;
        //开始多久可以下一段
        [field: SerializeField] public float ComboWindowStart { get; private set; } = 0.3f;
        //多久为止可以下一段，意思是后面就不能再触发连招了
        [field: SerializeField] public float ComboWindowEnd { get; private set; }  = 0.8f;
        [field: SerializeField] public float AttackDuration { get; private set; } = 0.8f;


        // 该段攻击时角色向前移动的速度，0 表示原地攻击，因为飞踢没有位移
        [field: SerializeField]
        [field: Range(0f, 20f)]//划片值
        public float MovementSpeed
        {
            get; private set;
        }

        // 攻击位移速度曲线：x 轴为攻击进度（0~1），y 轴为速度倍率（0~1）
        // 用于让移动有起跳加速、落地减速的变化，而不是匀速滑行
        [field: SerializeField] public AnimationCurve MovementSpeedCurve { get; private set; }

        //day5-2
        //设置预制体，停留时长，这个是触发伤害了出现的特效
        [field: SerializeField] public GameObject HitEffectPrefab { get; private set; }
        [field: SerializeField][field: Min(0.01f)] public float HitEffectLifeTime { get; private set; } = 0.5f;

        // 挥拳特效（攻击开始时就播放，不需要命中）
        [field: SerializeField] public GameObject SwingEffectPrefab { get; private set; }
        [field: SerializeField][field: Min(0.01f)] public float SwingEffectLifetime { get; private set; } = 0.3f;

    }
}
