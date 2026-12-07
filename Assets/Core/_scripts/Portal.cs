using UnityEngine;

namespace Core._scripts
{
    public class Portal : MonoBehaviour
    {
        [SerializeField] private Portal targetPortal;
        [SerializeField] private int maximumPortalHops;
        
        private int remainingPortalHops;

        private void Start()
        {
            this.remainingPortalHops = this.maximumPortalHops;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponentInParent<Player>();
            if (player == null || this.targetPortal == null || this.remainingPortalHops <= 0) return;

            --this.remainingPortalHops;
            player.transform.position = this.targetPortal.transform.position;
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            this.remainingPortalHops = this.maximumPortalHops;
        }
    }
}