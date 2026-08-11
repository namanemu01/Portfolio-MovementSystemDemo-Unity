using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MovementStstem
{
    public class EnemyAnimationData 
    {
        [Header("State Group Parameter Name")]
        [SerializeField] private string groundedParameterName = "Grounded";
        [SerializeField] private string attackingParameterName = "Attacking";

        [Header("Ground Parameter Name")]
        [SerializeField] private string idlleParameterName = "isIdling";
        [SerializeField] private string deadParameterName = "IsDeading";
        [SerializeField] private string hitedParameterName = "Hited";

        public int GroundedParemeterHash { get; private set; }
        public int AttackingParameterName { get; private set; }

        public int IdlleParameterName { get; private set; }
        public int DeadParameterName { get; private set; }
        public int HitedParameterName { get; private set; }

        public void Initialize()
        {
            GroundedParemeterHash = Animator.StringToHash(groundedParameterName);
            AttackingParameterName = Animator.StringToHash(attackingParameterName);
            IdlleParameterName = Animator.StringToHash(idlleParameterName);
            DeadParameterName = Animator.StringToHash(deadParameterName);
            HitedParameterName = Animator.StringToHash(hitedParameterName);
        }
    }
}
