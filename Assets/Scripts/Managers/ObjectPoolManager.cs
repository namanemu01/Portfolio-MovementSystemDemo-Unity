using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace MovementStstem
{
    public class ObjectPoolManager : MonoBehaviour
    {
        //进行一个单例
        public static ObjectPoolManager Instance { get; private set; }

        //每个预制体对应一个池子
        private Dictionary<GameObject, ObjectPool<GameObject>> pools = new Dictionary<GameObject, ObjectPool<GameObject>>();

        //记录每个池子借出去的对象，用于回收校验和统计存活数量
        private Dictionary<GameObject, HashSet<GameObject>> rented = new Dictionary<GameObject, HashSet<GameObject>>();

        //池子里的对象统一挂在这个节点下，Hierarchy 不会乱
        private Transform poolRoot;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            poolRoot = new GameObject("Pools").transform;
            poolRoot.SetParent(transform, false);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>
        /// 进行实例化对象池,第一次写对象池，记得反思和总结
        /// </summary>
        /// <param name="prefab"></param>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <returns></returns>
        public GameObject GetObject(GameObject prefab, Vector3 position, Quaternion rotation)
        {
            if (prefab == null)
            {
                return null;
            }

            //如果没有的话就先创建
            if (!pools.TryGetValue(prefab, out ObjectPool<GameObject> pool))
            {
                pool = new ObjectPool<GameObject>(
                    createFunc: () =>
                    {
                        GameObject instance = Instantiate(prefab);
                        instance.SetActive(false);
                        return instance;
                    },
                    actionOnGet: obj => obj.SetActive(true),
                    actionOnRelease: obj => obj.SetActive(false),
                    actionOnDestroy: obj => Destroy(obj),
                    collectionCheck: false,
                    defaultCapacity: 5,
                    maxSize: 20
                    );
                //创建出来添加
                pools.Add(prefab, pool);
                rented.Add(prefab, new HashSet<GameObject>());

                //先把池子灌满，避免第一次刷怪时集中 Instantiate 卡一下
                Prewarm(pool);
            }
            //让实例化出来的东西等于传入的数据
            GameObject instance = pool.Get();
            rented[prefab].Add(instance);

            //池子里的对象挂在管理器下，取出后放回场景根节点
            instance.transform.SetParent(null, true);
            instance.transform.position = position;
            instance.transform.rotation = rotation;
            return instance;
        }

        /// <summary>
        /// Unity 2022 的 ObjectPool 没有 Prewarm 方法，用取出再放回的方式预热
        /// </summary>
        private void Prewarm(ObjectPool<GameObject> pool)
        {
            List<GameObject> temp = new List<GameObject>();
            for (int i = 0; i < 5; i++)
            {
                temp.Add(pool.Get());
            }
            for (int i = 0; i < temp.Count; i++)
            {
                pool.Release(temp[i]);
            }
        }

        public void ReleaseGO(GameObject instance, GameObject prefab)
        {
            //如果有了就回收，没有就销毁
            if (prefab != null && pools.TryGetValue(prefab, out ObjectPool<GameObject> pool))
            {
                //重复回收同一个对象会让池子状态错乱，直接忽略
                if (!rented[prefab].Remove(instance))
                {
                    return;
                }

                instance.transform.SetParent(poolRoot, false);
                pool.Release(instance);
            }
            else
            {
                Destroy(instance);
            }
        }

        /// <summary>
        /// 当前借出去、还没回收的数量
        /// </summary>
        public int GetActiveCount(GameObject prefab)
        {
            if (prefab != null && rented.TryGetValue(prefab, out HashSet<GameObject> set))
            {
                return set.Count;
            }
            return 0;
        }
    }
}
