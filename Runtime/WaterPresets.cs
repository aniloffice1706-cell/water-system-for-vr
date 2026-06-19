using UnityEngine;

namespace Water
{
    /// <summary>
    /// Water configuration presets for different water types
    /// Provides quick setup for common water scenarios
    /// </summary>
    public class WaterPresets
    {
        [System.Serializable]
        public class WaterPreset
        {
            public string name;
            public Color shallowColor;
            public Color deepColor;
            public Color fogColor;
            public float waveAmplitude;
            public float waveFrequency;
            public float waveSpeed;
            public float wavelength;
            public float wavelengthVariation;
            public float wavelength2;
            public float fogDensity;
            public float underWaterFogDensity;
            public float foamIntensity;
            public float smoothness;
        }
        
        public static WaterPreset OceanWater => new WaterPreset
        {
            name = "Ocean Water",
            shallowColor = new Color(0f, 0.6f, 0.8f, 0.8f),
            deepColor = new Color(0f, 0.1f, 0.4f, 1f),
            fogColor = new Color(0.05f, 0.35f, 0.6f, 1f),
            waveAmplitude = 0.4f,
            waveFrequency = 1.2f,
            waveSpeed = 1.5f,
            wavelength = 1.5f,
            wavelengthVariation = 0.6f,
            wavelength2 = 0.8f,
            fogDensity = 0.15f,
            underWaterFogDensity = 0.3f,
            foamIntensity = 0.4f,
            smoothness = 0.9f
        };
        
        public static WaterPreset CalmWater => new WaterPreset
        {
            name = "Calm Water",
            shallowColor = new Color(0.1f, 0.7f, 0.7f, 0.7f),
            deepColor = new Color(0f, 0.3f, 0.5f, 1f),
            fogColor = new Color(0.2f, 0.5f, 0.6f, 1f),
            waveAmplitude = 0.1f,
            waveFrequency = 0.5f,
            waveSpeed = 0.3f,
            wavelength = 3f,
            wavelengthVariation = 0.3f,
            wavelength2 = 1.5f,
            fogDensity = 0.1f,
            underWaterFogDensity = 0.2f,
            foamIntensity = 0.1f,
            smoothness = 0.95f
        };
        
        public static WaterPreset SwampWater => new WaterPreset
        {
            name = "Swamp Water",
            shallowColor = new Color(0.3f, 0.35f, 0.2f, 0.9f),
            deepColor = new Color(0.1f, 0.1f, 0.05f, 1f),
            fogColor = new Color(0.2f, 0.2f, 0.1f, 1f),
            waveAmplitude = 0.05f,
            waveFrequency = 0.3f,
            waveSpeed = 0.1f,
            wavelength = 2.5f,
            wavelengthVariation = 0.2f,
            wavelength2 = 1.2f,
            fogDensity = 0.9f,
            underWaterFogDensity = 0.95f,
            foamIntensity = 0.05f,
            smoothness = 0.3f
        };
        
        public static WaterPreset RiverWater => new WaterPreset
        {
            name = "River Water",
            shallowColor = new Color(0.1f, 0.5f, 0.5f, 0.75f),
            deepColor = new Color(0.05f, 0.2f, 0.2f, 1f),
            fogColor = new Color(0.1f, 0.35f, 0.4f, 1f),
            waveAmplitude = 0.2f,
            waveFrequency = 1.5f,
            waveSpeed = 2f,
            wavelength = 1.2f,
            wavelengthVariation = 0.7f,
            wavelength2 = 0.6f,
            fogDensity = 0.3f,
            underWaterFogDensity = 0.5f,
            foamIntensity = 0.35f,
            smoothness = 0.7f
        };
        
        public static WaterPreset TropicalWater => new WaterPreset
        {
            name = "Tropical Water",
            shallowColor = new Color(0f, 0.8f, 0.7f, 0.6f),
            deepColor = new Color(0f, 0.4f, 0.6f, 1f),
            fogColor = new Color(0.1f, 0.5f, 0.7f, 1f),
            waveAmplitude = 0.25f,
            waveFrequency = 1f,
            waveSpeed = 1.2f,
            wavelength = 2.2f,
            wavelengthVariation = 0.4f,
            wavelength2 = 1.1f,
            fogDensity = 0.05f,
            underWaterFogDensity = 0.15f,
            foamIntensity = 0.2f,
            smoothness = 0.88f
        };
        
        public static WaterPreset UndergroundLake => new WaterPreset
        {
            name = "Underground Lake",
            shallowColor = new Color(0.2f, 0.3f, 0.4f, 0.8f),
            deepColor = new Color(0.05f, 0.1f, 0.2f, 1f),
            fogColor = new Color(0.1f, 0.15f, 0.25f, 1f),
            waveAmplitude = 0.08f,
            waveFrequency = 0.6f,
            waveSpeed = 0.4f,
            wavelength = 2.8f,
            wavelengthVariation = 0.2f,
            wavelength2 = 1.4f,
            fogDensity = 0.6f,
            underWaterFogDensity = 0.8f,
            foamIntensity = 0.05f,
            smoothness = 0.5f
        };
        
        public static WaterPreset[] GetAllPresets()
        {
            return new[]
            {
                OceanWater,
                CalmWater,
                SwampWater,
                RiverWater,
                TropicalWater,
                UndergroundLake
            };
        }
        
        public static void ApplyPreset(WaterSurfaceManager manager, WaterPreset preset)
        {
            if (manager == null) return;
            
            manager.SetWaterColors(preset.shallowColor, preset.deepColor, preset.fogColor);
            manager.SetWaveProperties(preset.waveAmplitude, preset.waveFrequency, preset.waveSpeed);
            manager.SetWavelengthProperties(preset.wavelength, preset.wavelengthVariation, preset.wavelength2);
            manager.SetFogProperties(preset.fogDensity, 1f, preset.underWaterFogDensity);
            manager.UpdateMaterialProperties();
        }
    }
}
