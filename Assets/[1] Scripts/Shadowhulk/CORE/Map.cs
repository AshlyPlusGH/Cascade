using System;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

namespace Shadowhulk
{
    [ExecuteInEditMode]
    public class Map : MonoBehaviour
    {
        [SerializeField] private bool debug;
            private void Log(string contents){ if (debug){ Debug.Log(contents + " at: " + name); }}

        [Space(10)]

        [SerializeField] private Image nodeDisplay;
        [SerializeField] private soDATA_Map map;


        void Awake(){ Setup(); }
        [Button] public void Setup()
        {
            nodeDisplay.material.mainTexture = map.data.nodes[0].terrain;
            nodeDisplay.Invoke("Reset",0);
        }

        /*

        public MapData CreateRandomMap(int nodeQuantity = 1)
        {
            MapData toReturn = new MapData{};
            toReturn.nodes = new(){};
            
            for (int i = 0; i < nodeQuantity; i++) toReturn.nodes.Add(CreateMapNode(1000));


            return toReturn;
        }
        const float perlinNoiseScale = 0.00075f;
        const float biomePersistance = 0.25f;
        const int nodeUnitSize = 16;
        public MapNodeData CreateMapNode(int nodeSize) //Size is in 16x16 Units
        {
            int textureSize = nodeSize * nodeUnitSize;
            MapNodeData toReturn = new();
            toReturn.terrain = new(textureSize,textureSize);
            //For every coord on terrain
            for (int y = 0; y < toReturn.terrain.height; y++) for (int x = 0; x < toReturn.terrain.width; x++)
            {
                //For each Biome
                float weight = Mathf.PerlinNoise(x*perlinNoiseScale,y*perlinNoiseScale);
                //If surpasses Biome Spawn Threshold
                if (weight <= biomePersistance) toReturn.terrain.SetPixel(x,y,Color.red);
                else toReturn.terrain.SetPixel(x,y,ShadowhulkColorSet.invisible);
            }
            toReturn.terrain.filterMode = FilterMode.Point; //No Blur
            toReturn.terrain.Apply();

            return toReturn;
        }

        */
    }
    [Serializable]
    public struct MapData
    {
        public List<MapNodeData> nodes;
    }
    [Serializable]
    public struct MapNodeData
    {
        public Texture2D terrain;
    }
    public struct BiomeSettings
    {
        public Color color;
        public float spawnThreshold; //How Plentiful Biomes will be
        public Vector2 uniqueSeedOffset;
    }
}