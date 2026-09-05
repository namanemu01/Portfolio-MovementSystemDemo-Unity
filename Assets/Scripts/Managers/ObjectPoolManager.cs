using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;


namespace MovementStstem
{
    
    public class ObjectPoolManager : MonoBehaviour
    {
        //进行一个单例
        public static ObjectPoolManager Instance {  get; private set; }

        private Dictionary<GameObject,ObjectPool<GameObject>> pools= new Dictionary<GameObject, ObjectPool<GameObject>>();

        //单例初始化
        private void Awake()
        {
            if(Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        /// <summary>
        /// 进行实例化对象池,第一次写对象池，记得反思和总结
        /// </summary>
        /// <param name="prefab"></param>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <returns></returns>
        public GameObject GetObject(GameObject prefab,Vector3 position,Quaternion rotation)
        {
            //如果没有的话就先创建
            if(!pools.TryGetValue(prefab,out ObjectPool<GameObject> pool))
            {
                pool = new ObjectPool<GameObject>(
                    createFunc: () => Instantiate(prefab),
                    actionOnGet: obj => obj.SetActive(true),
                    actionOnRelease: obj => obj.SetActive(false),
                    actionOnDestroy: obj => Destroy(obj),
                    collectionCheck: false,
                    defaultCapacity:5,
                    maxSize:20
                    );
                //创建出来添加
                pools.Add(prefab,pool);
            }
            //让实例化出来的东西等于传入的数据
            GameObject instance = pool.Get();
            instance.transform.position = position;
            instance.transform.rotation = rotation;
            return instance;
        }
        public void ReleaseGO(GameObject instance,GameObject prefab)
        {
            //如果有了就销毁
            if(pools.TryGetValue(prefab, out ObjectPool<GameObject> pool))
            {
                pool.Release(instance);
            }
            else
            {
                Destroy(instance);
            }
        }
    }
}
