using System;
using UnityEngine;

namespace Shadowhulk{
    public class Equipment //Manager
    {
        public static GameObject GetEquipmentPrefab(ENUM_EquipmentType type)
        {
            GameObject toReturn = null;

            toReturn = Resources.Load($"Shadowhulk/Equipment/{type}") as GameObject;

            return toReturn;
        }
    }
    [Serializable]
    public enum ENUM_EquipmentType
    {
        None,
        SensorBouy,
        SensorLink,
        SensorLighthouse,
        SensorTracker,
        Torpedo,
        EMPBomb,
        Turret,
        Minefield
    }
}