using UnityEngine;
using UnityEngine.UI;
using DrillFragn.Core;
using DrillFragn.World;

namespace DrillFragn.UI
{
    public class GameHUD : MonoBehaviour
    {
        [Header("References")]
        public InputManager inputManager;
        public Text oreText;
        public Text crystalText;

        // Stub data source
        private int ore = 0;
        private int crystal = 0;

        private void Update()
        {
            // In real app, listen to Inventory change events
            UpdateResourceUI();
        }

        private void UpdateResourceUI()
        {
            if (oreText) oreText.text = $"ORE: {ore}";
            if (crystalText) crystalText.text = $"CRYSTAL: {crystal}";
        }

        // Called by UI Buttons
        public void SetBuildMode(string mode)
        {
            Debug.Log($"Build Mode Set: {mode}");
            // Pass to InputManager
            // inputManager.SetBuildMode(mode);
        }

        public void AddResourceDebug()
        {
            ore += 100;
            crystal += 50;
        }
    }
}
