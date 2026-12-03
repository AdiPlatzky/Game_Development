using Garden.Core;
using UnityEngine;

namespace Garden.Runtime
{
    /// <summary>
    /// Walks the gardener along the carved path. The gardener's place is one number, the distance
    /// walked along the route, and its height comes straight from the terrain height data.
    /// There is no physics: no CharacterController, no isGrounded and no gravity, so nothing can
    /// flicker or jitter. Each exercise repetition only moves the walking target forward.
    /// </summary>
    public class GardenerWalker : MonoBehaviour
    {
        [Tooltip("Top walking speed in meters per second.")]
        [SerializeField, Min(0.1f)] private float walkSpeed = 4f;
        [Tooltip("Higher = a slower, softer start and stop.")]
        [SerializeField, Min(0.01f)] private float smoothSeconds = 0.5f;
        [Tooltip("Degrees per second the gardener turns toward the walking direction.")]
        [SerializeField, Min(1f)] private float turnSpeed = 360f;
        [Tooltip("Meters walked from the gate before the first repetition.")]
        [SerializeField, Min(0f)] private float startOffsetMeters = 2f;
        [Tooltip("Speed (m/s) below which the gardener stops turning.")]
        [SerializeField, Min(0f)] private float movingThreshold = 0.05f;

        [Header("Debug only: free walking with WASD or the arrows")]
        [Tooltip("OFF by default: in the real game only exercise repetitions move the gardener.")]
        [SerializeField] private bool allowFreeWalking;
        [SerializeField, Min(0.1f)] private float freeWalkSpeed = 5f;
        [SerializeField] private FollowCamera followCamera;

        private RoutePath route;
        private Terrain terrain;
        private float distance;
        private float targetDistance;
        private float speed;

        public float StartOffsetMeters => startOffsetMeters;

        public bool IsWalking => Mathf.Abs(speed) > movingThreshold;

        public float DistanceWalked => distance;

        /// <summary>Puts the gardener at the start of a new route.</summary>
        public void Begin(RoutePath newRoute, Terrain gardenTerrain)
        {
            route = newRoute;
            terrain = gardenTerrain;
            distance = targetDistance = Mathf.Min(startOffsetMeters, route.TotalLength);
            speed = 0f;
            Apply(true);
        }

        /// <summary>The gardener will walk to this distance along the route.</summary>
        public void WalkTo(float newTargetDistance)
        {
            targetDistance = route != null ? Mathf.Clamp(newTargetDistance, 0f, route.TotalLength) : 0f;
        }

        private void Update()
        {
            if (route == null || terrain == null)
                return;
            if (allowFreeWalking && TryFreeWalk())
                return;
            distance = Mathf.SmoothDamp(distance, targetDistance, ref speed, smoothSeconds, walkSpeed, Time.deltaTime);
            Apply(false);
        }

        private void Apply(bool snapTurn)
        {
            route.Evaluate(distance, out Vector2 position, out Vector2 direction);
            transform.position = new Vector3(position.x, TerrainSpace.GroundY(terrain, position.x, position.y), position.y);
            if (snapTurn || IsWalking)
                TurnToward(new Vector3(direction.x, 0f, direction.y), snapTurn);
        }

        private bool TryFreeWalk()
        {
            Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (input.sqrMagnitude < 0.0001f)
                return false;
            float yaw = followCamera != null ? followCamera.Yaw : 0f;
            Vector3 move = MovementMath.CameraRelative(input, yaw) * (freeWalkSpeed * Time.deltaTime);
            Vector3 position = transform.position + move;
            position.y = TerrainSpace.GroundY(terrain, position.x, position.z);
            transform.position = position;
            TurnToward(move, false);
            return true;
        }

        private void TurnToward(Vector3 direction, bool instantly)
        {
            if (direction.sqrMagnitude < 0.0001f)
                return;
            Quaternion wanted = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = instantly
                ? wanted
                : Quaternion.RotateTowards(transform.rotation, wanted, turnSpeed * Time.deltaTime);
        }
    }
}
