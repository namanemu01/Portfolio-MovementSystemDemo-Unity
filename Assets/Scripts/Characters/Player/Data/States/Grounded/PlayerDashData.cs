using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MovementStstem
{
    [Serializable]
    public class PlayerDashData 
    {
        //15.3�����ٶ��޸��� ���������ݱ������Ӧ�� ����״̬���ݱ���
        [field: SerializeField][field:Range(1f,3f)]public float SpeedModifier { get; private set; } = 2f;

        //Day 2: 闪避消耗体力
        [field: SerializeField][field: Range(0f, 100f)] public float DashStaminaCost { get; private set; } = 25f;

        [field:SerializeField]public PlayerRotationData RotationData { get; private set; }

        //����Ϊ������ʱ��
        [field: SerializeField][field: Range(0f, 2f)] public float TimeToBeConsideredConsecutive { get; private set; } = 1f;
        //���������������
        [field: SerializeField][field: Range(1,10)] public int ConsecutiveDashesLimitAmount { get; private set; } = 2;
        //������Ƶ������ȴʱ��
        [field: SerializeField][field: Range(0f, 5f)] public float DashLimitReachedCooldown { get; private set; } = 1.75f;
    }
}
