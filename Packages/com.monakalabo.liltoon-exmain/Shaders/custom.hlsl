//----------------------------------------------------------------------------------------------------------------------
// lilToonExMain - custom.hlsl
// Adds "Main Color 4th" and later layers on top of lilToon's Main Color 2nd / 3rd.
// The per-layer declarations live in lte_generated.hlsl (regenerate with Tools > MonakaLabo > lilToonExMain Layer Generator).
//----------------------------------------------------------------------------------------------------------------------

#include "lte_generated.hlsl"

// Custom variables / textures (see lte_generated.hlsl)
#define LIL_CUSTOM_PROPERTIES   LTE_PROPERTIES
#define LIL_CUSTOM_TEXTURES     LTE_TEXTURES

// Inserting processes into the pixel shader.
// LTE_PRE / LTE_POST are defined in custom_insert.hlsl, where the current pass is known.
//   BEFORE_ALPHAMASK : runs right after Main Color 3rd (before lighting)
//   BEFORE_RIMSHADE  : runs right after lighting (for the "Enable Lighting" < 1 part)
#define BEFORE_ALPHAMASK        LTE_PRE
#define BEFORE_RIMSHADE         LTE_POST
