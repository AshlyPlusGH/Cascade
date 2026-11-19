using NaughtyAttributes;
using UnityEngine;

namespace Shadowhulk
{
    public class SHIP_Thruster : MonoBehaviour
    {
        [SerializeField] private bool debug;
            private void Log(string contents){ if (debug){ Debug.Log(contents + " at: " + name); }}

        [Space(10)]

        //Data Vars
        [SerializeField] private float power; //Speed added from this thruster at max warmth
        [SerializeField, ReadOnly] private float warmth; //Percentage of Thruster Power at command
        [SerializeField] private float heatingRate; //Warmth lost per Second
        [SerializeField] private float coolingRate; //Warmth lost per Second
        // [SerializeField] private float trailGenerationRate; //Seconds per Trail
        // [SerializeField] private float trailDecayRate; //Trail Lifetime

        //Working Vars
        // private float generationTimer = 0;
        
        // private List<GameObject> generatedTrail = new();

        void Awake(){ Setup(); }
        public void Setup(){  }

        // public void Update()
        // {
        //     TryGenerateTrail();
        // }

        public void LateUpdate()
        {
            warmth = Mathf.Clamp01(warmth -= coolingRate*Time.deltaTime);
        }

        // [Button]
        // void TryGenerateTrail()
        // {
        //     generationTimer += Time.deltaTime;

        //         if (generationTimer > trailGenerationRate) return;
        //     //Generate Trail
        //     //Add to List

        //     generationTimer = 0;
        // }

        public float GetPower()
        {
            warmth = Mathf.Clamp01(warmth += heatingRate*Time.deltaTime);
            return power*warmth;
        }

        public static float GetPowerFromAll(SHIP_Thruster[] thrusters)
        {
                if (thrusters == null) return 0;
            float toReturn = 0;

            foreach(var thruster in thrusters){ toReturn += thruster.GetPower(); }

            return toReturn;
        }
    }
}