using UnityEngine;

namespace Garden.Core
{
    /// <summary>Turns keyboard input into a walking direction on the ground.</summary>
    public static class MovementMath
    {
        /// <summary>
        /// "Up" on the keyboard walks away from the camera. <paramref name="cameraYawDegrees"/> is the
        /// camera heading (0 = looking along +Z). The result has length 0..1, never more, so walking
        /// diagonally is not faster.
        /// </summary>
        public static Vector3 CameraRelative(Vector2 input, float cameraYawDegrees)
        {
            Vector2 clamped = Vector2.ClampMagnitude(input, 1f);
            return Quaternion.Euler(0f, cameraYawDegrees, 0f) * new Vector3(clamped.x, 0f, clamped.y);
        }
    }
}
