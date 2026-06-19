# Water Shader System - Complete Implementation Guide

## 🎯 Quick Start (2 Minutes)

### Method 1: Automatic Setup (Recommended)

1. **Open the waterforir.unity scene**
2. **Create an empty GameObject** in the scene (Ctrl+Shift+N or GameObject > Create Empty)
3. **Add component: WaterSceneSetup** (Search "WaterSceneSetup" in Add Component)
4. **In Inspector, click: "Auto Setup Water"**
5. **Done!** The water plane now has the realistic water shader applied

### Method 2: Manual Setup

1. **Select the Plane object** (the water) in the scene
2. **Add Component → Water → WaterSetupHelper**
3. **Inspector → WaterSetupHelper → Click "Setup Water Shader" button**
4. **Done!**

---

## 📋 Files Structure

```
Assets/
├── Shaders/
│   ├── Water.shader                    # Standard water shader (recommended)
│   └── Water_Advanced.shader            # Advanced with caustics
│
├── Scripts/
│   └── Water/
│       ├── WaveTextureGenerator.cs      # Generates procedural textures
│       ├── WaterSurfaceManager.cs       # Main property manager
│       ├── WaterSetupHelper.cs          # One-click setup
│       ├── WaterSceneSetup.cs           # Scene auto-setup
│       ├── WaterPresets.cs              # Preset configurations
│       ├── Editor/
│       │   └── WaterShaderEditor.cs     # Editor utilities
│       └── README.md                    # Detailed documentation
│
└── Materials/
    └── (Auto-generated materials)
```

---

## 🎨 Water Types & Presets

The system includes 6 pre-configured water presets:

### 🌊 **Ocean Water**
- Realistic ocean appearance
- Moderate wave motion (Speed: 1.5)
- Good visibility underwater
- **Best for**: Seascapes, beach scenes, island environments

### 🏞️ **Calm Water**
- Peaceful, mirror-like surface
- Minimal wave motion (Speed: 0.3)
- Very clear underwater visibility
- **Best for**: Lakes, ponds, reflection effects

### 🌿 **Swamp Water**
- Murky, dark water
- Minimal waves
- Heavy fog (Density: 0.9)
- **Best for**: Horror scenes, dark forests, dungeons

### 🏞️ **River Water**
- Fast-flowing appearance
- Strong directional waves
- Moderate visibility
- **Best for**: Rivers, streams, flowing water

### 🏝️ **Tropical Water**
- Clear, bright turquoise
- Light wave motion
- Excellent underwater visibility
- **Best for**: Tropical islands, paradise scenes

### 🏔️ **Underground Lake**
- Dark, cold appearance
- Subtle waves
- Heavy fog
- **Best for**: Caves, underground areas, mines

---

## 🎮 Shader Features Explained

### Wave Animation
The shader uses **Gerstner waves** for realistic water simulation:
- **Primary Wave**: Main water direction and size
- **Secondary Wave**: Adds complexity and natural detail
- **Amplitude**: Controls wave height
- **Frequency**: Controls wave density
- **Speed**: Controls animation speed

### Fresnel Effect
Makes water surface reflective based on viewing angle:
- Looking down → Transparent (see through)
- Looking at angle → Reflective
- **Fresnel Power**: Controls reflection angle range
- **Fresnel Strength**: Controls reflection intensity

### Normal Mapping
Creates surface texture detail from procedural generator:
- Auto-generated using Perlin noise
- Updates in real-time
- Configurable resolution and scale

### Foam
White foam appears on wave peaks:
- Procedurally animated
- Based on wave height
- Customizable intensity

### Caustics (Advanced Shader Only)
Animated light patterns underwater:
- Realistic underwater light effect
- Configurable intensity and scale
- Great for deep underwater scenes

### Fog System
Underwater fog effect:
- **Fog Density**: Overall thickness
- **Underwater Fog Density**: How much fog is visible
- Creates depth and atmosphere

---

