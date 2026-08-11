using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MovementStstem
{

    /// <summary>
    /// Day3 负责连招 与简单框架，虽说现在还没框架
    /// </summary>
    [Serializable]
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
        

    }
}
