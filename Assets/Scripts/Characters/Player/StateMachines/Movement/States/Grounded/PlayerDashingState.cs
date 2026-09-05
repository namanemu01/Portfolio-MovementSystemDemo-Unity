using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MovementStstem
{
    //15.1 创建冲刺状态 并加入到运动状态状态机中储存
    public class PlayerDashingState : PlayerGroundedState
    {
        private PlayerDashData dashData;

        //15.6 限制冲刺问题
        private float startTime;
        private int continuousDashesUsed;

        private bool shouldKeepRotating;
        //15.2两种情况：
        //移动时冲刺 朝向移动方向冲刺 速度调节器提高即可 （添加修改值 于是需要写一个冲刺数据脚本
        //静止时冲刺 朝向朝向方向冲刺 添加一个力 （因为没有移动输入 所以速度调节器无效
        public PlayerDashingState(PlayerMovementStateMachine playerMovementStateMachine) : base(playerMovementStateMachine)
        {
            dashData = movementData.DashData;
        }
        #region IState Methods
        public override void Enter()
        {            
            //15.4进入的时候 如果是移动状态 将速度修改为 经过速度调节器修改的 通过总类运动状态链接地面数据脚本
            stateMachine.ReusableData.MovementSpeedModifier = dashData.SpeedModifier;

            base.Enter();
            StartAnimation(stateMachine.Player.AnimationData.DashParemeterHash);

            stateMachine.ReusableData.CurrentJumpForce = airborneData.JumpData.StrongForce;

            stateMachine.ReusableData.RotationData = dashData.RotationData;

            //Day 2: 闪避期间不恢复体力
            stateMachine.Player.Stamina?.SetCanRegen(false);

           // Dash();

            shouldKeepRotating = stateMachine.ReusableData.MovementInput != Vector2.zero;
            //15.5 待机状态的话
            Dash();

            //15.6
            UpdateConsecutiveDashes();

            //15.6记录开始时间
            startTime = Time.time;
        }
        public override void Update()
        {
            base.Update();

            // 保险：如果动画事件没有触发，0.8 秒后强制退出冲刺
            if (Time.time > startTime + 0.8f)
            {
                if (stateMachine.ReusableData.MovementInput == Vector2.zero)
                {
                    stateMachine.ChangeState(stateMachine.HardStoppingState);
                }
                else
                {
                    stateMachine.ChangeState(stateMachine.SprintingState);
                }
            }
        }
        public override void Exit()
        {
            base.Exit();
            StopAnimation(stateMachine.Player.AnimationData.DashParemeterHash);

            SetBaseRotationData();

            //Day 2: 闪避结束恢复体力恢复
            stateMachine.Player.Stamina?.SetCanRegen(true);
        }

        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();
            if (shouldKeepRotating)
            {
                RotateTowardsTargetRotation();
            }
        }
        /// <summary>
        /// 15.8复用基类的动画过渡事件方法 也就是现在先写方法 做动画机的时候里再添加事件
        /// </summary>
        public override void OnAnimationTransitionEvent()
        {
            if(stateMachine.ReusableData.MovementInput==Vector2.zero)
            {
                //如果是静止状态 进入硬停止状态（因为没有写硬停止状态 所以先进入待机状态
                stateMachine.ChangeState(stateMachine.HardStoppingState);
                return;
            }
 
             //否则进入疾跑状态
             stateMachine.ChangeState(stateMachine.SprintingState);
            
        }

        #endregion

        #region Main Methods
        private void Dash()
        {

            //玩家面朝向 只需要水平方向
            Vector3 dashDirection = stateMachine.Player.transform.forward;
            dashDirection.y = 0f;

            UpdateTargetRotation(dashDirection, false);

            //区分移动还是静止状态 可以通过判断输入
            if (stateMachine.ReusableData.MovementInput!=Vector2.zero)
            {
                UpdateTargetRotation(GetMovementInputDirection());
                //提供输入相对于相机的方向
                dashDirection = GetTargetRotationDirection(stateMachine.ReusableData.CurrentTargetRotation.y);
            }

            stateMachine.Player.Rigidbody.velocity = dashDirection * GetMovementSpeed(false);
        }

        /// <summary>
        /// 15.6 更新连续冲刺方法
        /// </summary>
        private void UpdateConsecutiveDashes()
        {
            //15.7检查是否是连续冲刺 （次数没达到 不需要等待时间/时间达到了 次数归零

            //if里面依旧是true才进入 所以需要里面的方法返回false 表示不是连续按冲刺
            if (!IsConsecutive())
            {
                //如果已经过了限制时间 重置可以连续冲刺的次数
                continuousDashesUsed = 0;
            }
            //如果返回true 可以冲刺 增加一次计数
            ++continuousDashesUsed;

            //检查已使用的冲刺计数是否等于冲刺限制数
            if(continuousDashesUsed== dashData.ConsecutiveDashesLimitAmount)
            {
                continuousDashesUsed = 0;
                //并且禁用输入几秒钟 于是单独写脚本
                stateMachine.Player.Input.DisableActionFor(stateMachine.Player.Input.PlayerActions.Dash,dashData.DashLimitReachedCooldown);
            }
        }

        private bool IsConsecutive()
        {
            //当前游戏时间 小于输入的上一个冲刺时间 加上 被认为是连续冲刺的时间
            //此处如果是true 说明当前时间设定小于连续时间 也就是不能再冲刺
            return Time.time < startTime + dashData.TimeToBeConsideredConsecutive;
        }
        #endregion

        #region Reusable Methods
        protected override void AddInputActionsCallBacks()
        {
            base.AddInputActionsCallBacks();
            stateMachine.Player.Input.PlayerActions.Movement.performed += OnMovementPerformed;
        }

        protected override void RemoveInputActionsCallBacks()
        {
            base.RemoveInputActionsCallBacks();
            stateMachine.Player.Input.PlayerActions.Movement.performed -= OnMovementPerformed;
        }
        #endregion

        #region Input Methods 输入回调
        //15.8 重写移动取消回调
   
        /// <summary>
        /// 会在started和每次按下新键之后使用
        /// </summary>
        /// <param name="context"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void OnMovementPerformed(InputAction.CallbackContext context)
        {
            shouldKeepRotating = true;
        }

        //Day 2: Dash 已合并到 Sprint，冲刺状态中不响应短按闪避
        protected override void OnSprintCanceled(InputAction.CallbackContext context)
        {
            stateMachine.ReusableData.ShouldSprint = false;
            isSprintButtonPressed = false;
        }

        //day4:闪避不能攻击
        protected override void OnAttackStarted(InputAction.CallbackContext context)
        {
            
        }
        #endregion

        //目前冲刺状态就这些功能 之后需要动画机和动画来配合完成剩下的功能
    }
}
