using System;
using UnityEngine;

namespace Garden.Runtime
{
    /// <summary>The flower bed at the end of the path. Announces once when the player steps into it.</summary>
    public class GoalBed : MonoBehaviour
    {
        [Tooltip("Meters from the middle of the bed at which the player has arrived.")]
        [SerializeField, Min(0.5f)] private float arriveRadius = 4f;

        private Transform player;

        public bool HasArrived { get; private set; }

        /// <summary>Raised once per garden, when the player reaches the bed.</summary>
        public event Action Reached;

        /// <summary>Starts watching a player again, for example after a new garden is generated.</summary>
        public void Watch(Transform playerTransform)
        {
            player = playerTransform;
            HasArrived = false;
        }

        private void Update()
        {
            if (HasArrived || player == null)
                return;
            Vector3 offset = player.position - transform.position;
            if (new Vector2(offset.x, offset.z).magnitude > arriveRadius)
                return;
            HasArrived = true;
            Reached?.Invoke();
        }
    }
}
