using System.Collections.Generic;
using System.IO;
using System.Linq;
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
            d.skeleton = new SkeletonBone[0];     // selalu dihitung ulang dari berkas, supaya semua tokoh menghadap arah yang sama
            d.upperArmTwist = d.lowerArmTwist = d.upperLegTwist = d.lowerLegTwist = 0.5f;
            d.armStretch = d.legStretch = 0.05f;
            d.feetSpacing = 0f;
            d.hasTranslationDoF = false;
            imp.humanDescription = d;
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
                k.loopTime = k.name.Contains("_Loop");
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
