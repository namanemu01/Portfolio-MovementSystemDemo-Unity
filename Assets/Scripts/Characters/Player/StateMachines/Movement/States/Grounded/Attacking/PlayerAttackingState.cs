using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


namespace MovementStstem
{
    public class PlayerAttackingState : PlayerGroundedState
    {

        //当前连招索引
        private int currentComboIndex;
        //当前攻击播放时长
        private float currentAttackTime;
        //是否预留预输入值
        private bool hasBufferedInput;

        //private float startTime;
        public PlayerAttackingState(PlayerMovementStateMachine playerMovementStateMachine) : base(playerMovementStateMachine)
        {
            
        }

        #region IState Methods接口方法
        public override void Enter()
        {
            stateMachine.ReusableData.MovementSpeedModifier = 0f;

            base.Enter();

            //day5 自动索敌
            AutoTargeting();

            StartAnimation(stateMachine.Player.AnimationData.AttackParemeterHash);

            //每次进入都从第一个开始
            currentComboIndex = 1;
            //没有预输入
            hasBufferedInput = false;

            //设置连招分段
            StartAttackSegment(currentComboIndex);

            //Day 2: 攻击期间不恢复体力
            stateMachine.Player.Stamina?.SetCanRegen(false);

            Debug.Log("攻击碰撞器已打开");
        }


        public override void Exit()
        {
            base.Exit();
            StopAnimation(stateMachine.Player.AnimationData.AttackParemeterHash);

            //恢复移动速度修饰符，避免退出攻击后无法移动
            stateMachine.ReusableData.MovementSpeedModifier = 1f;

            //关闭攻击碰撞器
            stateMachine.Player.AttackCollider.enabled = false;

            //重置预输入
            hasBufferedInput = false;
            //清除连招缓存
            stateMachine.Player.Animator.SetInteger(stateMachine.Player.AnimationData.AttackComboParemeterHash,0);

            //Day 2: 攻击结束恢复体力恢复
            stateMachine.Player.Stamina?.SetCanRegen(true);

            Debug.Log("攻击碰撞器已关闭");
        }
        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();

            List<PlayerAttackData> combo = GetAvailableCombo();
            PlayerAttackData currentAttack = combo[currentComboIndex - 1];

            // 如果当前攻击段配置了位移速度，就向前移动
            if (currentAttack.MovementSpeed > 0f)
            {
                Vector3 forward = stateMachine.Player.transform.forward;
                forward.y = 0f;
                forward.Normalize();

                // 按攻击进度采样速度曲线，让移动有起跳、冲刺、落地减速的变化
                float elapsedTime = Time.time - currentAttackTime;
                float progress = Mathf.Clamp01(elapsedTime / currentAttack.AttackDuration);
                float speedMultiplier = currentAttack.MovementSpeedCurve?.Evaluate(progress) ?? 1f;

                Vector3 velocity = forward * currentAttack.MovementSpeed * speedMultiplier;
                velocity.y = stateMachine.Player.Rigidbody.velocity.y;
                stateMachine.Player.Rigidbody.velocity = velocity;
            }
            else
            {
                //攻击期间只重置水平速度，保留垂直速度，避免破坏地面浮动导致穿模
                ResetHorizontalVelocity();
            }
           
        }
        public override void Update()
        {
            base.Update();
            //获取当前的连招列表
            List<PlayerAttackData> combo = GetAvailableCombo();

            //如果当前连招索引小于等于0或者大于连招列表长度，说明连招结束，切换到待机状态
            if (currentComboIndex <= 0 || currentComboIndex > combo.Count)
            {
                stateMachine.ChangeState(stateMachine.IdlingState);
                return;
            }

            //当前连招数据
            PlayerAttackData currentAttack = combo[currentComboIndex - 1];
            //当前段播放了多久
            float elapsedTime = Time.time - currentAttackTime;

            //
            if (hasBufferedInput)
            {
                if (elapsedTime >= currentAttack.ComboWindowStart && elapsedTime <= currentAttack.ComboWindowEnd)
                {
                    if (currentComboIndex < combo.Count)
                    {
                        hasBufferedInput = false;
                        //播放下一段攻击动画
                        StartAttackSegment(currentComboIndex + 1);
                        return;
                    }
                }
            }
            //如果当前播完了还没有预输入就回去
            if (elapsedTime >= currentAttack.AttackDuration)
            {
                stateMachine.ChangeState(stateMachine.IdlingState);
            }
        }

        #endregion

        #region Reusable Methods 可重用方法

