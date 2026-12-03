using System;
using System.Collections.Generic;
using UnityEngine;

namespace Garden.Core
{
    /// <summary>
    /// The carved path as a line on the ground (x/z), measured in meters. The gardener is placed
    /// by "distance walked along the route", which is one number, so it can be moved smoothly and
    /// tested without any physics. The route is also cut into equal parts, one per exercise repetition.
    /// </summary>
    public sealed class RoutePath
    {
        private readonly List<Vector2> points;
        private readonly float[] distanceAtPoint;

        public float TotalLength { get; }

        public RoutePath(IReadOnlyList<Vector2> routePoints)
        {
            if (routePoints == null || routePoints.Count < 2)
                throw new ArgumentException("A route needs at least two points.", nameof(routePoints));
            points = new List<Vector2>(routePoints);
            distanceAtPoint = new float[points.Count];
            for (int i = 1; i < points.Count; i++)
                distanceAtPoint[i] = distanceAtPoint[i - 1] + Vector2.Distance(points[i - 1], points[i]);
            TotalLength = distanceAtPoint[points.Count - 1];
        }

        /// <summary>Position and walking direction after <paramref name="distance"/> meters (clamped to the route).</summary>
        public void Evaluate(float distance, out Vector2 position, out Vector2 direction)
        {
            distance = Mathf.Clamp(distance, 0f, TotalLength);
            int segment = FindSegment(distance);
            Vector2 start = points[segment];
            Vector2 end = points[segment + 1];
            float length = distanceAtPoint[segment + 1] - distanceAtPoint[segment];
            float t = length > 0f ? (distance - distanceAtPoint[segment]) / length : 0f;
            position = Vector2.Lerp(start, end, t);
            Vector2 along = end - start;
            direction = along.sqrMagnitude > 0f ? along.normalized : Vector2.up;
        }

        /// <summary>
        /// Distance (in meters) of the waypoint after repetition <paramref name="index"/> of
        /// <paramref name="count"/>. Repetition 0 is the start offset; repetition <paramref name="count"/> is the end.
        /// </summary>
        public float WaypointDistance(int index, int count, float startOffset)
        {
            if (count < 1)
                throw new ArgumentOutOfRangeException(nameof(count));
            float start = Mathf.Clamp(startOffset, 0f, TotalLength);
            float fraction = Mathf.Clamp01(index / (float)count);
            return Mathf.Lerp(start, TotalLength, fraction);
        }

        /// <summary>Binary search for the segment that contains the distance.</summary>
        private int FindSegment(float distance)
        {
            int low = 0;
            int high = points.Count - 2;
            while (low < high)
            {
                int mid = (low + high + 1) / 2;
                if (distanceAtPoint[mid] <= distance)
                    low = mid;
                else
                    high = mid - 1;
            }
            return low;
        }
    }
}
