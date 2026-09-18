using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MovementStstem
{
    //继承接口方法 用于血量计算 负责动画和销毁
    public class Enemy : MonoBehaviour,IDamageable
    {
        [field: Header("Animations")]
        [field: SerializeField] public EnemyAnimationData AnimationData { get; private set; }

        [SerializeField] private float maxHealth = 100f;
        private float currentHealth;
        private bool isDead;

        //先缓存Animator组件，避免每次都GetComponent
        private Animator animator;

        //day6 敌人死亡事件，其他系统可以订阅
        public event Action<Enemy> OnDied; 

        private void Awake()
        {
            //缓存Animator组件，优先在本物体查找，找不到再在子物体中查找
            animator = GetComponent<Animator>();
            if (animator == null)
            {
                animator = GetComponentInChildren<Animator>();
            }

            //确保动画数据不为空，重新挂载脚本时 Inspector 可能未赋值
            if (AnimationData == null)
            {
                AnimationData = new EnemyAnimationData();
            }
            AnimationData.Initialize();
        }

        private void Start()
        {
            currentHealth = maxHealth;
        }

        #region IDamageable接口方法
        public void TakeDamage(float damage)
        {
            //如果已经死亡或正在死亡，不再处理伤害
            if (isDead || currentHealth <= 0f)
            {
                return;
            }

            currentHealth -= damage;
            Debug.Log($"敌人受到{damage}点伤害，剩余血量：{currentHealth}");

            if (currentHealth <= 0f)
            {
                Die();
            }
            else
            {
                //触发受击动画，参考玩家状态机：SetTrigger 后由动画过渡自动消费
                animator.SetTrigger(AnimationData.HitedParameterName);
            }
        }
        #endregion
        #region Main Methods主要方法
        private void Die()
        {
            if (isDead)
            {
                return;
            }

            isDead = true;
            Debug.Log("敌人死亡");

            //触发死亡事件，通知其他系统 算是观察者模式的体现
            OnDied?.Invoke(this);

            //使用 Trigger 触发死亡动画，避免 Bool 导致的状态闪烁
            animator.SetTrigger(AnimationData.DeadParameterName);

            //死亡后禁用碰撞体，避免继续被命中或阻挡玩家
            Collider col = GetComponent<Collider>();
            if (col == null)
            {
                col = GetComponentInChildren<Collider>();
            }
            if (col != null)
            {
                col.enabled = false;
            }

            //延迟销毁，给死亡动画播放时间
            Destroy(gameObject, 2f);
        }
        #endregion
    }
}
