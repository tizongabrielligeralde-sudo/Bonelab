using UnityEngine;

namespace VRHandGame
{
    /// <summary>
    /// Procedural 3D hand: 21 joint spheres, 21 bone capsules and a double-sided palm mesh.
    /// Built at runtime from primitives, so no external assets or shaders are required.
    /// Call Pose() every frame with 21 world-space landmark positions.
    /// </summary>
    public class HandModel : MonoBehaviour
    {
        public Color skinColor = new Color(0.93f, 0.74f, 0.62f);
        public Color pinchColor = new Color(1f, 0.85f, 0.3f);

        const float JointDiameter = 0.016f;
        const float BoneDiameter = 0.014f;

        readonly Transform[] joints = new Transform[HandLandmark.Count];
        Transform[] bones;
        Mesh palm;
        Renderer palmRenderer;
        readonly Vector3[] palmVerts = new Vector3[14];
        Material mat;
        bool built;

        public void Build()
        {
            if (built) return;
            built = true;

            // Borrow the pipeline's default material from a primitive (avoids Shader.Find stripping in builds).
            var tmp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            var baseMat = tmp.GetComponent<Renderer>().sharedMaterial;
            Destroy(tmp);
            mat = new Material(baseMat) { color = skinColor };

            for (int i = 0; i < HandLandmark.Count; i++)
                joints[i] = MakePart(PrimitiveType.Sphere, "J" + i);

            int boneCount = HandLandmark.Bones.GetLength(0);
            bones = new Transform[boneCount];
            for (int i = 0; i < boneCount; i++)
                bones[i] = MakePart(PrimitiveType.Cylinder, "B" + i);

            // Palm: center + 6 outline verts, duplicated for back face (14 verts)
            palm = new Mesh { name = "Palm" };
            palm.vertices = palmVerts;
            var tris = new int[6 * 3 * 2];
            int t = 0;
            for (int i = 0; i < 6; i++)
            {
                tris[t++] = i; tris[t++] = (i + 1) % 6; tris[t++] = 6;                    // front
                tris[t++] = 7 + (i + 1) % 6; tris[t++] = 7 + i; tris[t++] = 7 + 6;        // back (reversed)
            }
            palm.triangles = tris;
            palm.MarkDynamic();
            var go = new GameObject("Palm");
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = palm;
            palmRenderer = go.AddComponent<MeshRenderer>();
            palmRenderer.sharedMaterial = mat;
            palmRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        Transform MakePart(PrimitiveType type, string n)
        {
            var g = GameObject.CreatePrimitive(type);
            g.name = n;
            Destroy(g.GetComponent<Collider>());
            g.transform.SetParent(transform, false);
            var r = g.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return g.transform;
        }

        public void SetVisible(bool v)
        {
            if (!built) return;
            foreach (var j in joints) j.gameObject.SetActive(v);
            foreach (var b in bones) b.gameObject.SetActive(v);
            palmRenderer.gameObject.SetActive(v);
        }

        /// <param name="world">21 world-space joint positions</param>
        /// <param name="pinch">0..1, tints the hand when pinching</param>
        /// <param name="scale">visual thickness multiplier</param>
        public void Pose(Vector3[] world, float pinch, float scale)
        {
            if (!built) Build();
            SetVisible(true);
            mat.color = Color.Lerp(skinColor, pinchColor, Mathf.Clamp01(pinch));

            for (int i = 0; i < HandLandmark.Count; i++)
            {
                joints[i].position = world[i];
                float d = JointDiameter * scale * ((i % 4 == 0 && i != 0) ? 1.05f : 1f);
                if (i == 0) d *= 2.0f;
                joints[i].localScale = Vector3.one * d;
            }

            for (int i = 0; i < bones.Length; i++)
            {
                Vector3 a = world[HandLandmark.Bones[i, 0]];
                Vector3 b = world[HandLandmark.Bones[i, 1]];
                Vector3 dir = b - a;
                float len = dir.magnitude;
                if (len < 1e-5f) continue;
                bones[i].position = (a + b) * 0.5f;
                bones[i].rotation = Quaternion.FromToRotation(Vector3.up, dir / len);
                float thick = BoneDiameter * scale * (i >= 18 ? 0.9f : 1f);
                bones[i].localScale = new Vector3(thick, len * 0.5f, thick);
            }

            UpdatePalm(world, scale);
        }

        void UpdatePalm(Vector3[] w, float scale)
        {
            Vector3 center = Vector3.zero;
            for (int i = 0; i < 6; i++) center += w[HandLandmark.PalmLoop[i]];
            center /= 6f;
            Vector3 n = Vector3.Cross(w[5] - w[0], w[17] - w[0]).normalized * (0.006f * scale);
            for (int i = 0; i < 6; i++)
            {
                Vector3 p = w[HandLandmark.PalmLoop[i]];
                palmVerts[i] = p + n;
                palmVerts[7 + i] = p - n;
            }
            palmVerts[6] = center + n * 1.3f;
            palmVerts[13] = center - n * 1.3f;
            palm.vertices = palmVerts;
            palm.RecalculateNormals();
            palm.RecalculateBounds();
        }
    }
}