        /// <summary>
        /// 进行一个自动索敌的操作，在140范围内寻找最近的敌人，设为目标
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        private void AutoTargeting()
        {
            Transform closestTarget = null;
            float closestDistance = float.MaxValue;

            Transform playerTransform = stateMachine.Player.transform;
            Vector3 playerPosition = playerTransform.position;
            Vector3 playerForward = playerTransform.forward;
            playerForward.y = 0f;
            playerForward.Normalize();

            //先设定140度
            Collider[] colliders = Physics.OverlapSphere(
                playerPosition,
                movementData.AutoTargetingRadius,
                movementData.AutoTargetingLayerMask
                );


            //寻找敌人层
            foreach(Collider col in colliders)
            {
                //如果是自己就下一个
                if(col.transform.IsChildOf(playerTransform))
                {
                    continue;
                }

                IDamageable damageable = PlayerAttackTrigger.FindDamageable(col.transform);
                //如果是不能受伤的
                if (damageable == null)
                {
                    continue;
                }

                //方向和距离
                Vector3 direction = col.transform.position - playerPosition;
                direction.y = 0f;

                float distance = direction.magnitude;

                //寻找角度范围内，如果大于范围就退出
                if (Vector3.Angle(playerForward,direction) > movementData.AutoTargetingAngle * 0.5f)
                {
                    continue;
                }
                //设置最小距离更新
                if(distance < closestDistance)
                {
                    closestDistance = distance;
                    closestTarget = col.transform;
                }
            }
            //敌人在角度范围内
            //最近的敌人，如果有就
            //修改玩家朝向然后返回
            if (closestTarget != null)
            {
                Vector3 targetDirection = closestTarget.position - playerPosition;
                targetDirection.y = 0f;
                playerTransform.rotation = Quaternion.LookRotation(targetDirection);
                Debug.Log($"索敌成功，转向：{closestTarget.name}");
            }
            else
            {
                Debug.Log("索敌失败，范围内无目标");
            }


        }

        /// <summary>
        /// 开始某一段攻击
        /// </summary>
        /// <param name="segmentIndex"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void StartAttackSegment(int segmentIndex)
        {
            List<PlayerAttackData> combo = GetAvailableCombo();
            if(segmentIndex <=0 || segmentIndex >combo.Count)
            {
                stateMachine.ChangeState(stateMachine.IdlingState);
                return;
            }

            //在这里更新当前连招数据
            currentComboIndex = segmentIndex;
            currentAttackTime = Time.time;
            PlayerAttackData attackData = combo[currentComboIndex - 1];

            //设置动画
            stateMachine.Player.Animator.SetInteger(stateMachine.Player.AnimationData.AttackComboParemeterHash, currentComboIndex);

            // 5-3生成挥拳特效
            if (attackData.SwingEffectPrefab != null && stateMachine.Player.EffectSpawnPoint != null)
            {
                GameObject swingEffect = ObjectPoolManager.Instance.GetObject(
                    attackData.SwingEffectPrefab,
                    stateMachine.Player.EffectSpawnPoint.position,
                    stateMachine.Player.EffectSpawnPoint.rotation
                );

                if (swingEffect.TryGetComponent<PooledObject>(out PooledObject pooled))
                {
                    pooled.Init(attackData.SwingEffectPrefab, attackData.SwingEffectLifetime);
                }
                else
                {
                    PooledObject autoPooled = swingEffect.AddComponent<PooledObject>();
                    autoPooled.Init(attackData.SwingEffectPrefab, attackData.SwingEffectLifetime);
                }
            }

            //打开攻击碰撞器
            stateMachine.Player.AttackCollider.enabled = true;

            //重置命中记录，避免上一段攻击影响本次  并且接取特效
            if (stateMachine.Player.AttackCollider.TryGetComponent<PlayerAttackTrigger>(out PlayerAttackTrigger trigger))
            {
                trigger.ResetDamagedTargets();

                //5-2攻击到的时候用的
                trigger.SetCurrentEffect(attackData.HitEffectPrefab, attackData.HitEffectLifeTime);
            }

            //消耗体力
            stateMachine.Player.Stamina?.TryConsume(attackData.StaminaCost);

            Debug.Log($"开始第 {currentComboIndex} 段攻击：{attackData.AttackName}");
        }

        /// <summary>
        /// 获取当前可用的连招列表,基础连招 + 解锁的强化连招
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private List<PlayerAttackData> GetAvailableCombo()
        {
            List<PlayerAttackData> combo = new List<PlayerAttackData>(movementData.BaseCombo);
            combo.AddRange(movementData.EnhancedCombo);
            return combo;
        }
        #endregion
        #region Input Methods 输入方法
        /// <summary>
        /// 让子状态被覆盖，避免自己进入自己重新动画,并且在这里输入缓存
        /// </summary>
        /// <param name="context"></param>
        protected override void OnAttackStarted(InputAction.CallbackContext context)
        {
            hasBufferedInput = true;
        }

        protected override void OnSprintPerformed(InputAction.CallbackContext context)
        {
            
        }
        protected override void OnSprintCanceled(InputAction.CallbackContext context)
        {
            isSprintButtonPressed = false;
            stateMachine.ReusableData.ShouldSprint = false;

            float elapsedTime = Time.time - currentAttackTime;
            List<PlayerAttackData> combo = GetAvailableCombo();
            PlayerAttackData currentAttack = combo[currentComboIndex - 1];

            if (elapsedTime >= currentAttack.ComboWindowStart)
            {
                hasBufferedInput = false;
                TryDash();
            }
        }
        #endregion
    }
}
