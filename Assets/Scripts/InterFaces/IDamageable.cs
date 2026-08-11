
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MovementStstem
{
        //这是一个受伤的接口逻辑 所有受伤的对象都需要实现这个接口
        //从而攻击方不用去关心受伤方的具体实现 只需要调用这个接口就可以了
        public interface IDamageable
        {
            public void TakeDamage(float damage);
        }



}
