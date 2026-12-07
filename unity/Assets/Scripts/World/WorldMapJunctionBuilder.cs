using System;
using System.Collections.Generic;
using UnityEngine;

namespace Citygame.World
{
    /// <summary>
    /// Builds shared paved pads where three or more OSM road arms meet.
    /// Endpoints are spatially clustered so split OSM ways do not leave pinholes.
    /// </summary>
    public static class WorldMapJunctionBuilder
    {
        const float CellSize = 3f;
        const int RadialSegments = 16;

        struct Arm
        {
            public Vector2 point;
            public Vector2 direction;
            public float halfWidth;
        }

        public static int Build(Transform root, WorldMapFeature[] features, Material material, Terrain terrain)
        {
            if (root == null || features == null || material == null) return 0;

            Dictionary<Vector2Int, List<Arm>> clusters = new Dictionary<Vector2Int, List<Arm>>();
            foreach (WorldMapFeature feature in features)
            {
                if (feature == null || feature.kind != "road" || feature.points == null || feature.points.Length < 2)
                    continue;

                AddArm(clusters, feature.points[0], feature.points[1] - feature.points[0], feature.width);
                int last = feature.points.Length - 1;
                AddArm(clusters, feature.points[last], feature.points[last - 1] - feature.points[last], feature.width);
            }

            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            int junctionCount = 0;

            foreach (KeyValuePair<Vector2Int, List<Arm>> entry in clusters)
            {
                List<Arm> arms = entry.Value;
                if (arms.Count < 3) continue;

                Vector2 center = Vector2.zero;
                float radius = 0f;
                List<Vector2> distinctDirections = new List<Vector2>();
                for (int i = 0; i < arms.Count; i++)
                {
                    center += arms[i].point;
                    radius = Mathf.Max(radius, arms[i].halfWidth + 0.65f);
                    Vector2 direction = arms[i].direction;
                    bool duplicate = false;
                    for (int j = 0; j < distinctDirections.Count; j++)
                    {
                        // Roads pointing in the same direction are one arm;
                        // opposing directions remain separate approaches.
                        if (Vector2.Dot(direction, distinctDirections[j]) > 0.94f)
                        {
                            duplicate = true;
                            break;
                        }
                    }
                    if (!duplicate) distinctDirections.Add(direction);
                }

                if (distinctDirections.Count < 3) continue;
                center /= arms.Count;
                AddPad(root, terrain, center, radius, vertices, triangles);
                junctionCount++;
            }

            if (triangles.Count == 0) return 0;

            Mesh mesh = new Mesh { name = "OSM shared road junction pads" };
            if (vertices.Count > 65535)
            {
                if (!SystemInfo.supports32bitsIndices)
                {
                    UnityEngine.Object.Destroy(mesh);
                    Debug.LogWarning("Skipping oversized road-junction mesh on a device without 32-bit index support.");
                    return 0;
                }
                mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            }
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();

            GameObject junctions = new GameObject("OSM Road Junctions");
            junctions.transform.SetParent(root, false);
            junctions.AddComponent<MeshFilter>().sharedMesh = mesh;
            junctions.AddComponent<MeshRenderer>().sharedMaterial = material;
            junctions.AddComponent<MeshCollider>().sharedMesh = mesh;
            return junctionCount;
        }

        static void AddArm(Dictionary<Vector2Int, List<Arm>> clusters, Vector2 point, Vector2 tangent, float width)
        {
            if (float.IsNaN(point.x) || float.IsInfinity(point.x) ||
                float.IsNaN(point.y) || float.IsInfinity(point.y) ||
                tangent.sqrMagnitude < 0.0001f) return;

            Vector2Int key = new Vector2Int(
                Mathf.RoundToInt(point.x / CellSize),
                Mathf.RoundToInt(point.y / CellSize));
            if (!clusters.TryGetValue(key, out List<Arm> arms))
            {
                arms = new List<Arm>();
                clusters.Add(key, arms);
            }
            arms.Add(new Arm
            {
                point = point,
                direction = tangent.normalized,
                halfWidth = Mathf.Clamp(width, 2f, 18f) * 0.5f
            });
        }

        static void AddPad(Transform root, Terrain terrain, Vector2 center, float radius,
            List<Vector3> vertices, List<int> triangles)
        {
            int first = vertices.Count;
            float centerHeight = SampleHeight(root, terrain, center);
            vertices.Add(new Vector3(center.x, centerHeight + 0.055f, center.y));

            for (int i = 0; i < RadialSegments; i++)
            {
                float angle = (i / (float)RadialSegments) * Mathf.PI * 2f;
                Vector2 point = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                vertices.Add(new Vector3(point.x, SampleHeight(root, terrain, point) + 0.055f, point.y));
            }

            for (int i = 0; i < RadialSegments; i++)
            {
                int current = first + 1 + i;
                int next = first + 1 + ((i + 1) % RadialSegments);
                // Reverse the XZ winding so the visible face points upward.
                triangles.Add(first);
                triangles.Add(next);
                triangles.Add(current);
            }
        }

        static float SampleHeight(Transform root, Terrain terrain, Vector2 point)
        {
            if (terrain == null || terrain.terrainData == null) return 0f;
            Vector3 world = root.TransformPoint(new Vector3(point.x, 0f, point.y));
            Vector3 origin = terrain.transform.position;
            Vector3 size = terrain.terrainData.size;
            if (world.x < origin.x || world.z < origin.z ||
                world.x > origin.x + size.x || world.z > origin.z + size.z) return 0f;
            float height = terrain.SampleHeight(world) + origin.y;
            return root.InverseTransformPoint(new Vector3(world.x, height, world.z)).y;
        }
    }
}
