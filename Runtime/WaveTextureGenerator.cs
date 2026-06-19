using UnityEngine;

namespace Water
{
    /// <summary>
    /// Generates procedural water wave textures (normal maps and foam textures)
    /// This makes the water shader self-contained and reusable across projects
    /// </summary>
    public class WaveTextureGenerator : MonoBehaviour
    {
        [Header("Texture Generation")]
        [SerializeField] private int textureResolution = 512;
        [SerializeField] private float noiseScale = 10f;
        [SerializeField] private float noiseStrength = 1f;
        
        private Texture2D normalMapTexture;
        private Texture2D foamTexture;
        
        public Texture2D NormalMapTexture => normalMapTexture;
        public Texture2D FoamTexture => foamTexture;
        
        private void Start()
        {
            GenerateWaveTextures();
        }
        
        public void GenerateWaveTextures()
        {
            // Generate Normal Map
            normalMapTexture = GenerateNormalMap(textureResolution, noiseScale, noiseStrength);
            normalMapTexture.name = "Procedural_NormalMap_Water";
            
            // Generate Foam Texture
            foamTexture = GenerateFoamTexture(textureResolution);
            foamTexture.name = "Procedural_FoamTexture_Water";
            
            // Apply to material
            if (TryGetComponent<Renderer>(out var renderer))
            {
                // Use sharedMaterial in edit mode to avoid leaking material instances into the scene.
                Material mat = Application.isPlaying ? renderer.material : renderer.sharedMaterial;
                if (mat != null)
                {
                    mat.SetTexture("_NormalMap", normalMapTexture);
                    mat.SetTexture("_FoamTex", foamTexture);
                }
            }
        }
        
        private Texture2D GenerateNormalMap(int resolution, float scale, float strength)
        {
            Texture2D texture = new Texture2D(resolution, resolution, TextureFormat.ARGB32, true, false);
            Color[] pixels = new Color[resolution * resolution];
            
            float pixelScale = scale / resolution;
            
            for (int y = 0; y < resolution; y++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    float u = x * pixelScale;
                    float v = y * pixelScale;
                    
                    // Perlin noise based normal map
                    float h0 = Mathf.PerlinNoise(u, v) * strength;
                    float h1 = Mathf.PerlinNoise(u + 0.1f, v) * strength;
                    float h2 = Mathf.PerlinNoise(u, v + 0.1f) * strength;
                    
                    Vector3 normal = new Vector3(h0 - h1, 1f, h0 - h2).normalized;
                    
                    // Encode normal to color
                    pixels[y * resolution + x] = new Color(
                        normal.x * 0.5f + 0.5f,
                        normal.y * 0.5f + 0.5f,
                        normal.z * 0.5f + 0.5f,
                        1f
                    );
                }
            }
            
            texture.SetPixels(pixels);
            texture.Apply();
            return texture;
        }
        
        private Texture2D GenerateFoamTexture(int resolution)
        {
            Texture2D texture = new Texture2D(resolution, resolution, TextureFormat.ARGB32, true, false);
            Color[] pixels = new Color[resolution * resolution];
            
            for (int y = 0; y < resolution; y++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    float u = x / (float)resolution;
                    float v = y / (float)resolution;
                    
                    // Create foam pattern with Perlin noise
                    float foamPattern = Mathf.PerlinNoise(u * 4f, v * 4f);
                    foamPattern += Mathf.PerlinNoise(u * 8f, v * 8f) * 0.5f;
                    foamPattern = Mathf.Clamp01(foamPattern);
                    
                    // Make it more foam-like (bright white spots on dark)
                    foamPattern = Mathf.Pow(foamPattern, 1.5f);
                    
                    pixels[y * resolution + x] = new Color(foamPattern, foamPattern, foamPattern, foamPattern);
                }
            }
            
            texture.SetPixels(pixels);
            texture.Apply();
            return texture;
        }
    }
}
