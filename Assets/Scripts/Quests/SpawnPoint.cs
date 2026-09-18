using System.Collections;
using System.Collections.Generic;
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

        [field: Header("登记目标")]
        [field: SerializeField] public QuestManager QuestManager { get; private set; } //刷出来的怪登记给谁

        /// <summary>
        /// 开局先刷一批，之后按固定间隔持续刷
        /// </summary>
        private void Start()
        {
            SpawnBatch();
            //按固定间隔循环调用 SpawnBatch（interval 秒后第一次执行，之后每隔 interval 秒一次）
            InvokeRepeating(nameof(SpawnBatch), SpawnInterval, SpawnInterval);
        }

        //生成一批
        private void SpawnBatch()
        {
            for (int i = 0; i < BatchCount; i++)
            {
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

            //Instantiate 返回的就是 Enemy 组件，不用 GetComponent
            Enemy enemy = Instantiate(EnemyPrefab, spawnPos, Quaternion.identity);

            //代办登记：从此这只敌人死了会通知任务系统
            QuestManager.RegisterEnemy(enemy);
        }
    }
}
