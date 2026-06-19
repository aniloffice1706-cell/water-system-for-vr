using UnityEngine;
using UnityEditor;
using Water;

/// <summary>
/// Water Shader Editor Utility
/// Provides convenient menu options for setting up water in the scene
/// </summary>
public class WaterShaderEditor
{
    [MenuItem("Tools/Water/Setup Water on Selected Object")]
    public static void SetupWaterOnSelected()
    {
        GameObject selected = Selection.activeGameObject;
        if (selected == null)
        {
            EditorUtility.DisplayDialog("Error", "Please select a game object first!", "OK");
            return;
        }
        
        Renderer renderer = selected.GetComponent<Renderer>();
        if (renderer == null)
        {
            EditorUtility.DisplayDialog("Error", "Selected object must have a Renderer component!", "OK");
            return;
        }
        
        // Add setup helper if not present
        WaterSetupHelper helper = selected.GetComponent<WaterSetupHelper>();
        if (helper == null)
        {
            helper = selected.AddComponent<WaterSetupHelper>();
        }
        
        helper.SetupWater();
        EditorUtility.DisplayDialog("Success", "Water shader setup complete!", "OK");
    }
    
    [MenuItem("Tools/Water/Create Water Plane")]
    public static void CreateWaterPlane()
    {
        // Create plane
        GameObject plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
        plane.name = "Water";
        plane.transform.localScale = new Vector3(10, 1, 10);
        
        // Remove default collider
        Collider collider = plane.GetComponent<Collider>();
        if (collider != null)
        {
            Object.DestroyImmediate(collider);
        }
        
        // Add water setup
        WaterSetupHelper helper = plane.AddComponent<WaterSetupHelper>();
        helper.SetupWater();
        
        // Select the new water plane
        Selection.activeGameObject = plane;
        
        EditorUtility.DisplayDialog("Success", "Water plane created and configured!", "OK");
    }
    
    [MenuItem("Tools/Water/Apply VR Optimized Settings")]
    public static void ApplyVRSettings()
    {
        GameObject selected = Selection.activeGameObject;
        if (selected == null)
        {
            EditorUtility.DisplayDialog("Error", "Please select a water object first!", "OK");
            return;
        }
        
        WaterSurfaceManager manager = selected.GetComponent<WaterSurfaceManager>();
        if (manager == null)
        {
            EditorUtility.DisplayDialog("Error", "Selected object must have WaterSurfaceManager!", "OK");
            return;
        }
        
        // Apply VR optimized settings (reduce complexity for better performance)
        manager.SetWaveProperties(amplitude: 0.25f, frequency: 0.8f, speed: 0.8f);
        manager.SetFogProperties(density: 0.25f, falloff: 1f, underwaterDensity: 0.4f);
        
        EditorUtility.DisplayDialog("Success", "VR optimized settings applied!", "OK");
    }
    
    [MenuItem("Tools/Water/Open Water Documentation")]
    public static void OpenDocumentation()
    {
        string docPath = "Assets/Scripts/Water/README.md";
        TextAsset doc = AssetDatabase.LoadAssetAtPath<TextAsset>(docPath);
        if (doc != null)
        {
            EditorUtility.OpenWithDefaultApp(AssetDatabase.GetAssetPath(doc));
        }
        else
        {
            EditorUtility.DisplayDialog("Error", "README.md not found!", "OK");
        }
    }
}
