using UnityEngine;

namespace DrillFragn.Agents
{
    public class Human : Agent
    {
        [Header("Needs")]
        public float hp = 100;
        public float oxygen = 100;
        public float hunger = 100;
        public float stress = 0;
        public float faith = 50;

        protected override void Update()
        {
            base.Update();
            
            // Decrease Needs
            hunger -= Time.deltaTime * 0.5f;
            oxygen -= Time.deltaTime * 0.1f;

            if (hunger < 0) hp -= Time.deltaTime;
            
            CheckState();
        }

        private void CheckState()
        {
            if (state == AgentState.Idle)
            {
                if (hunger < 20)
                {
                    // Find Food (Stub)
                    Debug.Log("Human is hungry!");
                }
                else
                {
                    // Wander?
                }
            }
        }
    }
}
