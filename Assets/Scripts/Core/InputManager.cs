using UnityEngine;
using DrillFragn.World;

namespace DrillFragn.Core
{
    public class InputManager : MonoBehaviour
    {
        public Camera cam;
        public MapManager mapManager;

        private void Update()
        {
            if (Input.GetMouseButtonDown(0)) // Left Click
            {
                HandleClick();
            }
        }

        private void HandleClick()
        {
            if (cam == null || mapManager == null) return;

            Vector3 worldPos = cam.ScreenToWorldPoint(Input.mousePosition);
            int x = Mathf.FloorToInt(worldPos.x);
            int y = Mathf.FloorToInt(worldPos.y);

            Debug.Log($"Clicked Tile: {x}, {y}");

            // Example: Toggle Wall
            TileData tile = mapManager.GetTile(x, y);
            if (tile.type == TileType.Solid)
            {
                mapManager.SetTile(x, y, TileType.Empty);
            }
            else
            {
                mapManager.SetTile(x, y, TileType.Solid);
            }
        }
    }
}
