using System.Collections.Generic;
using UnityEngine;

namespace MovementStstem
{
    /// <summary>
    /// 攻击触发器组件，用于检测玩家的攻击范围和敌人碰撞
    /// </summary>
    public class PlayerAttackTrigger : MonoBehaviour
    {
        //day5-2
        private GameObject currentEffectPrefab;
        private float currentEffectLifeTime;



        [SerializeField] private float damage = 10f; // 攻击伤害值

        //记录当前攻击已经命中过的目标，避免同一攻击动作造成多次扣血
        private HashSet<IDamageable> damagedTargets = new HashSet<IDamageable>();

        //开始新的一段攻击时调用，清空命中记录
        public void ResetDamagedTargets()
        {
            damagedTargets.Clear();
        }

        private void OnTriggerEnter(Collider other)
        {
            
            

            // 过滤玩家自身及其子物体
            if (other.transform.IsChildOf(transform.root))
            {
                return;
            }

            // 优先在当前物体查找 IDamageable，找不到则向上查找父物体
            IDamageable damageable = FindDamageable(other.transform);

            if (damageable == null)
            {
                return;
            }

            //同一攻击已经命中过该目标，跳过
            if (damagedTargets.Contains(damageable))
            {
                return;
            }

            Debug.Log($"攻击触发器碰到：{other.name}，Layer：{LayerMask.LayerToName(other.gameObject.layer)}");
            damagedTargets.Add(damageable);
            damageable.TakeDamage(damage);

            //触发伤害的时候获得特效,如果不是空的，那就调用
            if(currentEffectPrefab != null)
            {
                //命中点应该取碰撞体的最近点
                Vector3 hitPoint = other.ClosestPoint(transform.position);
                GameObject effect = ObjectPoolManager.Instance.GetObject(currentEffectPrefab, hitPoint, Quaternion.identity);

                if (effect.TryGetComponent<PooledObject>(out PooledObject pooled))
                {
                    pooled.Init(currentEffectPrefab, currentEffectLifeTime);
                }
                else
                {
                    // 如果预制体上没挂 PooledObject，自动挂一个
                    PooledObject autoPooled = effect.AddComponent<PooledObject>();
                    autoPooled.Init(currentEffectPrefab, currentEffectLifeTime);
                }
       
            }
        }

        public static IDamageable FindDamageable(Transform target)
        {
            Transform current = target;
            while (current != null)
            {
                if (current.TryGetComponent<IDamageable>(out IDamageable damageable))
                {
                    return damageable;
                }
                current = current.parent;
            }
            return null;
        }

        /// <summary>
        /// 获取当前的特效,暴露一个接口
        /// </summary>
        public void SetCurrentEffect(GameObject prefab,float lifeTime)
        {
            currentEffectPrefab = prefab;
            currentEffectLifeTime = lifeTime;
        }
    }
}
