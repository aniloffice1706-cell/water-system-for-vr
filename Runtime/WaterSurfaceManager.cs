using UnityEngine;

namespace Water
{
    /// <summary>
    /// Water Surface Manager - Handles all water shader properties and animations
    /// Provides an easy-to-use interface for tweaking water appearance in real-time
    /// </summary>
    [RequireComponent(typeof(Renderer))]
    [ExecuteInEditMode]
    public class WaterSurfaceManager : MonoBehaviour
    {
        [Header("Water Colors")]
        [SerializeField] private Color shallowColor = new Color(0f, 0.7f, 0.8f, 0.8f);
        [SerializeField] private Color deepColor = new Color(0f, 0.2f, 0.5f, 1f);
        [SerializeField] private Color fogColor = new Color(0.1f, 0.4f, 0.6f, 1f);
        [SerializeField] private Color surfaceColor = new Color(0.5f, 0.8f, 1f, 0.6f);
        
        [Header("Surface Properties")]
        [SerializeField] private float normalScale = 1f;
        [SerializeField] private float smoothness = 0.92f;
        [SerializeField] private float metallic = 0f;

        // Calm, "normal" indoor/apartment water defaults: gentle ripples, slow motion, no foam.
        [Header("Wave Animation")]
        [SerializeField] private float waveAmplitude = 0.04f;
        [SerializeField] private float waveFrequency = 1f;
        [SerializeField] private float waveSpeed = 0.4f;
        [SerializeField] private Vector3 waveDirection = Vector3.right;
        [SerializeField] private float wavelength = 2.5f;
        [SerializeField] private float wavelengthVariation = 0.3f;

        [Header("Secondary Wave")]
        [SerializeField] private float waveAmplitude2 = 0.02f;
        [SerializeField] private float waveFrequency2 = 2.5f;
        [SerializeField] private float waveSpeed2 = 0.3f;
        [SerializeField] private Vector3 waveDirection2 = Vector3.forward;
        [SerializeField] private float wavelength2 = 1.3f;
        
        [Header("Fresnel & Reflection")]
        [SerializeField] private float fresnelPower = 5f;
        [SerializeField] private float fresnelStrength = 0.5f;
        [SerializeField] private float reflectionIntensity = 0.3f;
        
        [Header("Fog & Depth")]
        [Tooltip("Turn the underwater fog tint on or off. Off by default for clean 'normal' water.")]
        [SerializeField] private bool enableFog = false;
        [SerializeField] private float depthDistance = 5f;
        [SerializeField] private float fogDensity = 0.15f;
        [SerializeField] private float fogFalloff = 1f;
        [SerializeField] private float underWaterFogDensity = 0.25f;

        [Header("Foam")]
        [SerializeField] private float foamIntensity = 0f;
        [SerializeField] private float foamDistance = 0.5f;
        [SerializeField] private float foamTiling = 2f;
        
        [Header("Specular")]
        [Tooltip("Turn the bright specular highlight (the 'white circle') on or off. Off by default.")]
        [SerializeField] private bool enableSpecular = false;
        [SerializeField] private Color specularColor = Color.white;
        [SerializeField] private float specularIntensity = 1f;
        [SerializeField] private float specularRange = 32f;
        
        private Material waterMaterial;
        private WaveTextureGenerator textureGenerator;
        
        private void OnEnable()
        {
            GetWaterMaterial();
            textureGenerator = GetComponent<WaveTextureGenerator>();
        }
        
        private void Update()
        {
            UpdateMaterialProperties();
        }
        
        public void GetWaterMaterial()
        {
            Renderer renderer = GetComponent<Renderer>();
            if (renderer != null)
            {
                // Use sharedMaterial in edit mode to avoid leaking material instances into the scene.
                waterMaterial = Application.isPlaying ? renderer.material : renderer.sharedMaterial;
            }
        }
        
