using NaughtyAttributes;
using UnityEngine;

namespace Shadowhulk
{
    public class Ship : Entity
    {
        [SerializeField,ReadOnly] private float DEBUG_speed;

        [SerializeField] private SHIP_Thruster[] thrusters;
            public SHIP_Thruster[] STAT_thrusters => thrusters;

        private float speed => GetSpeed();

        protected override void FindReferences()
        {
            base.FindReferences();

            if ((thrusters == null) || (thrusters.Length == 0)) thrusters = GetComponentsInChildren<SHIP_Thruster>();
        }

        #region Functions

            public override void Move()
            {
                transform.position = Vector3.MoveTowards(transform.position,targetPosition,Time.deltaTime*speed);
            }

        #endregion

        #region Getters and Setters

            public float GetSpeed()
            {
                float toReturn = SHIP_Thruster.GetPowerFromAll(thrusters);

                DEBUG_speed = toReturn;

                return toReturn;
            }

        #endregion

        #region Queries

            protected override bool QueryHasReachedTargetPosition(){ if (Mathf.Approximately(Vector2.Distance(transform.position,targetPosition),0)){ return true; } return false; }

        #endregion
    }
}