## 🎛️ Customization Guide

### For Calm Ponds:
```
WaveAmplitude: 0.1
WaveFrequency: 0.5
WaveSpeed: 0.2
FogDensity: 0.1
Smoothness: 0.95
```

### For Rough Ocean:
```
WaveAmplitude: 0.6
WaveFrequency: 2.0
WaveSpeed: 2.5
FogDensity: 0.2
FoamIntensity: 0.6
```

### For Dark Underground Lake:
```
ShallowColor: (0.2, 0.25, 0.3)
DeepColor: (0.05, 0.08, 0.1)
FogDensity: 0.8
UnderWaterFogDensity: 0.9
Smoothness: 0.3
```

### For Tropical Waters:
```
ShallowColor: (0.0, 0.8, 0.7)
DeepColor: (0.0, 0.4, 0.6)
FogDensity: 0.05
UnderWaterFogDensity: 0.15
Metallic: 0.4
```

---

## 💻 Code Examples

### Apply Preset at Runtime
```csharp
using Water;

// Get the water plane
GameObject waterPlane = GameObject.Find("Plane");
WaterSurfaceManager manager = waterPlane.GetComponent<WaterSurfaceManager>();

// Apply Ocean preset
WaterPresets.ApplyPreset(manager, WaterPresets.OceanWater);
```

### Customize Water Properties at Runtime
```csharp
using Water;

WaterSurfaceManager manager = waterPlane.GetComponent<WaterSurfaceManager>();

// Set wave properties
manager.SetWaveProperties(
    amplitude: 0.4f,
    frequency: 1.5f,
    speed: 1.2f
);

// Set colors
manager.SetWaterColors(
    shallow: new Color(0f, 0.7f, 0.8f),
    deep: new Color(0f, 0.2f, 0.5f),
    fog: new Color(0.1f, 0.4f, 0.6f)
);

// Update material
manager.UpdateMaterialProperties();
```

### Create Animated Water Transition
```csharp
using Water;
using System.Collections;

public IEnumerator TransitionWater(GameObject water, WaterPresets.WaterPreset targetPreset, float duration)
{
    WaterSurfaceManager manager = water.GetComponent<WaterSurfaceManager>();
    float elapsed = 0f;
    
    while (elapsed < duration)
    {
        elapsed += Time.deltaTime;
        float t = elapsed / duration;
        
        // Smoothly transition to new preset
        WaterPresets.ApplyPreset(manager, targetPreset);
        
        yield return null;
    }
}

// Usage
StartCoroutine(TransitionWater(waterPlane, WaterPresets.StormWater, 2f));
```

---

## 🚀 Performance Optimization

### For Mobile/VR
1. **Reduce Texture Resolution**:
   - Set `textureResolution` to 256 in WaveTextureGenerator

2. **Simplify Waves**:
   - Disable secondary wave (set amplitude to 0)
   - Reduce frequency and speed

3. **Use Standard Shader**:
   - Use `Water.shader` instead of `Water_Advanced.shader`
   - Disable caustics

4. **Optimize Fog**:
   - Reduce fog density values
   - Use simpler fog falloff

### Optimization Settings
```csharp
// Low quality (Mobile VR)
waveAmplitude = 0.15f;
waveFrequency = 0.5f;
fogDensity = 0.15f;
normalScale = 0.5f;

// Medium quality (PC VR)
waveAmplitude = 0.3f;
waveFrequency = 1.0f;
fogDensity = 0.3f;
normalScale = 1.0f;

// High quality (Desktop)
waveAmplitude = 0.5f;
waveFrequency = 2.0f;
fogDensity = 0.5f;
normalScale = 1.5f;
causticIntensity = 0.3f;
```

---

## 🎬 VR-Specific Setup

### For Meta Quest 2/3:
```
WaveAmplitude: 0.2
WaveFrequency: 0.8
WaveSpeed: 0.8
FogDensity: 0.2
TextureResolution: 256
```

