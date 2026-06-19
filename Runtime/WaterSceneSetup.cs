using UnityEngine;
using Water;

/// <summary>
/// Automatic Water Setup for waterforir.unity Scene
/// Attach this to any GameObject in the scene to automatically configure the water plane
/// </summary>
[ExecuteInEditMode]
public class WaterSceneSetup : MonoBehaviour
{
    [Header("Scene Configuration")]
    [SerializeField] private bool setupOnStart = true;
    [SerializeField] private string waterPlaneObjectName = "Plane";
    [SerializeField] private WaterPresets.WaterPreset selectedPreset;
    
    [Header("Advanced Setup")]
    [SerializeField] private bool useAdvancedShader = false;
    [SerializeField] private bool enableCaustics = true;
    [SerializeField] private bool generateProceduralTextures = true;
    
    private bool hasSetup = false;
    
    private void OnEnable()
    {
        if (Application.isEditor && !Application.isPlaying && setupOnStart && !hasSetup)
        {
            AutoSetupWater();
        }
    }
    
    private void Start()
    {
        if (Application.isPlaying && setupOnStart && !hasSetup)
        {
            AutoSetupWater();
        }
    }
    
    [ContextMenu("Auto Setup Water")]
    public void AutoSetupWater()
    {
        if (hasSetup)
            return;
        
        // Find the water plane
        GameObject waterPlane = GameObject.Find(waterPlaneObjectName);
        if (waterPlane == null)
        {
            Debug.LogError($"Water plane '{waterPlaneObjectName}' not found in scene!");
            return;
        }
        
        // Setup water components
        SetupWaterPlane(waterPlane);
        hasSetup = true;
    }
    
    private void SetupWaterPlane(GameObject waterPlane)
    {
        Renderer renderer = waterPlane.GetComponent<Renderer>();
        if (renderer == null)
        {
            Debug.LogError($"Water plane '{waterPlane.name}' has no Renderer component!");
            return;
        }
        
        // Select appropriate shader
        string shaderName = useAdvancedShader ? "Custom/Water/Realistic Water Advanced" : "Custom/Water/Realistic Water";
        Shader waterShader = Shader.Find(shaderName);
        
        // Fallback to simple shader if main shader not found
        if (waterShader == null)
        {
            waterShader = Shader.Find("Custom/Water/Simple Water");
        }
        
        if (waterShader == null)
        {
            Debug.LogError($"Water shaders not found! Make sure shader files are in Assets/Shaders/");
            return;
        }
        
        // Create material
        Material waterMaterial = new Material(waterShader);
        renderer.material = waterMaterial;
        
        // Add procedural texture generator
        if (generateProceduralTextures)
        {
            WaveTextureGenerator textureGen = waterPlane.GetComponent<WaveTextureGenerator>();
            if (textureGen == null)
            {
                textureGen = waterPlane.AddComponent<WaveTextureGenerator>();
            }
            textureGen.GenerateWaveTextures();
        }
        
        // Add surface manager
        WaterSurfaceManager surfaceManager = waterPlane.GetComponent<WaterSurfaceManager>();
        if (surfaceManager == null)
        {
            surfaceManager = waterPlane.AddComponent<WaterSurfaceManager>();
        }
        
        // Apply preset settings
        WaterPresets.WaterPreset preset = selectedPreset ?? WaterPresets.OceanWater;
        WaterPresets.ApplyPreset(surfaceManager, preset);
        
        // Configure caustics if using advanced shader
        if (useAdvancedShader && enableCaustics)
        {
            waterMaterial.SetFloat("_CausticIntensity", 0.3f);
            waterMaterial.SetFloat("_CausticScale", 2.0f);
            waterMaterial.SetFloat("_CausticSpeed", 1.0f);
        }
        
        Debug.Log($"Water setup complete on '{waterPlane.name}' with preset: {preset.name}", waterPlane);
    }
    
    [ContextMenu("Apply Ocean Preset")]
    public void ApplyOceanPreset()
    {
        ApplyPresetToWater(WaterPresets.OceanWater);
    }
    
    [ContextMenu("Apply Calm Preset")]
    public void ApplyCalmPreset()
    {
        ApplyPresetToWater(WaterPresets.CalmWater);
    }
    
    [ContextMenu("Apply Swamp Preset")]
    public void ApplySwampPreset()
    {
        ApplyPresetToWater(WaterPresets.SwampWater);
    }
    
    [ContextMenu("Apply River Preset")]
    public void ApplyRiverPreset()
    {
        ApplyPresetToWater(WaterPresets.RiverWater);
    }
    
    private void ApplyPresetToWater(WaterPresets.WaterPreset preset)
    {
        GameObject waterPlane = GameObject.Find(waterPlaneObjectName);
        if (waterPlane == null)
        {
            Debug.LogError($"Water plane '{waterPlaneObjectName}' not found!");
            return;
        }
        
        WaterSurfaceManager manager = waterPlane.GetComponent<WaterSurfaceManager>();
        if (manager == null)
        {
            Debug.LogError("WaterSurfaceManager not found on water plane!");
            return;
        }
        
        WaterPresets.ApplyPreset(manager, preset);
        Debug.Log($"Applied {preset.name} preset to water", waterPlane);
    }
}
