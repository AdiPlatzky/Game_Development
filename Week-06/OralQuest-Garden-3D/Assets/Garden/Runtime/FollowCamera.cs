using UnityEngine;

namespace Garden.Runtime
{
    /// <summary>
    /// Third-person camera that stays behind the gardener. Q and E turn it around the player.
    /// It never goes below the ground, so a hill cannot hide the view.
    /// </summary>
    public class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Min(1f)] private float distance = 9f;
        [SerializeField, Min(0f)] private float height = 4.5f;
        [Tooltip("How far above the feet the camera looks.")]
        [SerializeField, Min(0f)] private float lookHeight = 1.5f;
        [SerializeField, Min(1f)] private float rotateSpeed = 90f;
        [Tooltip("Higher = the camera catches up with the player faster.")]
        [SerializeField, Min(0.1f)] private float followSharpness = 8f;
        [SerializeField, Min(0f)] private float minHeightAboveGround = 1.2f;
        [SerializeField] private KeyCode rotateLeftKey = KeyCode.Q;
        [SerializeField] private KeyCode rotateRightKey = KeyCode.E;

        /// <summary>Compass heading of the camera in degrees (0 = looking along +Z).</summary>
        public float Yaw { get; private set; }

        public void SetTarget(Transform newTarget) => target = newTarget;

        /// <summary>Points the camera along <paramref name="yawDegrees"/> and snaps it into place.</summary>
        public void Snap(float yawDegrees)
        {
            Yaw = yawDegrees;
            if (target != null)
                Place(1f);
        }

        private void LateUpdate()
        {
            if (target == null)
                return;
            float turn = (Input.GetKey(rotateRightKey) ? 1f : 0f) - (Input.GetKey(rotateLeftKey) ? 1f : 0f);
            Yaw += turn * rotateSpeed * Time.deltaTime;
            Place(1f - Mathf.Exp(-followSharpness * Time.deltaTime));
        }

        private void Place(float blend)
        {
            Vector3 wanted = target.position + Quaternion.Euler(0f, Yaw, 0f) * new Vector3(0f, height, -distance);
            Terrain terrain = Terrain.activeTerrain;
            if (terrain != null)
            {
                float floor = TerrainSpace.GroundY(terrain, wanted.x, wanted.z) + minHeightAboveGround;
                wanted.y = Mathf.Max(wanted.y, floor);
            }
            transform.position = Vector3.Lerp(transform.position, wanted, blend);
            transform.rotation = Quaternion.LookRotation(target.position + Vector3.up * lookHeight - transform.position);
        }
    }
}
