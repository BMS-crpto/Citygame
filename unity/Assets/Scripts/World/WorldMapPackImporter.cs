using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Citygame.World
{
    [Serializable] public class WorldMapDocument { public string regionId; public string countryCode; public string source; public string attribution; public float originLat; public float originLon; public WorldMapTerrainData terrain; public WorldMapFeature[] features; }
    [Serializable] public class WorldMapFeature { public string kind; public string name; public string roadClass; public float width; public float height; public Vector2[] points; public float[] elevations; }
    [Serializable] public class WorldMapTerrainData { public int resolution; public Vector3 size; public float baseElevation; public Vector2 origin; public float[] heights; }

    public static class WorldMapPackImporter
    {
        public static bool TryBuild(Transform parent, string resourcePath, string expectedCountryCode = null, string expectedRegionId = null, string roadProfileId = null, string architectureProfileId = null)
        {
            if (parent == null || string.IsNullOrWhiteSpace(resourcePath) ||
                resourcePath.Contains("..") || resourcePath.StartsWith("/") || resourcePath.Contains("\\"))
                return false;
            TextAsset asset = Resources.Load<TextAsset>(resourcePath);
            if (asset == null) return false;
            WorldMapDocument doc;
            try { doc = JsonUtility.FromJson<WorldMapDocument>(asset.text); }
            catch (Exception e) { Debug.LogError("World map data could not be parsed: " + e.Message); return false; }
            if (doc == null) return false;
            if (!string.IsNullOrWhiteSpace(expectedCountryCode) &&
                !string.Equals(doc.countryCode, expectedCountryCode, StringComparison.OrdinalIgnoreCase))
            {
                Debug.LogError("World map country code does not match the selected region profile.");
                return false;
            }
            if (!string.IsNullOrWhiteSpace(expectedRegionId) &&
                !string.Equals(doc.regionId, expectedRegionId, StringComparison.Ordinal))
            {
                Debug.LogError("World map region ID does not match the selected region profile.");
                return false;
            }
            WorldMapFeature[] features = doc.features ?? Array.Empty<WorldMapFeature>();

            Shader mapShader = ResolveMapShader();
            if (mapShader == null)
            {
                Debug.LogWarning("World map import could not find a compatible shader. Falling back to the procedural city.");
                return false;
            }

            Transform root = new GameObject("WORLD MAP • OPENSTREETMAP DATA").transform;
            root.SetParent(parent, false);
            TryBuildTerrain(root, doc.terrain);
            Terrain terrain = root.GetComponentInChildren<Terrain>();
            Material road = Mat(new Color(.12f,.13f,.14f), mapShader);
            Material sidewalk = Mat(new Color(.34f,.35f,.34f), mapShader);
            Color markingColor = !string.IsNullOrEmpty(roadProfileId) && roadProfileId.StartsWith("us-", StringComparison.Ordinal)
                ? new Color(.96f,.78f,.16f) : new Color(.91f,.91f,.84f);
            Material roadMarking = Mat(markingColor, mapShader);
            Material water = Mat(new Color(.08f,.34f,.48f), mapShader);
            Material park = Mat(new Color(.20f,.38f,.20f), mapShader);
            Material building = Mat(new Color(.57f,.49f,.39f), mapShader);
            int roads = BuildRoads(root, features, road, terrain);
            BuildRoadDetails(root, features, sidewalk, roadMarking, terrain, roadProfileId);
            int junctions = WorldMapJunctionBuilder.Build(root, features, road, terrain);
            int buildings = 0, waterCount = 0;
            foreach (WorldMapFeature f in features)
            {
                if (!HasFiniteGeometry(f) || f.kind == "road") continue;
                if (f.kind == "building") { if (MakeFootprint(root, f, building, terrain, architectureProfileId)) buildings++; }
                else if (f.kind == "water") { if (MakeFlatPolygon(root, f, water, terrain)) waterCount++; }
                else if (f.kind == "waterline") MakeWaterLine(root, f, water, terrain);
                else if (f.kind == "park") MakeFlatPolygon(root, f, park, terrain);
            }
            if (roads == 0 && terrain == null)
            {
                DestroyGeneratedMeshes(root);
                DestroyGenerated(root.gameObject);
                DestroyGenerated(road);
                DestroyGenerated(water);
                DestroyGenerated(park);
                DestroyGenerated(building);
                Debug.LogWarning("World map import produced neither usable roads nor valid terrain. Falling back to the procedural city.");
                return false;
            }
            Debug.Log("Imported world map pack: " + roads + " roads, " + junctions + " junctions, " + buildings + " building footprints, " + waterCount + " water features. " + doc.attribution);
            return true;
        }

        static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        static bool HasFiniteGeometry(WorldMapFeature feature)
        {
            if (feature == null || feature.points == null || feature.points.Length < 2)
                return false;
            for (int i = 0; i < feature.points.Length; i++)
                if (!IsFinite(feature.points[i].x) || !IsFinite(feature.points[i].y))
                    return false;
            if (feature.elevations != null)
            {
                if (feature.elevations.Length != feature.points.Length)
                    return false;
                for (int i = 0; i < feature.elevations.Length; i++)
                    if (!IsFinite(feature.elevations[i]))
                        return false;
            }
            return true;
        }

        static bool TryBuildTerrain(Transform root, WorldMapTerrainData source)
        {
            if (source == null || source.resolution < 33 || source.resolution > 513 ||
                ((source.resolution - 1) & (source.resolution - 2)) != 0 ||
                source.heights == null || source.heights.Length != source.resolution * source.resolution ||
                !IsFinite(source.size.x) || !IsFinite(source.size.y) || !IsFinite(source.size.z) ||
                !IsFinite(source.baseElevation) || !IsFinite(source.origin.x) || !IsFinite(source.origin.y) ||
                source.size.x <= 0f || source.size.y <= 0f || source.size.z <= 0f) return false;
            float[,] heights = new float[source.resolution, source.resolution];
            for (int z = 0; z < source.resolution; z++)
                for (int x = 0; x < source.resolution; x++)
                {
                    float value = source.heights[z * source.resolution + x];
                    if (!IsFinite(value) || value < 0f || value > 1f) return false;
                    heights[z, x] = value;
                }
            TerrainData terrainData = new TerrainData();
            terrainData.heightmapResolution = source.resolution;
            terrainData.size = source.size;
            terrainData.SetHeights(0, 0, heights);
            GameObject terrainObject = Terrain.CreateTerrainGameObject(terrainData);
            terrainObject.name = "Imported DEM Terrain";
            terrainObject.transform.SetParent(root, false);
            terrainObject.transform.localPosition = new Vector3(source.origin.x, source.baseElevation, source.origin.y);
            terrainObject.GetComponent<TerrainCollider>().terrainData = terrainData;
            return true;
        }
        static float TerrainHeightAt(Transform root, Terrain terrain, float x, float z)
        {
            if (terrain == null || terrain.terrainData == null) return 0f;
            Vector3 world = root.TransformPoint(new Vector3(x, 0f, z));
            Vector3 origin = terrain.transform.position;
            Vector3 size = terrain.terrainData.size;
            if (world.x < origin.x || world.z < origin.z ||
                world.x > origin.x + size.x || world.z > origin.z + size.z) return 0f;
            float sampledWorldY = terrain.SampleHeight(world) + origin.y;
            return root.InverseTransformPoint(new Vector3(world.x, sampledWorldY, world.z)).y;
        }
        static void DestroyGenerated(UnityEngine.Object target)
        {
            if (target == null) return;
            if (Application.isPlaying) UnityEngine.Object.Destroy(target);
            else UnityEngine.Object.DestroyImmediate(target);
        }

        static void DestroyGeneratedMeshes(Transform root)
        {
            if (root == null) return;
            MeshFilter[] filters = root.GetComponentsInChildren<MeshFilter>();
            for (int i = 0; i < filters.Length; i++)
                DestroyGenerated(filters[i].sharedMesh);
        }

        static bool SetMeshIndexFormat(Mesh mesh, int vertexCount)
        {
            if (vertexCount <= 65535) return true;
            if (!SystemInfo.supports32bitsIndices)
            {
                Debug.LogWarning("Skipping oversized OSM mesh because this device does not support 32-bit mesh indices.");
                return false;
            }
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            return true;
        }

        // OSM contains many short road ways. Creating one GameObject and
        // MeshCollider per way would produce tens of thousands of objects and
        // overwhelm mobile scene loading. Batch road geometry into bounded
        // mesh chunks while preserving each way's independent triangle strips.
        static int BuildRoads(Transform root, WorldMapFeature[] features, Material material, Terrain terrain)
        {
            const int maxChunkVertices = 60000;
            List<Vector3> vertices = new List<Vector3>(maxChunkVertices);
            List<int> triangles = new List<int>(maxChunkVertices * 3);
            int roads = 0;
            int chunkIndex = 0;

            Action flush = () =>
            {
                if (vertices.Count == 0 || triangles.Count == 0) return;
                Mesh mesh = new Mesh { name = "Batched OSM road surfaces " + chunkIndex };
                mesh.vertices = vertices.ToArray();
                mesh.triangles = triangles.ToArray();
                mesh.RecalculateNormals();
                GameObject go = new GameObject("OSM Roads • Batch " + chunkIndex);
                go.transform.SetParent(root, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                go.AddComponent<MeshRenderer>().sharedMaterial = material;
                go.AddComponent<MeshCollider>().sharedMesh = mesh;
                chunkIndex++;
                vertices.Clear();
                triangles.Clear();
            };

            foreach (WorldMapFeature feature in features)
            {
                if (feature == null || feature.kind != "road" || !HasFiniteGeometry(feature))
                    continue;
                int count = feature.points.Length;
                if (count * 2 > maxChunkVertices)
                    continue;
                if (vertices.Count + count * 2 > maxChunkVertices)
                    flush();

                int firstVertex = vertices.Count;
                float halfWidth = Mathf.Clamp(feature.width, 2f, 18f) * 0.5f;
                for (int i = 0; i < count; i++)
                {
                    Vector2 before = feature.points[Mathf.Max(0, i - 1)];
                    Vector2 after = feature.points[Mathf.Min(count - 1, i + 1)];
                    Vector2 tangent = (after - before).normalized;
                    Vector2 side = new Vector2(-tangent.y, tangent.x) * halfWidth;
                    Vector2 point = feature.points[i];
                    float roadY = feature.elevations != null && feature.elevations.Length == count
                        ? feature.elevations[i]
                        : TerrainHeightAt(root, terrain, point.x, point.y);
                    roadY += 0.035f;
                    vertices.Add(new Vector3(point.x + side.x, roadY, point.y + side.y));
                    vertices.Add(new Vector3(point.x - side.x, roadY, point.y - side.y));

                    if (i == count - 1) continue;
                    int v = firstVertex + i * 2;
                    triangles.Add(v); triangles.Add(v + 2); triangles.Add(v + 1);
                    triangles.Add(v + 1); triangles.Add(v + 2); triangles.Add(v + 3);
                }
                roads++;
            }

            flush();
            return roads;
        }


        // Add mobile-friendly road furniture in bounded batches. Wider urban
        // roads receive raised pedestrian walks, low kerbs and dashed centre
        // lines; minor paths remain unobstructed. Geometry follows the source
        // road class/width rather than assuming every country has Lagos roads.
        static void BuildRoadDetails(Transform root, WorldMapFeature[] features,
            Material sidewalkMaterial, Material markingMaterial, Terrain terrain, string roadProfileId)
        {
            const int maxChunkVertices = 60000;
            List<Vector3> walkVertices = new List<Vector3>(maxChunkVertices);
            List<int> walkTriangles = new List<int>(maxChunkVertices * 2);
            List<Vector3> markVertices = new List<Vector3>(maxChunkVertices);
            List<int> markTriangles = new List<int>(maxChunkVertices * 2);
            int walkChunk = 0, markChunk = 0;

            Action flushWalk = () =>
            {
                if (walkVertices.Count == 0) return;
                Mesh mesh = new Mesh { name = "Batched raised sidewalks and kerbs " + walkChunk };
                mesh.SetVertices(walkVertices);
                mesh.SetTriangles(walkTriangles, 0);
                mesh.RecalculateNormals();
                GameObject go = new GameObject("OSM Sidewalks and Kerbs • Batch " + walkChunk);
                go.transform.SetParent(root, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                go.AddComponent<MeshRenderer>().sharedMaterial = sidewalkMaterial;
                go.AddComponent<MeshCollider>().sharedMesh = mesh;
                walkChunk++;
                walkVertices.Clear();
                walkTriangles.Clear();
            };

            Action flushMarks = () =>
            {
                if (markVertices.Count == 0) return;
                Mesh mesh = new Mesh { name = "Batched road lane markings " + markChunk };
                mesh.SetVertices(markVertices);
                mesh.SetTriangles(markTriangles, 0);
                mesh.RecalculateNormals();
                GameObject go = new GameObject("OSM Lane Markings • Batch " + markChunk);
                go.transform.SetParent(root, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                go.AddComponent<MeshRenderer>().sharedMaterial = markingMaterial;
                markChunk++;
                markVertices.Clear();
                markTriangles.Clear();
            };

            foreach (WorldMapFeature feature in features)
            {
                if (feature == null || feature.kind != "road" || !HasFiniteGeometry(feature))
                    continue;
                int count = feature.points.Length;
                float width = Mathf.Clamp(feature.width, 2f, 18f);
                bool hasSidewalks = width >= 5.5f &&
                    feature.roadClass != "footway" && feature.roadClass != "path" &&
                    feature.roadClass != "track" && feature.roadClass != "pedestrian";
                bool hasCentreLine = width >= 7.5f &&
                    (feature.roadClass == "motorway" || feature.roadClass == "trunk" ||
                     feature.roadClass == "primary" || feature.roadClass == "secondary" ||
                     feature.roadClass == "tertiary");
                float halfWidth = width * 0.5f;
                float walkWidth = !string.IsNullOrEmpty(roadProfileId) && roadProfileId.StartsWith("us-", StringComparison.Ordinal)
                    ? 1.8f : (!string.IsNullOrEmpty(roadProfileId) && roadProfileId.StartsWith("gb-", StringComparison.Ordinal) ? 1.65f : 1.45f);

                if (hasSidewalks)
                {
                    if (walkVertices.Count + (count - 1) * 24 > maxChunkVertices)
                        flushWalk();
                    for (int i = 0; i < count - 1; i++)
                    {
                        Vector2 a = feature.points[i];
                        Vector2 b = feature.points[i + 1];
                        Vector2 segment = b - a;
                        if (segment.sqrMagnitude < 0.0001f) continue;
                        Vector2 side = new Vector2(-segment.y, segment.x).normalized;
                        float yA = feature.elevations != null && feature.elevations.Length == count
                            ? feature.elevations[i] : TerrainHeightAt(root, terrain, a.x, a.y);
                        float yB = feature.elevations != null && feature.elevations.Length == count
                            ? feature.elevations[i + 1] : TerrainHeightAt(root, terrain, b.x, b.y);
                        if (walkVertices.Count + 24 > maxChunkVertices)
                            flushWalk();
                        AddSidewalkSegment(walkVertices, walkTriangles, a, b, side,
                            halfWidth, walkWidth, yA + 0.035f, yB + 0.035f);
                        AddSidewalkSegment(walkVertices, walkTriangles, a, b, -side,
                            halfWidth, walkWidth, yA + 0.035f, yB + 0.035f);
                    }
                }

                if (hasCentreLine)
                {
                    float distanceOnWay = 0f;
                    const float dashLength = 3f;
                    const float cycleLength = 8f;
                    const float lineWidth = 0.12f;
                    for (int i = 0; i < count - 1; i++)
                    {
                        Vector2 a = feature.points[i];
                        Vector2 b = feature.points[i + 1];
                        Vector2 delta = b - a;
                        float segmentLength = delta.magnitude;
                        if (segmentLength < 0.001f) continue;
                        Vector2 direction = delta / segmentLength;
                        float cursor = 0f;
                        while (cursor < segmentLength)
                        {
                            float phase = (distanceOnWay + cursor) % cycleLength;
                            float nextBoundary = phase < dashLength
                                ? dashLength - phase : cycleLength - phase;
                            float step = Mathf.Min(segmentLength - cursor, nextBoundary);
                            if (phase < dashLength && step > 0.025f)
                            {
                                if (markVertices.Count + 4 > maxChunkVertices)
                                    flushMarks();
                                float yA = feature.elevations != null && feature.elevations.Length == count
                                    ? feature.elevations[i] : TerrainHeightAt(root, terrain, a.x, a.y);
                                float yB = feature.elevations != null && feature.elevations.Length == count
                                    ? feature.elevations[i + 1] : TerrainHeightAt(root, terrain, b.x, b.y);
                                Vector2 start = a + direction * cursor;
                                Vector2 end = a + direction * (cursor + step);
                                Vector2 side = new Vector2(-direction.y, direction.x) * (lineWidth * 0.5f);
                                float startY = Mathf.Lerp(yA, yB, cursor / segmentLength) + 0.075f;
                                float endY = Mathf.Lerp(yA, yB, (cursor + step) / segmentLength) + 0.075f;
                                int first = markVertices.Count;
                                markVertices.Add(new Vector3(start.x + side.x, startY, start.y + side.y));
                                markVertices.Add(new Vector3(start.x - side.x, startY, start.y - side.y));
                                markVertices.Add(new Vector3(end.x + side.x, endY, end.y + side.y));
                                markVertices.Add(new Vector3(end.x - side.x, endY, end.y - side.y));
                                markTriangles.Add(first); markTriangles.Add(first + 2); markTriangles.Add(first + 1);
                                markTriangles.Add(first + 1); markTriangles.Add(first + 2); markTriangles.Add(first + 3);
                            }
                            cursor += Mathf.Max(step, 0.025f);
                        }
                        distanceOnWay += segmentLength;
                    }
                }
            }

            flushWalk();
            flushMarks();
        }

        static void AddSidewalkSegment(List<Vector3> vertices, List<int> triangles,
            Vector2 a, Vector2 b, Vector2 side, float halfRoadWidth, float walkWidth, float yA, float yB)
        {
            const float kerbHeight = 0.12f;
            Vector2 innerA = a + side * (halfRoadWidth + 0.08f);
            Vector2 innerB = b + side * (halfRoadWidth + 0.08f);
            Vector2 outerA = a + side * (halfRoadWidth + walkWidth);
            Vector2 outerB = b + side * (halfRoadWidth + walkWidth);
            int first = vertices.Count;

            // Walkable top surface.
            vertices.Add(new Vector3(innerA.x, yA + kerbHeight, innerA.y));
            vertices.Add(new Vector3(outerA.x, yA + kerbHeight, outerA.y));
            vertices.Add(new Vector3(innerB.x, yB + kerbHeight, innerB.y));
            vertices.Add(new Vector3(outerB.x, yB + kerbHeight, outerB.y));
            triangles.Add(first); triangles.Add(first + 1); triangles.Add(first + 2);
            triangles.Add(first + 1); triangles.Add(first + 3); triangles.Add(first + 2);

            // Raised inner kerb face, kept in the same batched mesh.
            vertices.Add(new Vector3(innerA.x, yA, innerA.y));
            vertices.Add(new Vector3(innerB.x, yB, innerB.y));
            triangles.Add(first + 4); triangles.Add(first); triangles.Add(first + 5);
            triangles.Add(first + 5); triangles.Add(first); triangles.Add(first + 2);
        }

        static void MakeWaterLine(Transform root, WorldMapFeature f, Material material, Terrain terrain)
        {
            GameObject go = new GameObject(string.IsNullOrEmpty(f.name) ? "OSM waterway" : f.name);
            go.transform.SetParent(root, false);
            LineRenderer line = go.AddComponent<LineRenderer>();
            line.useWorldSpace = false; line.positionCount = f.points.Length;
            line.widthMultiplier = Mathf.Clamp(f.width, 3f, 24f);
            line.sharedMaterial = material; line.numCapVertices = 3; line.numCornerVertices = 3;
            for (int i = 0; i < f.points.Length; i++)
                line.SetPosition(i, new Vector3(f.points[i].x, TerrainHeightAt(root, terrain, f.points[i].x, f.points[i].y) + .02f, f.points[i].y));
        }

        static float Cross(Vector2 a, Vector2 b)
        {
            return a.x * b.y - a.y * b.x;
        }

        static float Cross(Vector2 a, Vector2 b, Vector2 c)
        {
            return Cross(b - a, c - a);
        }

        static float SignedArea(List<Vector2> polygon)
        {
            double area = 0d;
            for (int i = 0; i < polygon.Count; i++)
            {
                Vector2 a = polygon[i];
                Vector2 b = polygon[(i + 1) % polygon.Count];
                area += (double)a.x * b.y - (double)b.x * a.y;
            }
            return (float)(area * 0.5d);
        }

        // OSM rings can contain duplicate or collinear nodes. Remove those
        // before triangulation and normalize the outline to counter-clockwise.
        static List<Vector2> CleanPolygon(Vector2[] points)
        {
            List<Vector2> polygon = new List<Vector2>(points.Length);
            for (int i = 0; i < points.Length; i++)
            {
                Vector2 point = points[i];
                if (polygon.Count == 0 || (point - polygon[polygon.Count - 1]).sqrMagnitude > 0.0001f)
                    polygon.Add(point);
            }

            if (polygon.Count > 2 && (polygon[0] - polygon[polygon.Count - 1]).sqrMagnitude <= 0.0001f)
                polygon.RemoveAt(polygon.Count - 1);

            bool changed = true;
            int passes = 0;
            while (changed && polygon.Count >= 3 && passes++ < points.Length * 2)
            {
                changed = false;
                for (int i = 0; i < polygon.Count; i++)
                {
                    Vector2 previous = polygon[(i + polygon.Count - 1) % polygon.Count];
                    Vector2 current = polygon[i];
                    Vector2 next = polygon[(i + 1) % polygon.Count];
                    Vector2 first = current - previous;
                    Vector2 second = next - current;
                    if (Mathf.Abs(Cross(first, second)) <= 0.001f && Vector2.Dot(first, second) >= -0.001f)
                    {
                        polygon.RemoveAt(i);
                        changed = true;
                        break;
                    }
                }
            }

            if (polygon.Count >= 3 && SignedArea(polygon) < 0f)
                polygon.Reverse();
            return polygon;
        }

        static bool PointInTriangle(Vector2 point, Vector2 a, Vector2 b, Vector2 c)
        {
            const float epsilon = 0.0001f;
            return Cross(a, b, point) >= -epsilon &&
                   Cross(b, c, point) >= -epsilon &&
                   Cross(c, a, point) >= -epsilon;
        }

        // Ear clipping handles concave OSM footprints; a triangle fan can
        // cross outside concave outlines and leave gaps in the city surface.
        static List<int> TriangulatePolygon(List<Vector2> polygon)
        {
            List<int> triangles = new List<int>(polygon.Count > 2 ? (polygon.Count - 2) * 3 : 0);
            if (polygon.Count < 3 || Mathf.Abs(SignedArea(polygon)) <= 0.0001f)
                return triangles;

            List<int> remaining = new List<int>(polygon.Count);
            for (int i = 0; i < polygon.Count; i++)
                remaining.Add(i);

            int safety = polygon.Count * polygon.Count;
            while (remaining.Count > 3 && safety-- > 0)
            {
                bool foundEar = false;
                for (int i = 0; i < remaining.Count; i++)
                {
                    int previous = remaining[(i + remaining.Count - 1) % remaining.Count];
                    int current = remaining[i];
                    int next = remaining[(i + 1) % remaining.Count];
                    if (Cross(polygon[previous], polygon[current], polygon[next]) <= 0.0001f)
                        continue;

                    bool containsVertex = false;
                    for (int j = 0; j < remaining.Count; j++)
                    {
                        int candidate = remaining[j];
                        if (candidate == previous || candidate == current || candidate == next)
                            continue;
                        if (PointInTriangle(polygon[candidate], polygon[previous], polygon[current], polygon[next]))
                        {
                            containsVertex = true;
                            break;
                        }
                    }

                    if (containsVertex)
                        continue;

                    triangles.Add(previous);
                    triangles.Add(current);
                    triangles.Add(next);
                    remaining.RemoveAt(i);
                    foundEar = true;
                    break;
                }

                if (!foundEar)
                    return new List<int>();
            }

            if (remaining.Count == 3)
            {
                triangles.Add(remaining[0]);
                triangles.Add(remaining[1]);
                triangles.Add(remaining[2]);
            }
            return triangles;
        }

        static bool MakeFootprint(Transform root, WorldMapFeature f, Material material, Terrain terrain, string architectureProfileId)
        {
            List<Vector2> polygon = CleanPolygon(f.points);
            List<int> caps = TriangulatePolygon(polygon);
            if (caps.Count < 3)
            {
                Debug.LogWarning("Skipping invalid OSM building footprint: " + f.name);
                return false;
            }

            float height = Mathf.Clamp(f.height, 3f, 65f);
            int count = polygon.Count;
            Vector3[] vertices = new Vector3[count * 2];
            for (int i = 0; i < count; i++)
            {
                Vector2 point = polygon[i];
                float groundY = TerrainHeightAt(root, terrain, point.x, point.y);
                vertices[i] = new Vector3(point.x, groundY, point.y);
                vertices[i + count] = new Vector3(point.x, groundY + height, point.y);
            }

            // The normalized outline is counter-clockwise in map coordinates.
            // Bottom faces point down, top faces point up, and side faces point out.
            List<int> triangles = new List<int>(caps.Count * 2 + count * 6);
            for (int i = 0; i < caps.Count; i += 3)
            {
                int a = caps[i];
                int b = caps[i + 1];
                int c = caps[i + 2];
                triangles.Add(a); triangles.Add(b); triangles.Add(c);
                triangles.Add(a + count); triangles.Add(c + count); triangles.Add(b + count);
            }

            for (int i = 0; i < count; i++)
            {
                int next = (i + 1) % count;
                triangles.Add(i); triangles.Add(next + count); triangles.Add(next);
                triangles.Add(i); triangles.Add(i + count); triangles.Add(next + count);
            }

            // Add a lightweight roof parapet to every imported footprint. The
            // profile controls its silhouette while keeping one mesh/collider per
            // building instead of spawning separate detail GameObjects.
            float parapetHeight = ArchitectureParapetHeight(architectureProfileId);
            int baseVertexCount = vertices.Length;
            Array.Resize(ref vertices, baseVertexCount + count * 2);
            for (int i = 0; i < count; i++)
            {
                Vector3 roofEdge = vertices[i + count];
                vertices[baseVertexCount + i] = roofEdge;
                vertices[baseVertexCount + count + i] = roofEdge + Vector3.up * parapetHeight;
            }
            for (int i = 0; i < count; i++)
            {
                int next = (i + 1) % count;
                int lowerA = baseVertexCount + i;
                int lowerB = baseVertexCount + next;
                int upperA = baseVertexCount + count + i;
                int upperB = baseVertexCount + count + next;
                triangles.Add(lowerA); triangles.Add(upperB); triangles.Add(lowerB);
                triangles.Add(lowerA); triangles.Add(upperA); triangles.Add(upperB);
            }

            Mesh mesh = new Mesh { name = "OSM architectural building shell" };
            if (!SetMeshIndexFormat(mesh, vertices.Length)) { UnityEngine.Object.Destroy(mesh); return false; }
            mesh.vertices = vertices;
            mesh.triangles = triangles.ToArray();
            mesh.RecalculateNormals();
            GameObject go = new GameObject(string.IsNullOrEmpty(f.name) ? "OSM building" : f.name);
            go.transform.SetParent(root, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = material;
            go.AddComponent<MeshCollider>().sharedMesh = mesh;
            return true;
        }

        static float ArchitectureParapetHeight(string architectureProfileId)
        {
            if (!string.IsNullOrEmpty(architectureProfileId) &&
                architectureProfileId.StartsWith("gb-", StringComparison.Ordinal)) return 0.32f;
            if (!string.IsNullOrEmpty(architectureProfileId) &&
                architectureProfileId.StartsWith("us-", StringComparison.Ordinal)) return 0.58f;
            // Nigeria/Lagos and unknown profiles use the regional starter silhouette.
            return 0.46f;
        }

        static bool MakeFlatPolygon(Transform root, WorldMapFeature f, Material material, Terrain terrain)
        {
            List<Vector2> polygon = CleanPolygon(f.points);
            List<int> indices = TriangulatePolygon(polygon);
            if (indices.Count < 3)
            {
                Debug.LogWarning("Skipping invalid OSM " + f.kind + " polygon: " + f.name);
                return false;
            }

            Vector3[] vertices = new Vector3[polygon.Count];
            for (int i = 0; i < vertices.Length; i++)
                vertices[i] = new Vector3(polygon[i].x, TerrainHeightAt(root, terrain, polygon[i].x, polygon[i].y) + 0.015f, polygon[i].y);

            // Reverse the counter-clockwise map winding so the visible surface faces up.
            List<int> triangles = new List<int>(indices.Count);
            for (int i = 0; i < indices.Count; i += 3)
            {
                triangles.Add(indices[i]);
                triangles.Add(indices[i + 2]);
                triangles.Add(indices[i + 1]);
            }

            Mesh mesh = new Mesh { name = "OSM " + f.kind + " polygon" };
            if (!SetMeshIndexFormat(mesh, vertices.Length)) { UnityEngine.Object.Destroy(mesh); return false; }
            mesh.vertices = vertices;
            mesh.triangles = triangles.ToArray();
            mesh.RecalculateNormals();
            GameObject go = new GameObject(string.IsNullOrEmpty(f.name) ? f.kind : f.name);
            go.transform.SetParent(root, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = material;
            return true;
        }

        static Shader ResolveMapShader()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Unlit/Color");
            return shader;
        }

        static Material Mat(Color color, Shader shader)
        {
            Material material = new Material(shader);
            material.color = color;
            return material;
        }
    }
}
// Backward-compatible entry point for the existing Lagos map resource.
public static class LagosRealMapImporter
{
    public static bool TryBuild(Transform parent)
    {
        return Citygame.World.WorldMapPackImporter.TryBuild(parent, "LagosMapData");
    }
}
