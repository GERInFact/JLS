using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Core._scripts
{
    public class Portal : MonoBehaviour
    {
        [SerializeField] private Portal targetPortal;
        [SerializeField] private UnityEvent onPortalEntered;
        
        private readonly HashSet<Player> players = new();

        public void Unlock()
        {
            this.players.Clear();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            this.onPortalEntered?.Invoke();
            var player = other.GetComponentInParent<Player>();
            if (player == null || this.targetPortal == null || this.players.Contains(player)) return;

            this.players.Add(player);
            player.transform.position = this.targetPortal.transform.position;
        }
    }
}