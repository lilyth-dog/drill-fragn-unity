using UnityEngine;

namespace DrillFragn.Agents
{
    public enum DroneType
    {
        Worker,
        Excavator,
        Hauler
    }

    public class Drone : Agent
    {
        public DroneType droneType;
        public float battery = 100f;

        protected override void Update()
        {
            base.Update();
            
            battery -= Time.deltaTime * 0.2f;
            if (battery <= 0)
            {
                // Disable or Emergency State
                state = AgentState.Idle;
            }
        }
    }
}
