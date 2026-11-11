using UnityEngine;

namespace MovementStstem
{
    //Day6 刷怪点：生成敌人，并代办"登记到任务系统"
    public class SpawnPoint : MonoBehaviour
    {
        [field: Header("生成配置")]
        [field: SerializeField] public Enemy EnemyPrefab { get; private set; }      //敌人预制体
        [field: SerializeField] public float SpawnRadius { get; private set; } = 5f; //生成半径
        [field: SerializeField] public int BatchCount { get; private set; } = 2;     //一批生成几个

        [field: Header("生成节奏")]
        [field: SerializeField] public float SpawnInterval { get; private set; } = 5f; //每隔几秒刷一批
        [field: SerializeField][field: Range(1, 50)] public int MaxAliveCount { get; private set; } = 6; //场上最多同时存在几只

        [field: Header("登记目标")]
        [field: SerializeField] public QuestManager QuestManager { get; private set; } //刷出来的怪登记给谁

        /// <summary>
        /// 开局先刷一批，之后按固定间隔持续刷
        /// </summary>
        private void Start()
        {
            if (EnemyPrefab == null)
            {
                Debug.LogError($"{name} 没有配置 EnemyPrefab，刷怪点不会工作", this);
                return;
            }

            if (QuestManager == null)
            {
                Debug.LogError($"{name} 没有配置 QuestManager，打死的敌人不会计入任务", this);
                return;
            }

            if (ObjectPoolManager.Instance == null)
            {
                Debug.LogError($"{name} 找不到 ObjectPoolManager，无法生成敌人", this);
                return;
            }

            SpawnBatch();
            //按固定间隔循环调用 SpawnBatch（interval 秒后第一次执行，之后每隔 interval 秒一次）
            InvokeRepeating(nameof(SpawnBatch), SpawnInterval, SpawnInterval);
        }

        //生成一批
        private void SpawnBatch()
        {
            for (int i = 0; i < BatchCount; i++)
            {
                //达到存活上限就不再生成，避免无限堆积
                if (GetAliveCount() >= MaxAliveCount)
                {
                    break;
                }

                SpawnOne();
            }
        }

        //生成一个敌人并登记
        private void SpawnOne()
        {
            //以自己为中心，在半径内随机取一点（只取水平面，y 保持和刷怪点同高）
            Vector3 randomOffset = Random.insideUnitSphere * SpawnRadius;
            randomOffset.y = 0f;
            Vector3 spawnPos = transform.position + randomOffset;

            //从对象池取出一个敌人，第一次取时池子会自己创建并预热
            GameObject instance = ObjectPoolManager.Instance.GetObject(
                EnemyPrefab.gameObject,
                spawnPos,
                Quaternion.identity);
            Enemy enemy = instance.GetComponent<Enemy>();

            //取出时必须重置状态，否则用的是上一世留下的状态
            enemy.Init(EnemyPrefab.gameObject);

            //代办登记：从此这只敌人死了会通知任务系统
            QuestManager.RegisterEnemy(enemy);
        }

        /// <summary>
        /// 当前存活敌人数：以池子借出未归还的数量为准
        /// </summary>
        private int GetAliveCount()
        {
            return ObjectPoolManager.Instance.GetActiveCount(EnemyPrefab.gameObject);
        }
    }
}
