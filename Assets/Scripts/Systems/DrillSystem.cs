using UnityEngine;
using DrillFragn.World;

namespace DrillFragn.Systems
{
    public class DrillSystem : MonoBehaviour
    {
        public MapManager map;
        public GameObject digParticlePrefab;

        public void Dig(int x, int y)
        {
            TileData tile = map.GetTile(x, y);
            if (tile.type == TileType.Solid || tile.type == TileType.Ore)
            {
                // Remove Tile
                map.SetTile(x, y, TileType.Empty);
                
                // Spawn Effect
                if (digParticlePrefab)
                {
                    Instantiate(digParticlePrefab, new Vector3(x, y, 0), Quaternion.identity);
                }

                // Add Resources (Stub)
                // ResourceManager.Instance.AddResource(type...);
                Debug.Log($"Dug tile at {x},{y}");
            }
        }
    }
}
