using UnityEngine;

namespace Water
{
    /// <summary>
    /// Water Setup Helper - Automatically configures water materials and textures
    /// Attach this to any water object to set it up with the realistic water shader
    /// </summary>
    [ExecuteInEditMode]
    public class WaterSetupHelper : MonoBehaviour
    {
        [SerializeField] private bool autoSetupOnStart = true;
        [SerializeField] private bool useProceduralTextures = true;
        
        private void OnEnable()
        {
            if (autoSetupOnStart && !Application.isPlaying)
            {
                SetupWater();
            }
        }
        
        private void Start()
        {
            if (autoSetupOnStart && Application.isPlaying)
            {
                SetupWater();
            }
        }
        
        public void SetupWater()
        {
            // Get or create renderer
            Renderer renderer = GetComponent<Renderer>();
            if (renderer == null)
            {
                Debug.LogError("WaterSetupHelper requires a Renderer component!");
                return;
            }
            
            // Create new material with water shader
            Shader waterShader = Shader.Find("Custom/Water/Realistic Water");
            
            // Fallback to simple shader if main shader not found
            if (waterShader == null)
            {
                waterShader = Shader.Find("Custom/Water/Simple Water");
            }
            
            if (waterShader == null)
            {
                Debug.LogError("Water shaders not found! Make sure shader files are in Assets/Shaders/");
                return;
            }
            
            Material waterMaterial = new Material(waterShader);
            // Assign via sharedMaterial in edit mode so we don't leak instanced materials into the scene.
            if (Application.isPlaying)
                renderer.material = waterMaterial;
            else
                renderer.sharedMaterial = waterMaterial;
            
            // Setup procedural textures
            if (useProceduralTextures)
            {
                WaveTextureGenerator textureGen = GetComponent<WaveTextureGenerator>();
                if (textureGen == null)
                {
                    textureGen = gameObject.AddComponent<WaveTextureGenerator>();
                }
                textureGen.GenerateWaveTextures();
            }
            
            // Add water surface manager for easy tweaking
            WaterSurfaceManager surfaceManager = GetComponent<WaterSurfaceManager>();
            if (surfaceManager == null)
            {
                surfaceManager = gameObject.AddComponent<WaterSurfaceManager>();
            }
            
            Debug.Log("Water setup complete! Material assigned and scripts configured.", this);
        }
        
        [ContextMenu("Setup Water Shader")]
        public void SetupWaterMenu()
        {
            SetupWater();
        }
    }
}
