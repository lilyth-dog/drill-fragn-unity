using UnityEngine;
using DrillFragn.World;

namespace DrillFragn.Systems
{
    public class FluidManager : MonoBehaviour
    {
        public MapManager map;
        public float updateInterval = 0.5f;
        private float timer;

        private void Update()
        {
            timer += Time.deltaTime;
            if (timer > updateInterval)
            {
                SimulateFluids();
                timer = 0;
            }
        }

        private void SimulateFluids()
        {
            // Very simple Cellular Automata for Gas
            // Iterate bottom-up for rising gas
            // Iterate top-down for falling liquids (not implemented yet)

            // 64x64 is small enough for brute force
            for (int x = 0; x < 64; x++)
            {
                for (int y = 62; y >= 0; y--) // Bottom to top
                {
                    TileData tile = map.GetTile(x, y);
                    if (tile.gasType != GasType.None && tile.gasAmount > 0)
                    {
                        // Try move up
                        TileData above = map.GetTile(x, y + 1);
                        if (above.type == TileType.Empty && above.gasType == GasType.None)
                        {
                            // Move Gas Up
                            above.gasType = tile.gasType;
                            above.gasAmount = tile.gasAmount;
                            tile.gasType = GasType.None;
                            tile.gasAmount = 0;

                            // Commit changes
                            // map.SetTileData(x, y, tile);
                            // map.SetTileData(x, y+1, above);
                        }
                    }
                }
            }
        }
    }
}
