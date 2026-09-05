using System.Collections;
using UnityEngine;

namespace MovementStstem
{
    /// <summary>
    /// 用来挂到对象上，记录来自哪个预制体，到时间自动回收
    /// </summary>
    public class PooledObject : MonoBehaviour
    {
        public GameObject Prefab {  get;  set; }
        public float LifeTime {  get;  set; }

        //第一次写协程记得反思和总结
        /// <summary>
        /// 初始化调用
        /// </summary>
        /// <param name="prefab"></param>
        /// <param name="lifeTime"></param>
        public void Init(GameObject prefab, float lifeTime)
        {
            Prefab = prefab;
            LifeTime = lifeTime > 0f ? lifeTime : 1f;

            StopAllCoroutines();
            StartCoroutine(ReleaseAfterLifeTime());
        }
        private IEnumerator ReleaseAfterLifeTime()
        {
            yield return new WaitForSeconds(LifeTime);
            //执行销毁逻辑
            ReturnToPool();
        }

        private void ReturnToPool()
        {
            if(ObjectPoolManager.Instance !=null && Prefab != null)
            {
                ObjectPoolManager.Instance.ReleaseGO(gameObject, Prefab);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