### For Valve Index/HTC Vive:
```
WaveAmplitude: 0.35
WaveFrequency: 1.2
WaveSpeed: 1.2
FogDensity: 0.35
TextureResolution: 512
Enable: Caustics (Advanced shader)
```

### For PC High-End:
```
WaveAmplitude: 0.5
WaveFrequency: 2.0
WaveSpeed: 1.5
FogDensity: 0.5
TextureResolution: 1024
Enable: Caustics and all effects
```

---

## 🔧 Troubleshooting

### Water appears black/invisible
**Solutions**:
- Check console for shader compilation errors
- Verify material is assigned: Select water plane → Inspector → Materials
- Ensure URP is installed (Window → TextMesh Pro → Import TMP Essentials)
- Restart Unity

### Waves not animating
**Solutions**:
- Increase `_WaveSpeed` value
- Check if object scale is 0
- Verify Time.deltaTime is working (scene is playing)

### Water looks flat/no detail
**Solutions**:
- Increase `_NormalScale` (try 1.5-2.0)
- Generate new textures (Inspector → WaveTextureGenerator → Generate)
- Enable procedural textures in WaterSceneSetup

### Performance is slow
**Solutions**:
- Reduce texture resolution in WaveTextureGenerator
- Disable secondary wave (set `_WaveAmplitude2` to 0)
- Use standard Water shader instead of Advanced
- Reduce mesh complexity if using custom water mesh

### Shader errors in console
**Solutions**:
- Verify shader files are in Assets/Shaders/
- Check that URP package is properly installed
- Regenerate Visual Studio project (File → Preferences → External Tools)

---

## 📚 Advanced Topics

### Creating Custom Water Presets
```csharp
public static WaterPresets.WaterPreset MyCustomWater => new WaterPresets.WaterPreset
{
    name = "Custom Water",
    shallowColor = new Color(0.2f, 0.6f, 0.7f),
    deepColor = new Color(0f, 0.3f, 0.5f),
    fogColor = new Color(0.1f, 0.35f, 0.5f),
    waveAmplitude = 0.3f,
    waveFrequency = 1.2f,
    waveSpeed = 1.0f,
    fogDensity = 0.25f,
    underWaterFogDensity = 0.4f,
    foamIntensity = 0.3f,
    smoothness = 0.8f
};
```

### Modifying Shader Directly
1. Open `Assets/Shaders/Water.shader`
2. Edit properties and code
3. Save and recompile (automatic in Unity)
4. Changes apply to all materials using the shader

### Creating Water for Different Environments
- **Indoor pools**: Use calm preset, bright colors
- **Swamps**: Use murky preset, brownish tint
- **Space/alien**: Modify colors to unnatural hues
- **Lava**: Use orange/red colors, high fog

---

## 🎓 Learning Resources

- **Shader Basics**: Look at comments in Water.shader
- **Wave Physics**: Study Gerstner wave implementation in shader
- **Normal Mapping**: See WaveTextureGenerator.cs for procedural generation
- **Fresnel Effect**: Research view-angle based reflections

---

## 📞 Quick Reference

| Task | How To |
|------|--------|
| Setup water | Add WaterSceneSetup, click "Auto Setup Water" |
| Change preset | Use context menu on WaterSceneSetup |
| Adjust appearance | Select water plane → WaterSurfaceManager in Inspector |
| Create new preset | Edit WaterPresets.cs or create custom class |
| Optimize for VR | Reduce texture resolution, simplify waves |
| Enable caustics | Use Water_Advanced shader |
| Reset to defaults | WaterSurfaceManager → ResetToDefaults() |

---

## Version Info
- **Created**: 2026
- **Shader Model**: 4.5+
- **Pipeline**: Universal Render Pipeline (URP)
- **Supported Platforms**: PC, Mobile, VR (Quest, Vive, Index)

---

**Ready to use! Start with Method 1 (Automatic Setup) for best results.**
