using UnityEngine;
using UnityEngine.Tilemaps;

namespace DrillFragn.World
{
    public class MapManager : MonoBehaviour
    {
        [Header("References")]
        public Tilemap mainTilemap;
        public Tilemap backgroundTilemap;
        public TileBase solidTile;
        public TileBase oreTile;
        public TileBase emptyTile;

        private int width;
        private int height;
        private TileData[] grid;

        public void Initialize(int w, int h)
        {
            width = w;
            height = h;
            grid = new TileData[width * height];

            GenerateWorld();
            UpdateVisuals();
        }

        private void GenerateWorld()
        {
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    int index = y * width + x;
                    TileType type = TileType.Empty;

                    // Simple Terrain Generation
                    float noise = Mathf.PerlinNoise(x * 0.1f, y * 0.1f);
                    if (y < height * 0.8f) // Underground
                    {
                        if (noise > 0.4f) type = TileType.Solid;
                        if (noise > 0.7f) type = TileType.Ore;
                    }

                    grid[index] = new TileData(type);
                }
            }
        }

        private void UpdateVisuals()
        {
            if (mainTilemap == null) return;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    int index = y * width + x;
                    TileType type = grid[index].type;

                    Vector3Int pos = new Vector3Int(x, y, 0);
                    TileBase setupTile = null;

                    switch (type)
                    {
                        case TileType.Solid: setupTile = solidTile; break;
                        case TileType.Ore: setupTile = oreTile; break;
                        default: setupTile = null; break;
                    }

                    mainTilemap.SetTile(pos, setupTile);
                }
            }
        }

        public void OnTick()
        {
            // Handle Gas Diffusion, Physics, etc.
        }

        public TileData GetTile(int x, int y)
        {
            if (x < 0 || y < 0 || x >= width || y >= height) return new TileData(TileType.Solid);
            return grid[y * width + x];
        }

        public void SetTile(int x, int y, TileType type)
        {
            if (x < 0 || y < 0 || x >= width || y >= height) return;
            
            int index = y * width + x;
            grid[index].type = type;
            
            // Trigger Visual Update for this tile
            // Optimized: SetTile call
            // mainTilemap.SetTile(new Vector3Int(x, y, 0), GetTileBase(type)); 
        }
    }
}
