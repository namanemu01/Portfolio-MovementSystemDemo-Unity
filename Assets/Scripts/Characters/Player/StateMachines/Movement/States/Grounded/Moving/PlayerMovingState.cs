using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MovementStstem
{
    /// <summary>
    /// 12.5 ����ཫ������������Ч�������ҳ�Ϊ����״̬����һ�㣬����С״̬����һ��
    /// </summary>
    public class PlayerMovingState : PlayerGroundedState
    {
        public PlayerMovingState(PlayerMovementStateMachine playerMovementStateMachine) : base(playerMovementStateMachine)
        {
        }
        #region IState Methods
        public override void Enter()//36������
        {
            base.Enter();
            StartAnimation(stateMachine.Player.AnimationData.MovingParemeterHash);
        }
        public override void Exit()
        {
            base.Exit();
            StopAnimation(stateMachine.Player.AnimationData.MovingParemeterHash);
        }

        //Day 2: 移动中如果 ShouldSprint 被置为 true，立即切换到疾跑
        public override void Update()
        {
            base.Update();

            if (stateMachine.ReusableData.ShouldSprint && !(this is PlayerSprintingState))
            {
                Debug.Log($"[SprintInput] MovingState 检测到 ShouldSprint，从 {this.GetType().Name} 切换到 SprintingState");
                stateMachine.ChangeState(stateMachine.SprintingState);
            }
        }
        #endregion
    }
}