        public void UpdateMaterialProperties()
        {
            if (waterMaterial == null)
                return;
            
            // Colors
            waterMaterial.SetColor("_ShallowColor", shallowColor);
            waterMaterial.SetColor("_DeepColor", deepColor);
            waterMaterial.SetColor("_FogColor", fogColor);
            waterMaterial.SetColor("_SurfaceColor", surfaceColor);
            waterMaterial.SetColor("_SpecularColor", specularColor);
            
            // Surface
            waterMaterial.SetFloat("_NormalScale", normalScale);
            waterMaterial.SetFloat("_Smoothness", smoothness);
            waterMaterial.SetFloat("_Metallic", metallic);
            
            // Waves
            waterMaterial.SetFloat("_WaveAmplitude", waveAmplitude);
            waterMaterial.SetFloat("_WaveFrequency", waveFrequency);
            waterMaterial.SetFloat("_WaveSpeed", waveSpeed);
            waterMaterial.SetVector("_WaveDirection", waveDirection.normalized);
            waterMaterial.SetFloat("_Wavelength", wavelength);
            waterMaterial.SetFloat("_WavelengthVariation", wavelengthVariation);
            
            // Secondary Wave
            waterMaterial.SetFloat("_WaveAmplitude2", waveAmplitude2);
            waterMaterial.SetFloat("_WaveFrequency2", waveFrequency2);
            waterMaterial.SetFloat("_WaveSpeed2", waveSpeed2);
            waterMaterial.SetVector("_WaveDirection2", waveDirection2.normalized);
            waterMaterial.SetFloat("_Wavelength2", wavelength2);
            
            // Fresnel
            waterMaterial.SetFloat("_FresnelPower", fresnelPower);
            waterMaterial.SetFloat("_FresnelStrength", fresnelStrength);
            waterMaterial.SetFloat("_ReflectionIntensity", reflectionIntensity);
            
            // Fog & Depth
            waterMaterial.SetFloat("_FogEnabled", enableFog ? 1f : 0f);
            waterMaterial.SetFloat("_DepthDistance", depthDistance);
            waterMaterial.SetFloat("_FogDensity", fogDensity);
            waterMaterial.SetFloat("_FogFalloff", fogFalloff);
            waterMaterial.SetFloat("_UnderWaterFogDensity", underWaterFogDensity);
            
            // Foam
            waterMaterial.SetFloat("_FoamIntensity", foamIntensity);
            waterMaterial.SetFloat("_FoamDistance", foamDistance);
            waterMaterial.SetFloat("_FoamTiling", foamTiling);
            
            // Specular
            waterMaterial.SetFloat("_SpecularEnabled", enableSpecular ? 1f : 0f);
            waterMaterial.SetFloat("_SpecularIntensity", specularIntensity);
            waterMaterial.SetFloat("_SpecularRange", specularRange);
        }
        
        // Public methods for runtime control
        public void SetWaveProperties(float amplitude, float frequency, float speed)
        {
            waveAmplitude = amplitude;
            waveFrequency = frequency;
            waveSpeed = speed;
        }
        
        public void SetWaterColors(Color shallow, Color deep, Color fog)
        {
            shallowColor = shallow;
            deepColor = deep;
            fogColor = fog;
        }
        
        public void SetFogProperties(float density, float falloff, float underwaterDensity)
        {
            fogDensity = density;
            fogFalloff = falloff;
            underWaterFogDensity = underwaterDensity;
        }

        // Toggle the underwater fog tint on or off at runtime.
        public void SetFogEnabled(bool enabled)
        {
            enableFog = enabled;
        }

        [ContextMenu("Toggle Fog")]
        private void ToggleFog()
        {
            enableFog = !enableFog;
        }

        // Toggle the specular highlight (the bright "white circle") on or off at runtime.
        public void SetSpecularEnabled(bool enabled)
        {
            enableSpecular = enabled;
        }

        [ContextMenu("Toggle Specular Highlight")]
        private void ToggleSpecular()
        {
            enableSpecular = !enableSpecular;
        }
        
        public void SetWavelengthProperties(float wavelengthValue, float variation)
        {
            wavelength = wavelengthValue;
            wavelengthVariation = variation;
        }

        public void SetWavelengthProperties(float wavelengthValue, float variation, float secondaryWavelength)
        {
            wavelength = wavelengthValue;
            wavelengthVariation = variation;
            wavelength2 = secondaryWavelength;
        }
        
        // Unity calls this when the component is first added or when the user picks "Reset"
        // from the Inspector cog — apply the calm "normal apartment water" look.
        private void Reset()
        {
            ResetToDefaults();
        }

        // Reset to default values — tuned for calm, clear indoor/apartment water.
        [ContextMenu("Apply Normal (Calm) Water")]
        public void ResetToDefaults()
        {
            shallowColor = new Color(0.2f, 0.6f, 0.7f, 0.6f);
            deepColor = new Color(0.05f, 0.25f, 0.45f, 1f);
            fogColor = new Color(0.15f, 0.4f, 0.55f, 1f);
            surfaceColor = new Color(0.6f, 0.85f, 1f, 0.5f);

            normalScale = 1f;
            smoothness = 0.92f;
            metallic = 0f;

            waveAmplitude = 0.04f;
            waveFrequency = 1f;
            waveSpeed = 0.4f;
            waveDirection = Vector3.right;
            wavelength = 2.5f;
            wavelengthVariation = 0.3f;

            waveAmplitude2 = 0.02f;
            waveFrequency2 = 2.5f;
            waveSpeed2 = 0.3f;
            waveDirection2 = Vector3.forward;
            wavelength2 = 1.3f;

            fresnelPower = 5f;
            fresnelStrength = 0.5f;
            reflectionIntensity = 0.3f;

            enableFog = false;
            depthDistance = 5f;
            fogDensity = 0.15f;
            fogFalloff = 1f;
            underWaterFogDensity = 0.25f;

            foamIntensity = 0f;
            foamDistance = 0.5f;
            foamTiling = 2f;

            enableSpecular = false;
            specularColor = Color.white;
            specularIntensity = 1f;
            specularRange = 32f;
        }
    }
}
