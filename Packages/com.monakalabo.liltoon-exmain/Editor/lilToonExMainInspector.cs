#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace lilToon
{
    public class lilToonExMainInspector : lilToonInspector
    {
        private const string shaderName = "lilToonExMain";

        private class Layer
        {
            public string ordinal;
            public MaterialProperty use, color, tex, angle, scrollRotate, uvMode, cull;
            public MaterialProperty decalAnimation, decalSubParam, isDecal, isLeftOnly, isRightOnly;
            public MaterialProperty shouldCopy, shouldFlipMirror, shouldFlipCopy, isMSDF;
            public MaterialProperty blendMask, blendMode, enableLighting, distanceFade;
        }

        private readonly List<Layer> layers = new List<Layer>();
        private static bool isShowLayers = true;

        public override void OnGUI(MaterialEditor materialEditor, MaterialProperty[] props)
        {
            base.OnGUI(materialEditor, props);
            // lilToon removes every keyword from non-multi materials after each change, so restore ours afterwards
            foreach(var t in materialEditor.targets)
            {
                if(t is Material m) SyncKeywords(m);
            }
        }

        /// <summary>
        /// Enables LTE_LAYER_xxx only for layers whose toggle is on. Disabled layers are compiled out,
        /// so they cost no texture slots (D3D11 allows 64 textures per shader and lilToon already uses many).
        /// Note: animating _UseMainXXTex from off to on does not work; animate the color alpha instead.
        /// </summary>
        public static void SyncKeywords(Material material)
        {
            if(material == null || material.shader == null) return;
            var shader = material.shader;
            bool changed = false;
            for(int n = lilToonExMainLayerGenerator.FirstLayer; ; n++)
            {
                string o = lilToonExMainLayerGenerator.Ordinal(n);
                string prop = "_UseMain" + o + "Tex";
                if(!material.HasProperty(prop)) break;
                var keyword = new UnityEngine.Rendering.LocalKeyword(shader, lilToonExMainLayerGenerator.KeywordName(o));
                if(!keyword.isValid) continue;
                bool on = material.GetFloat(prop) != 0.0f;
                if(material.IsKeywordEnabled(keyword) != on)
                {
                    material.SetKeyword(keyword, on);
                    changed = true;
                }
            }
            if(changed) EditorUtility.SetDirty(material);
        }

        protected override void LoadCustomProperties(MaterialProperty[] props, Material material)
        {
            isCustomShader = true;
            ReplaceToCustomShaders();
            isShowRenderMode = !material.shader.name.Contains("Optional");

            // Find every generated layer (Main 4th, 5th, ...) until one is missing
            layers.Clear();
            for(int n = lilToonExMainLayerGenerator.FirstLayer; ; n++)
            {
                string o = lilToonExMainLayerGenerator.Ordinal(n);
                var use = FindProperty("_UseMain" + o + "Tex", props, false);
                if(use == null) break;
                layers.Add(new Layer
                {
                    ordinal          = o,
                    use              = use,
                    color            = FindProperty("_Color" + o, props),
                    tex              = FindProperty("_Main" + o + "Tex", props),
                    angle            = FindProperty("_Main" + o + "TexAngle", props),
                    scrollRotate     = FindProperty("_Main" + o + "Tex_ScrollRotate", props),
                    uvMode           = FindProperty("_Main" + o + "Tex_UVMode", props),
                    cull             = FindProperty("_Main" + o + "Tex_Cull", props),
                    decalAnimation   = FindProperty("_Main" + o + "TexDecalAnimation", props),
                    decalSubParam    = FindProperty("_Main" + o + "TexDecalSubParam", props),
                    isDecal          = FindProperty("_Main" + o + "TexIsDecal", props),
                    isLeftOnly       = FindProperty("_Main" + o + "TexIsLeftOnly", props),
                    isRightOnly      = FindProperty("_Main" + o + "TexIsRightOnly", props),
                    shouldCopy       = FindProperty("_Main" + o + "TexShouldCopy", props),
                    shouldFlipMirror = FindProperty("_Main" + o + "TexShouldFlipMirror", props),
                    shouldFlipCopy   = FindProperty("_Main" + o + "TexShouldFlipCopy", props),
                    isMSDF           = FindProperty("_Main" + o + "TexIsMSDF", props),
                    blendMask        = FindProperty("_Main" + o + "BlendMask", props),
                    blendMode        = FindProperty("_Main" + o + "TexBlendMode", props),
                    enableLighting   = FindProperty("_Main" + o + "EnableLighting", props),
                    distanceFade     = FindProperty("_Main" + o + "DistanceFade", props),
                });
            }
            SyncKeywords(material);
        }

        protected override void DrawCustomProperties(Material material)
        {
            if(layers.Count == 0) return;

            string title = "Main Color " + layers[0].ordinal + " - " + layers[layers.Count - 1].ordinal + " (lilToonExMain)";
            isShowLayers = Foldout(title, title, isShowLayers);
            if(!isShowLayers) return;

            foreach(var l in layers) DrawLayer(l);
        }

        private void DrawLayer(Layer l)
        {
            // Same layout as lilToon's Main Color 2nd block
            EditorGUILayout.BeginVertical(boxOuter);
            lilEditorGUI.LocalizedProperty(m_MaterialEditor, l.use, false);
            if(l.use.floatValue == 1)
            {
                EditorGUILayout.BeginVertical(boxInnerHalf);
                lilEditorGUI.LocalizedPropertyTexture(m_MaterialEditor, colorRGBAContent, l.tex, l.color);
                EditorGUI.indentLevel += 2;
                lilEditorGUI.LocalizedPropertyAlpha(l.color);
                lilEditorGUI.LocalizedProperty(m_MaterialEditor, l.isMSDF);
                lilEditorGUI.LocalizedProperty(m_MaterialEditor, l.cull);
                EditorGUI.indentLevel -= 2;
                lilEditorGUI.LocalizedProperty(m_MaterialEditor, l.enableLighting);
                lilEditorGUI.LocalizedProperty(m_MaterialEditor, l.blendMode);
                lilEditorGUI.DrawLine();
                lilEditorGUI.UV4Decal(m_MaterialEditor, l.isDecal, l.isLeftOnly, l.isRightOnly, l.shouldCopy, l.shouldFlipMirror, l.shouldFlipCopy, l.tex, l.scrollRotate, l.angle, l.decalAnimation, l.decalSubParam, l.uvMode);
                lilEditorGUI.DrawLine();
                lilEditorGUI.LocalizedPropertyTexture(m_MaterialEditor, maskBlendContent, l.blendMask);
                EditorGUILayout.LabelField(GetLoc("sDistanceFade"));
                EditorGUI.indentLevel++;
                lilEditorGUI.LocalizedProperty(m_MaterialEditor, l.distanceFade);
                EditorGUI.indentLevel--;
                EditorGUILayout.EndVertical();
            }
            EditorGUILayout.EndVertical();
        }

        protected override void ReplaceToCustomShaders()
        {
            lts         = Shader.Find(shaderName + "/lilToon");
            ltsc        = Shader.Find("Hidden/" + shaderName + "/Cutout");
            ltst        = Shader.Find("Hidden/" + shaderName + "/Transparent");
            ltsot       = Shader.Find("Hidden/" + shaderName + "/OnePassTransparent");
            ltstt       = Shader.Find("Hidden/" + shaderName + "/TwoPassTransparent");

            ltso        = Shader.Find("Hidden/" + shaderName + "/OpaqueOutline");
            ltsco       = Shader.Find("Hidden/" + shaderName + "/CutoutOutline");
            ltsto       = Shader.Find("Hidden/" + shaderName + "/TransparentOutline");
            ltsoto      = Shader.Find("Hidden/" + shaderName + "/OnePassTransparentOutline");
            ltstto      = Shader.Find("Hidden/" + shaderName + "/TwoPassTransparentOutline");

            ltsoo       = Shader.Find(shaderName + "/[Optional] OutlineOnly/Opaque");
            ltscoo      = Shader.Find(shaderName + "/[Optional] OutlineOnly/Cutout");
            ltstoo      = Shader.Find(shaderName + "/[Optional] OutlineOnly/Transparent");

            ltstess     = Shader.Find("Hidden/" + shaderName + "/Tessellation/Opaque");
            ltstessc    = Shader.Find("Hidden/" + shaderName + "/Tessellation/Cutout");
            ltstesst    = Shader.Find("Hidden/" + shaderName + "/Tessellation/Transparent");
            ltstessot   = Shader.Find("Hidden/" + shaderName + "/Tessellation/OnePassTransparent");
            ltstesstt   = Shader.Find("Hidden/" + shaderName + "/Tessellation/TwoPassTransparent");

            ltstesso    = Shader.Find("Hidden/" + shaderName + "/Tessellation/OpaqueOutline");
            ltstessco   = Shader.Find("Hidden/" + shaderName + "/Tessellation/CutoutOutline");
            ltstessto   = Shader.Find("Hidden/" + shaderName + "/Tessellation/TransparentOutline");
            ltstessoto  = Shader.Find("Hidden/" + shaderName + "/Tessellation/OnePassTransparentOutline");
            ltstesstto  = Shader.Find("Hidden/" + shaderName + "/Tessellation/TwoPassTransparentOutline");

            ltsl        = Shader.Find(shaderName + "/lilToonLite");
            ltslc       = Shader.Find("Hidden/" + shaderName + "/Lite/Cutout");
            ltslt       = Shader.Find("Hidden/" + shaderName + "/Lite/Transparent");
            ltslot      = Shader.Find("Hidden/" + shaderName + "/Lite/OnePassTransparent");
            ltsltt      = Shader.Find("Hidden/" + shaderName + "/Lite/TwoPassTransparent");

            ltslo       = Shader.Find("Hidden/" + shaderName + "/Lite/OpaqueOutline");
            ltslco      = Shader.Find("Hidden/" + shaderName + "/Lite/CutoutOutline");
            ltslto      = Shader.Find("Hidden/" + shaderName + "/Lite/TransparentOutline");
            ltsloto     = Shader.Find("Hidden/" + shaderName + "/Lite/OnePassTransparentOutline");
            ltsltto     = Shader.Find("Hidden/" + shaderName + "/Lite/TwoPassTransparentOutline");

            ltsref      = Shader.Find("Hidden/" + shaderName + "/Refraction");
            ltsrefb     = Shader.Find("Hidden/" + shaderName + "/RefractionBlur");
            ltsfur      = Shader.Find("Hidden/" + shaderName + "/Fur");
            ltsfurc     = Shader.Find("Hidden/" + shaderName + "/FurCutout");
            ltsfurtwo   = Shader.Find("Hidden/" + shaderName + "/FurTwoPass");
            ltsfuro     = Shader.Find(shaderName + "/[Optional] FurOnly/Transparent");
            ltsfuroc    = Shader.Find(shaderName + "/[Optional] FurOnly/Cutout");
            ltsfurotwo  = Shader.Find(shaderName + "/[Optional] FurOnly/TwoPass");
            ltsgem      = Shader.Find("Hidden/" + shaderName + "/Gem");
            ltsfs       = Shader.Find(shaderName + "/[Optional] FakeShadow");

            ltsover     = Shader.Find(shaderName + "/[Optional] Overlay");
            ltsoover    = Shader.Find(shaderName + "/[Optional] OverlayOnePass");
            ltslover    = Shader.Find(shaderName + "/[Optional] LiteOverlay");
            ltsloover   = Shader.Find(shaderName + "/[Optional] LiteOverlayOnePass");

            ltsm        = Shader.Find(shaderName + "/lilToonMulti");
            ltsmo       = Shader.Find("Hidden/" + shaderName + "/MultiOutline");
            ltsmref     = Shader.Find("Hidden/" + shaderName + "/MultiRefraction");
            ltsmfur     = Shader.Find("Hidden/" + shaderName + "/MultiFur");
            ltsmgem     = Shader.Find("Hidden/" + shaderName + "/MultiGem");
        }

        [MenuItem("Assets/lilToonExMain/Convert material to lilToonExMain", false, 1100)]
        private static void ConvertMaterialMenu()
        {
            var inspector = new lilToonExMainInspector();
            foreach(var obj in Selection.objects)
            {
                if(obj is Material m)
                {
                    inspector.ConvertMaterialToCustomShader(m);
                    SyncKeywords(m);
                }
            }
        }

        [MenuItem("Assets/lilToonExMain/Convert material to lilToonExMain", true)]
        private static bool ConvertMaterialMenuValidate()
        {
            foreach(var obj in Selection.objects) if(obj is Material) return true;
            return false;
        }
    }
}
#endif
