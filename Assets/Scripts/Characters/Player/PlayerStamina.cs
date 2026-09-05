using UnityEngine;

namespace MovementStstem
{
    /// <summary>
    /// Day 2: 玩家体力系统
    /// 负责体力的消耗、恢复，以及向外部提供查询/消耗接口。
    /// 恢复逻辑在 Update 中执行，是否恢复由当前状态通过 SetCanRegen 控制。
    /// </summary>
    public class PlayerStamina : MonoBehaviour
    {
        private Player player;

        private float maxStamina;
        private float regenRate;
        private bool canRegen = true;

        //当前体力
        public float CurrentStamina { get; private set; }
        public float MaxStamina => maxStamina;

        //Day 2 Debug: 用于控制日志频率
        private float lastLogStamina;

        //private float baseYanchi = 5f;
        //private float yanchi = 10f;
        //private float currtime;

        private void Awake()
        {
            player = GetComponent<Player>();
        }

        private void Start()
        {
            if (player == null || player.Data == null)
            {
                Debug.LogError("[PlayerStamina] 需要挂在 Player 上，且 Player.Data 已赋值！", this);
                enabled = false;
                return;
            }

            maxStamina = player.Data.GroundedData.MaxStamina;
            regenRate = player.Data.GroundedData.StaminaRegenRate;
            CurrentStamina = maxStamina;
            lastLogStamina = CurrentStamina;
        }

        private void Update()
        {
            //currtime += Time.deltaTime;
            //float nowdelay = CurrentStamina > 0 ? baseYanchi : yanchi;
            //if (currtime < nowdelay) return;

            if (!canRegen)
            {
                return;
            }

            if (CurrentStamina >= maxStamina)
            {
                return;
            }
            

            float before = CurrentStamina;
            CurrentStamina = Mathf.Min(maxStamina, CurrentStamina + regenRate * Time.deltaTime);
            if (before != CurrentStamina)
            {
                LogStamina("恢复");
            }
        }

        /// <summary>
        /// Day 2 Debug: 输出体力日志，避免刷屏。
        /// </summary>
        private void LogStamina(string reason)
        {
            // 只有变化超过 1.0 或者是关键事件才打印
            if (Mathf.Abs(CurrentStamina - lastLogStamina) < 1f && !reason.Contains("开关") && !reason.Contains("消耗"))
            {
                return;
            }

            Debug.Log($"[Stamina] {reason} | 当前: {CurrentStamina:F1} / {maxStamina:F1}");
            lastLogStamina = CurrentStamina;
        }

        /// <summary>
        /// 设置当前状态是否允许恢复体力。
        /// </summary>
        public void SetCanRegen(bool value)
        {
            if (canRegen == value)
            {
                return;
            }

            canRegen = value;
            LogStamina(value ? "恢复开关：开启" : "恢复开关：关闭");
        }

        /// <summary>
        /// 查询当前体力是否足够。
        /// </summary>
        public bool HasEnough(float amount)
        {
            return CurrentStamina >= amount;
        }

        /// <summary>
        /// 尝试消耗指定体力，成功返回 true，失败不扣体力。
        /// </summary>
        public bool TryConsume(float amount)
        {
            if (!HasEnough(amount))
            {
                Debug.Log($"[Stamina] 消耗失败：需要 {amount:F1}，当前 {CurrentStamina:F1} / {maxStamina:F1}");
                return false;
            }

            //currtime = 0;

            CurrentStamina -= amount;
            LogStamina($"消耗 {amount:F1}");
            return true;
        }

        /// <summary>
        /// 按每秒速率持续消耗体力，结果不会低于 0。
        /// </summary>
        public void ConsumeOverTime(float amountPerSecond)
        {
            float before = CurrentStamina;

            //currtime = 0;

            CurrentStamina = Mathf.Max(0f, CurrentStamina - amountPerSecond * Time.deltaTime);

            if (before != CurrentStamina)
            {
                LogStamina("持续消耗");
            }
        }
    }
}
