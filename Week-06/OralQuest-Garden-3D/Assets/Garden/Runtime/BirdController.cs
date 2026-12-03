using Garden.Core;
using UnityEngine;

namespace Garden.Runtime
{
    /// <summary>
    /// Moves and animates the bird (Tzofit). The decisions come from <see cref="BirdStateMachine"/>;
    /// this class only turns the current state into movement.
    /// </summary>
    public class BirdController : MonoBehaviour
    {
        [SerializeField] private BirdSettings settings = new BirdSettings();
        [Tooltip("The two wing pivots; they flap around their local Z axis.")]
        [SerializeField] private Transform leftWing;
        [SerializeField] private Transform rightWing;
        [SerializeField, Min(0.1f)] private float cruiseSpeed = 5f;
        [SerializeField, Min(0.1f)] private float followSpeed = 8f;
        [Tooltip("Meters above the ground while flying.")]
        [SerializeField, Min(0f)] private float flyHeight = 2.2f;
        [Tooltip("Meters above the ground while sitting or sleeping.")]
        [SerializeField, Min(0f)] private float perchHeight = 0.3f;
        [SerializeField, Min(0.1f)] private float wanderRadius = 14f;
        [Tooltip("How far behind and beside the player the bird flies while following.")]
        [SerializeField, Min(0f)] private float followBehind = 2.5f;
        [SerializeField] private float followSide = 1.4f;
        [SerializeField, Min(0.1f)] private float turnSharpness = 6f;
        [SerializeField, Min(0.1f)] private float heightSharpness = 4f;
        [SerializeField, Min(0f)] private float flapSpeed = 18f;
        [SerializeField, Range(0f, 90f)] private float flapAngle = 35f;
        [SerializeField, Min(0.1f)] private float arriveDistance = 1f;
        [Header("Reaction to a completed repetition")]
        [Tooltip("Seconds the bird flies to the gardener and hops happily.")]
        [SerializeField, Min(0f)] private float reactSeconds = 2.5f;
        [SerializeField, Min(0f)] private float reactBobHeight = 0.7f;
        [SerializeField, Min(0f)] private float reactBobSpeed = 9f;
        [SerializeField, Min(1f)] private float reactSpeedFactor = 1.5f;

        private BirdStateMachine brain;
        private Transform player;
        private Terrain terrain;
        private Vector3 home;
        private Vector3 wanderTarget;
        private float halfWidth;
        private float halfDepth;
        private float reactTimer;

        public BirdState State => brain != null ? brain.State : BirdState.Idle;

        /// <summary>Puts the bird at <paramref name="position"/> and starts a fresh brain.</summary>
        public void Setup(Terrain gardenTerrain, Transform playerTransform, Vector3 position)
        {
            terrain = gardenTerrain;
            player = playerTransform;
            home = position;
            transform.position = TerrainSpace.OnGround(terrain, position, perchHeight);
            wanderTarget = transform.position;
            Vector3 size = terrain.terrainData.size;
            halfWidth = size.x / 2f;
            halfDepth = size.z / 2f;

            if (brain != null)
                brain.StateChanged -= OnStateChanged;
            brain = new BirdStateMachine(settings);
            brain.StateChanged += OnStateChanged;
        }

        /// <summary>Called when the player completes a repetition: the bird flies over and bobs happily.</summary>
        public void React() => reactTimer = reactSeconds;

        private void OnDisable()
        {
            if (brain != null)
                brain.StateChanged -= OnStateChanged;
        }

        private void Update()
        {
            if (brain == null || player == null || terrain == null)
                return;
            brain.Tick(Time.deltaTime, FlatDistance(transform.position, player.position));

            Vector3 goal = transform.position;
            float speed = cruiseSpeed;
            bool flying = false;
            switch (brain.State)
            {
                case BirdState.Wander:
                    goal = wanderTarget;
                    flying = true;
                    break;
                case BirdState.FollowPlayer:
                    goal = player.position - player.forward * followBehind + player.right * followSide;
                    speed = followSpeed;
                    flying = true;
                    break;
            }
            float bob = 0f;
            if (reactTimer > 0f)
            {
                reactTimer -= Time.deltaTime;
                goal = player.position - player.forward * followBehind + player.right * followSide;
                speed = followSpeed * reactSpeedFactor;
                flying = true;
                bob = Mathf.Abs(Mathf.Sin(Time.time * reactBobSpeed)) * reactBobHeight;
            }
            Move(goal, speed, flying, bob);
            Flap(flying);
        }

        private void Move(Vector3 goal, float speed, bool flying, float bob)
        {
            Vector3 position = transform.position;
            Vector3 toGoal = new Vector3(goal.x - position.x, 0f, goal.z - position.z);
            if (toGoal.magnitude > arriveDistance)
            {
                Vector3 step = toGoal.normalized * speed * Time.deltaTime;
                position += step;
                Quaternion look = Quaternion.LookRotation(toGoal.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, 1f - Mathf.Exp(-turnSharpness * Time.deltaTime));
            }
            float targetY = TerrainSpace.GroundY(terrain, position.x, position.z) + (flying ? flyHeight : perchHeight) + bob;
            position.y = Mathf.Lerp(position.y, targetY, 1f - Mathf.Exp(-heightSharpness * Time.deltaTime));
            transform.position = position;
        }

        private void Flap(bool flying)
        {
            float angle = flying ? Mathf.Sin(Time.time * flapSpeed) * flapAngle : 0f;
            if (leftWing != null) leftWing.localRotation = Quaternion.Euler(0f, 0f, angle);
            if (rightWing != null) rightWing.localRotation = Quaternion.Euler(0f, 0f, -angle);
        }

        private void OnStateChanged(BirdState from, BirdState to)
        {
            if (to != BirdState.Wander)
                return;
            // A new short trip around the place where the bird lives, kept inside the garden.
            Vector2 offset = Random.insideUnitCircle * wanderRadius;
            wanderTarget = new Vector3(
                Mathf.Clamp(home.x + offset.x, -halfWidth, halfWidth),
                home.y,
                Mathf.Clamp(home.z + offset.y, -halfDepth, halfDepth));
        }

        private static float FlatDistance(Vector3 a, Vector3 b)
        {
            return new Vector2(a.x - b.x, a.z - b.z).magnitude;
        }
    }
}
