//----------------------------------------------------------------------------------------------------------------------
// lilToonExMain - custom_insert.hlsl
// Inserted after lilToon's common includes, so lilToon functions and the pass defines are available here.
//----------------------------------------------------------------------------------------------------------------------

// Layers are only applied in the main forward passes of the normal / multi shaders.
// Outline, fur, gem, lite and the shadow/depth passes are left untouched.
#if (defined(LIL_PASS_FORWARD) || defined(LIL_PASS_FORWARDADD)) && !defined(LIL_OUTLINE) && !defined(LIL_FUR) && !defined(LIL_GEM) && !defined(LIL_LITE) && !defined(LIL_FAKESHADOW)
    #define LTE_ENABLED
#endif

#if defined(LTE_ENABLED)
    // Shared sampler for decals (clamped so the edges of a decal never bleed from the opposite side).
    // Using inline samplers keeps the sampler count constant no matter how many layers exist.
    SAMPLER(lte_sampler_trilinear_clamp_aniso8);

    //------------------------------------------------------------------------------------------------------------------
    // One layer, before lighting. Mirrors lilGetMain2nd() (without dissolve / AudioLink / alpha mode).
    // Returns the layer color (alpha = coverage) so the unlit part can be blended after lighting.
    float4 lteGetLayer(
        inout lilFragData fd,
        lilBool useTex,
        float4  color,
        TEXTURE2D(tex),
        float4  tex_ST,
        float4  tex_SR,
        float   angle,
        uint    uvMode,
        uint    cullMode,
        lilBool isDecal,
        lilBool isLeftOnly,
        lilBool isRightOnly,
        lilBool shouldCopy,
        lilBool shouldFlipMirror,
        lilBool shouldFlipCopy,
        lilBool isMSDF,
        float4  decalAnimation,
        float4  decalSubParam,
        TEXTURE2D(blendMask),
        uint    blendMode,
        float   enableLighting,
        float4  distanceFade)
    {
        if(!useTex) return 0.0;

        float2 uv = fd.uv0;
        if(uvMode == 1) uv = fd.uv1;
        if(uvMode == 2) uv = fd.uv2;
        if(uvMode == 3) uv = fd.uv3;
        if(uvMode == 4) uv = fd.uvMat;

        // Same UV math as lilGetSubTex() with LIL_FEATURE_DECAL, independent of lilToon's feature stripping
        float4 uv_SR2 = float4(tex_SR.xy, angle, tex_SR.w);
        float2 uvDecal = lilCalcDecalUV(uv, tex_ST, uv_SR2, isLeftOnly, isRightOnly, shouldCopy, shouldFlipMirror, shouldFlipCopy, fd.isRightHand);
        float2 uvSamp = uvDecal;
        if(isDecal && decalAnimation.x * decalAnimation.y > 1.0) uvSamp = lilCalcAtlasAnimation(uvDecal, decalAnimation, decalSubParam);

        float4 texCol;
        if(isDecal) texCol = LIL_SAMPLE_2D(tex, lte_sampler_trilinear_clamp_aniso8, uvSamp);
        else        texCol = LIL_SAMPLE_2D(tex, lil_sampler_trilinear_repeat, uvSamp);
        if(isMSDF)  texCol = float4(1.0, 1.0, 1.0, lilMSDF(texCol.rgb));
        if(isDecal) texCol.a *= lilIsIn0to1(uvDecal, saturate(fd.nv - 0.05));

        float4 col = color * texCol;
        col.a *= LIL_SAMPLE_2D(blendMask, sampler_MainTex, fd.uvMain).r;
        col.a = lerp(col.a, col.a * saturate((fd.depth - distanceFade.x) / (distanceFade.y - distanceFade.x)), distanceFade.z);
        if(cullMode == 1 && fd.facing > 0 || cullMode == 2 && fd.facing < 0) col.a = 0.0;

        fd.col.rgb = lilBlendColor(fd.col.rgb, col.rgb, col.a * enableLighting, blendMode);
        return col;
    }

    //------------------------------------------------------------------------------------------------------------------
    // One layer, after lighting: the "unlit" part (1 - Enable Lighting), same as lilToon does for Main 2nd / 3rd.
    void lteApplyLayerUnlit(inout lilFragData fd, float4 col, uint blendMode, float enableLighting)
    {
        float unlitA = col.a - col.a * enableLighting;
        #if defined(LIL_PASS_FORWARDADD)
            fd.col.rgb = lerp(fd.col.rgb, 0.0, unlitA);
        #else
            fd.col.rgb = lilBlendColor(fd.col.rgb, col.rgb, unlitA, blendMode);
        #endif
    }

    #define LTE_PRE  LTE_GENERATED_PRE
    #define LTE_POST LTE_GENERATED_POST
#else
    #define LTE_PRE
    #define LTE_POST
#endif
