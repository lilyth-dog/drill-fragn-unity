using UnityEngine;
using System.Collections.Generic;
using DrillFragn.World;

namespace DrillFragn.Systems
{
    public class PowerManager : MonoBehaviour
    {
        private float totalPowerGenerated;
        private float totalPowerConsumed;
        
        // Simple list of consumers/producers for now.
        // In real impl, use a Graph Traversal (DFS/BFS) on wire tiles.
        private List<IPowerConsumer> consumers = new List<IPowerConsumer>();
        private List<IPowerProducer> producers = new List<IPowerProducer>();

        public void RegisterConsumer(IPowerConsumer c) => consumers.Add(c);
        public void RegisterProducer(IPowerProducer p) => producers.Add(p);

        private void Update()
        {
            // Calculate Totals
            totalPowerGenerated = 0;
            foreach (var p in producers) totalPowerGenerated += p.GeneratePower();

            totalPowerConsumed = 0;
            foreach (var c in consumers) totalPowerConsumed += c.GetPowerDemand();

            // Distribute
            float efficiency = 1f;
            if (totalPowerConsumed > totalPowerGenerated && totalPowerGenerated > 0)
            {
                efficiency = totalPowerGenerated / totalPowerConsumed;
            }
            else if (totalPowerGenerated <= 0)
            {
                efficiency = 0;
            }

            foreach (var c in consumers)
            {
                c.ReceivePower(c.GetPowerDemand() * efficiency);
            }
        }
    }

    public interface IPowerConsumer
    {
        float GetPowerDemand();
        void ReceivePower(float amount);
    }

    public interface IPowerProducer
    {
        float GeneratePower();
    }
}
