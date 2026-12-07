using System;
using System.Collections.Generic;
using UnityEditor;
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
        
        # if UNITY_EDITOR

        private void OnDrawGizmos()
        {
            if (this.targetPortal == null) return;
            var selectedColor = Color.yellow;
            Gizmos.color = this.transform.parent.parent.gameObject == Selection.activeGameObject ? selectedColor : Color.gray;
            
            Gizmos.DrawLine(this.transform.position, this.targetPortal.transform.position);
        }
#endif
    }
}