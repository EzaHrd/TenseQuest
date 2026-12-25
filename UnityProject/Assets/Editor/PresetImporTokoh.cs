using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace TenseQuest.EditorTools
{
    // Impor tokoh 3D dari Blender (folder Blender/ di akar repo): kerangka Humanoid, supaya semua tokoh memakai gerakan yang sama.
    public class PresetImporTokoh : AssetPostprocessor
    {
        public const string Folder = "Assets/Resources/HD/Tokoh3D/";
        private const string FolderSatwa = "Assets/Resources/HD/Satwa/";
        private const string BerkasGerak = Folder + "Gerak.fbx";

        private static readonly Dictionary<string, string> PetaGerak = new Dictionary<string, string>
        {
            { "Hips", "pelvis" }, { "Spine", "spine_01" }, { "Chest", "spine_02" }, { "UpperChest", "spine_03" }, { "Neck", "neck_01" }, { "Head", "Head" },
            { "LeftShoulder", "clavicle_l" }, { "LeftUpperArm", "upperarm_l" }, { "LeftLowerArm", "lowerarm_l" }, { "LeftHand", "hand_l" },
            { "RightShoulder", "clavicle_r" }, { "RightUpperArm", "upperarm_r" }, { "RightLowerArm", "lowerarm_r" }, { "RightHand", "hand_r" },
            { "LeftUpperLeg", "thigh_l" }, { "LeftLowerLeg", "calf_l" }, { "LeftFoot", "foot_l" }, { "LeftToes", "ball_l" },
            { "RightUpperLeg", "thigh_r" }, { "RightLowerLeg", "calf_r" }, { "RightFoot", "foot_r" }, { "RightToes", "ball_r" },
        };

        private void OnPreprocessModel()
        {
            bool satwa = assetPath.StartsWith(FolderSatwa);
            if (!assetPath.StartsWith(Folder) && !satwa) return;
            var imp = (ModelImporter)assetImporter;
            imp.importBlendShapes = false;
            imp.importCameras = false;
            imp.importLights = false;
            imp.materialImportMode = ModelImporterMaterialImportMode.None;
            imp.bakeAxisConversion = true;
            imp.importNormals = ModelImporterNormals.Import;
            imp.importTangents = ModelImporterTangents.None;
            imp.meshCompression = ModelImporterMeshCompression.Off;
            imp.isReadable = false;
            if (satwa)
            {
                // Hewan dan makhluk glitch digerakkan lewat kode (Satwa.cs), tanpa Animator.
                imp.animationType = ModelImporterAnimationType.None;
                imp.importAnimation = false;
                return;
            }

            imp.animationType = ModelImporterAnimationType.Human;
            imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            bool gerak = assetPath == BerkasGerak;
            imp.importAnimation = gerak;
            imp.optimizeGameObjects = false;
            var tulang = new List<HumanBone>();
            foreach (string nama in HumanTrait.BoneName)
            {
                string polos = nama.Replace(" ", "");
                string b = null;
                if (gerak)
                {
                    if (!PetaGerak.TryGetValue(polos, out b)) b = Jari(nama);
                }
                else if (Ada(polos)) b = polos;

                if (b != null) tulang.Add(new HumanBone { humanName = nama, boneName = b, limit = new HumanLimit { useDefaultValues = true } });
            }

            HumanDescription d = imp.humanDescription;
            d.human = tulang.ToArray();
            d.upperArmTwist = d.lowerArmTwist = d.upperLegTwist = d.lowerLegTwist = 0.5f;
            d.armStretch = d.legStretch = 0.05f;
            d.feetSpacing = 0f;
            d.hasTranslationDoF = false;
            imp.humanDescription = d;
        }

        // Unity menebak sendiri pasangan tulang bila daftar kerangka kosong, dan tebakannya memakai tulang kain sebagai kaki.
        // Karena itu kerangka ditulis dari hierarki asli, lalu berkas diimpor sekali lagi.
        private void OnPostprocessModel(GameObject g)
        {
            if (!assetPath.StartsWith(Folder)) return;
            foreach (SkinnedMeshRenderer r in g.GetComponentsInChildren<SkinnedMeshRenderer>()) TandaiLapisDalam(r);
            var imp = (ModelImporter)assetImporter;
            SkeletonBone[] lama = imp.humanDescription.skeleton;
            var baru = new List<SkeletonBone>();
            Susun(g.transform, null, baru);
            if (Sama(lama, baru)) return;
            string jalur = assetPath;
            EditorApplication.delayCall += () =>
            {
                var i = (ModelImporter)AssetImporter.GetAtPath(jalur);
                HumanDescription d = i.humanDescription;
                d.skeleton = baru.ToArray();
                i.humanDescription = d;
                i.SaveAndReimport();
            };
        }

        // uv2.x = 1 untuk celana dan sepatu bagian atas, 0 di dekat tanah; dipakai Tokoh.shader agar kaki tidak menembus kain.
        private static void TandaiLapisDalam(SkinnedMeshRenderer r)
        {
            Mesh m = r.sharedMesh;
            string[] tulang = r.bones.Select(b => b == null ? "" : b.name).ToArray();
            var uv = new Vector2[m.vertexCount];
            BoneWeight[] bobot = m.boneWeights;
            Vector3[] titik = m.vertices;
            for (int i = 0; i < uv.Length; i++)
            {
                BoneWeight w = bobot[i];
                float kaki = 0f, kain = 0f;
                void T(int b, float n)
                {
                    if (tulang[b].StartsWith("Kain_")) kain += n;
                    else if (tulang[b].EndsWith("Leg") || tulang[b].EndsWith("Foot") || tulang[b].EndsWith("Toes")) kaki += n;
                }

                T(w.boneIndex0, w.weight0);
                T(w.boneIndex1, w.weight1);
                T(w.boneIndex2, w.weight2);
                T(w.boneIndex3, w.weight3);
                float tinggi = r.transform.TransformPoint(titik[i]).y;
                uv[i] = new Vector2(kain > 0.01f ? 0f : Mathf.Clamp01(kaki * 2f) * Mathf.InverseLerp(0.09f, 0.22f, tinggi), 0f);
            }

            m.uv3 = uv;
        }

        private static readonly FieldInfo NamaInduk = typeof(SkeletonBone).GetField("parentName", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        private static void Susun(Transform t, string induk, List<SkeletonBone> hasil)
        {
            string nama = induk == null ? t.name.Replace("(Clone)", "") + "(Clone)" : t.name;
            object b = new SkeletonBone { name = nama, position = t.localPosition, rotation = t.localRotation, scale = t.localScale };
            NamaInduk?.SetValue(b, induk ?? "");
            hasil.Add((SkeletonBone)b);
            foreach (Transform c in t) Susun(c, nama, hasil);
        }

        private static bool Sama(SkeletonBone[] a, List<SkeletonBone> b)
        {
            if (a == null || a.Length != b.Count) return false;
            for (int i = 0; i < a.Length; i++)
                if (a[i].name != b[i].name || (a[i].position - b[i].position).sqrMagnitude > 1e-6f || Quaternion.Angle(a[i].rotation, b[i].rotation) > 0.1f) return false;
            return true;
        }

        private static bool Ada(string polos) => PetaGerak.ContainsKey(polos) ||
            (polos.Contains("Index") || polos.Contains("Middle") || polos.Contains("Thumb")) && !polos.Contains("Distal");

        private static string Jari(string nama)
        {
            string[] p = nama.Split(' ');
            if (p.Length != 3) return null;
            string s = p[0] == "Left" ? "l" : "r", n = p[2] == "Proximal" ? "01" : p[2] == "Intermediate" ? "02" : "03";
            string j = p[1] == "Little" ? "pinky" : p[1].ToLowerInvariant();
            return j + "_" + n + "_" + s;
        }

        private void OnPreprocessAnimation()
        {
            if (assetPath != BerkasGerak) return;
            var imp = (ModelImporter)assetImporter;
            ModelImporterClipAnimation[] klip = imp.defaultClipAnimations;
            foreach (ModelImporterClipAnimation k in klip)
            {
                k.name = k.takeName.Contains("|") ? k.takeName.Substring(k.takeName.LastIndexOf('|') + 1) : k.takeName;
                k.loopTime = k.name.Contains("_Loop") || k.name == "Sword_Idle";
                k.loopPose = k.loopTime;
                k.lockRootRotation = k.lockRootHeightY = k.lockRootPositionXZ = true;
                k.keepOriginalOrientation = k.keepOriginalPositionY = k.keepOriginalPositionXZ = true;
            }

            imp.clipAnimations = klip;
            imp.animationCompression = ModelImporterAnimationCompression.Optimal;
        }

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Folder)) return;
            var imp = (TextureImporter)assetImporter;
            imp.textureType = TextureImporterType.Default;
            imp.alphaIsTransparency = true;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.filterMode = FilterMode.Trilinear;
            imp.anisoLevel = 8;
            imp.mipmapEnabled = true;
            imp.maxTextureSize = 1024;
            imp.textureCompression = TextureImporterCompression.CompressedHQ;
        }
    }
}
