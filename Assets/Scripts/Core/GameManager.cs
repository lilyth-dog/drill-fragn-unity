using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace DrillFragn.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Settings")]
        public int mapWidth = 64;
        public int mapHeight = 64;
        public float tickRate = 0.1f; // 100ms per tick

        public MapManager mapManager;
        public ResourceManager resourceManager;

        private float timer;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);

            if (mapManager == null) mapManager = GetComponent<MapManager>();
        }

        private void Start()
        {
            if (mapManager != null)
            {
                mapManager.Initialize(mapWidth, mapHeight);
            }
        }

        private void Update()
        {
            timer += Time.deltaTime;
            if (timer >= tickRate)
            {
                Tick();
                timer -= tickRate;
            }
        }

        private void Tick()
        {
            // Update Systems
            if (mapManager != null) mapManager.OnTick();
        }
    }
}
