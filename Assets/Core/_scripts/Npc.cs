using UnityEngine;

namespace Core._scripts
{
    public class Npc : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D physics2D;
        [SerializeField] private float speedDelta;
        [SerializeField] private Transform rightDetector;
        [SerializeField] private Transform LeftDetector;
        [SerializeField] private LayerMask detectionLayers;
        

        private float movementDirection = 1;

        private void FixedUpdate()
        {
            if (Physics2D.Raycast(this.movementDirection > 0 ? this.rightDetector.position : this.LeftDetector.position, Vector2.down, .5f, this.detectionLayers).collider == null)
                this.movementDirection *= -1;
            
            this.physics2D.linearVelocityX = this.speedDelta * this.movementDirection;
        }
    }
}
