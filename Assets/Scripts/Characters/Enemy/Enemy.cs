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
        //碰撞体也缓存起来，死亡时要关、复用时又要开
        private Collider enemyCollider;

        //day6 敌人死亡事件，其他系统可以订阅
        public event Action<Enemy> OnDied;
        //制作敌人预制体,表示来源
        private GameObject enemySourcePrefab;


        private void Awake()
        {
            //缓存Animator组件，优先在本物体查找，找不到再在子物体中查找
            animator = GetComponent<Animator>();
            if (animator == null)
            {
                animator = GetComponentInChildren<Animator>();
            }

            //碰撞体同样先缓存，优先本物体，找不到再在子物体中查找
            enemyCollider = GetComponent<Collider>();
            if (enemyCollider == null)
            {
                enemyCollider = GetComponentInChildren<Collider>();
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
            if (enemyCollider != null)
            {
                enemyCollider.enabled = false;
            }

            //等死亡动画播完，再把实例还回对象池
            StartCoroutine(ReleaseAfterDeath());
        }

        /// <summary>
        /// 作用是动画播放之后回收实例，如果没有的话就不销毁
        /// </summary>
        /// <returns></returns>
        private IEnumerator ReleaseAfterDeath()
        {
            //先等一帧，让 SetTrigger 生效、动画真正切到死亡状态
            yield return null;

            //过渡的这 0.1 秒里读到的还是上一个状态，所以等过渡结束再取时长
            float transitionTimer = 0f;
            while (animator.IsInTransition(0) && transitionTimer < 1f)
            {
                transitionTimer += Time.deltaTime;
                yield return null;
            }

            //直接问 Animator 要当前状态的时长，也就是死亡动画的长度
            yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);
            Debug.Log($"死亡动画时长：{animator.GetCurrentAnimatorStateInfo(0).length}，回收敌人");

            //没有来源预制体（场景里手摆的敌人）或池子不存在时，退回销毁
            if (ObjectPoolManager.Instance != null && enemySourcePrefab != null)
            {
                ObjectPoolManager.Instance.ReleaseGO(gameObject, enemySourcePrefab);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// 初始化敌人实例，记录来源预制体，便于对象池回收
        /// </summary>
        /// <param name="prefab"></param>
        public void Init(GameObject prefab)
        {
            enemySourcePrefab = prefab;
            ResetForReuse();
        }

        /// <summary>
        /// 重置敌人状态以便复用：血量、死亡标记、碰撞体、动画都要回到活着的状态
        /// </summary>
        private void ResetForReuse()
        {
            currentHealth = maxHealth;
            isDead = false;

            //碰撞体在 Die() 里被关掉了，不复用出来的就是打不中的幽灵
            if (enemyCollider != null)
            {
                enemyCollider.enabled = true;
            }

            //清掉上一世残留的 Trigger，再把动画复位回默认的 Idle
            animator.ResetTrigger(AnimationData.DeadParameterName);
            animator.ResetTrigger(AnimationData.HitedParameterName);
            animator.Rebind();
            animator.Update(0f);
        }
        #endregion
    }
}
