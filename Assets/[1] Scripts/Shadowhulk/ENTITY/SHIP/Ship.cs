using NaughtyAttributes;
using PurrNet;
using UnityEngine;

namespace Shadowhulk
{
    public class Ship : Entity
    {
        [SerializeField,ReadOnly] private float DEBUG_speed;

        [SerializeField] private SHIP_Thruster[] thrusters;
        public SHIP_Thruster[] STAT_thrusters => thrusters;

        private static GenericDictionary<ENUM_ShipClass, string> classPrefabLocations = new GenericDictionary<ENUM_ShipClass, string>()
        {
            {ENUM_ShipClass.Default, "Default"},
        };
        public enum ENUM_ShipClass
        {
            None,
            Default,
        }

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

            public static void SpawnShip(
                PlayerID? newOwner = null,
                ENUM_ShipClass shipClass = ENUM_ShipClass.Default,
                Vector2? position = null,
                Quaternion? rotation = null
            )
            {
                    position ??= Vector2.zero;
                    rotation ??= Quaternion.identity;
                GameObject newShip = Instantiate(GetClassObject(shipClass), position.Value, rotation.Value);
                newShip.GetComponent<PURRNET_NetworkObject>().SetPlayerID(newOwner);
            }
                public static void SpawnShip(PlayerID? newOwner = null, Vector2? position = null){ SpawnShip(newOwner,ENUM_ShipClass.Default,position); }

        #endregion

        #region Getters and Setters

            public float GetSpeed()
            {
                float toReturn = SHIP_Thruster.GetPowerFromAll(thrusters);

                DEBUG_speed = toReturn;

                return toReturn;
            }

            public static GameObject GetClassObject(ENUM_ShipClass shipClass)
            {
                return Resources.Load<GameObject>($"Shadowhulk/Ships/{classPrefabLocations[shipClass]}");
            }

            #endregion

        #region Queries

            protected override bool QueryHasReachedTargetPosition(){ if (Mathf.Approximately(Vector2.Distance(transform.position,targetPosition),0)){ return true; } return false; }

        #endregion
    }
}