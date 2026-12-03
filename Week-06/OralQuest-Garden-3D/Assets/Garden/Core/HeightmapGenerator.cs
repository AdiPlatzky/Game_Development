using UnityEngine;

namespace Garden.Core
{
    /// <summary>
    /// Step 1 of the random garden: seeded Perlin-noise hills plus a ring of mountains
    /// around the edge, so the player stays inside the garden. Output values are 0..1.
    /// </summary>
    public static class HeightmapGenerator
    {
        public static float[,] Generate(HeightmapSettings settings)
        {
            int resolution = settings.resolution;
            var random = new System.Random(settings.seed);
            var octaveOffsets = new Vector2[settings.octaves];
            for (int i = 0; i < octaveOffsets.Length; i++)
                octaveOffsets[i] = RandomOffset(random, settings.noiseOffsetRange);
            Vector2 ringOffset = RandomOffset(random, settings.noiseOffsetRange);

            var heights = new float[resolution, resolution];
            float last = resolution - 1;
            for (int y = 0; y < resolution; y++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    float u = x / last;
                    float v = y / last;
                    float bumps = Fbm(u, v, settings, octaveOffsets);
                    float height = settings.baseHeight + bumps * settings.bumpAmplitude;
                    height += settings.ringHeight * MountainRing(u, v, settings, ringOffset);
                    heights[y, x] = Mathf.Clamp01(height);
                }
            }
            return heights;
        }

        /// <summary>Fractal Brownian motion: several noise layers, each finer and weaker. Returns 0..1.</summary>
        private static float Fbm(float u, float v, HeightmapSettings s, Vector2[] offsets)
        {
            float frequency = s.bumpFrequency;
            float amplitude = 1f;
            float sum = 0f;
            float total = 0f;
            for (int i = 0; i < offsets.Length; i++)
            {
                float noise = Mathf.PerlinNoise(u * frequency + offsets[i].x, v * frequency + offsets[i].y);
                sum += noise * amplitude;
                total += amplitude;
                amplitude *= s.persistence;
                frequency *= s.lacunarity;
            }
            return total > 0f ? sum / total : 0f;
        }

        /// <summary>1 at the very edge, falling smoothly to 0 at the inner side of the ring.</summary>
        private static float MountainRing(float u, float v, HeightmapSettings s, Vector2 offset)
        {
            float edgeDistance = Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v));
            float ring = Mathf.SmoothStep(1f, 0f, edgeDistance / s.ringWidth);
            float noise = Mathf.PerlinNoise(u * s.ringNoiseFrequency + offset.x, v * s.ringNoiseFrequency + offset.y);
            float unevenness = Mathf.Lerp(1f - s.ringNoiseAmount, 1f, noise);
            return ring * unevenness;
        }

        private static Vector2 RandomOffset(System.Random random, int range)
        {
            return new Vector2(random.Next(-range, range), random.Next(-range, range));
        }
    }
}
