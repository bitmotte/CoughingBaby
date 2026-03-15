using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace CoughingBaby;

public static class SetupResource
{
    public static GameObject FixShader(GameObject gameObject)
    {
        // Load material with "ULTRAKILL/Master" shader . . . and grab its shader
        Shader Master = Addressables.LoadAssetAsync<Material>("Assets/Materials/Environment/Metal/Pattern 1/Metal Pattern 1 8.mat").WaitForCompletion().shader;
        
        foreach (SkinnedMeshRenderer dynamic in gameObject.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            foreach (Material mat in dynamic.materials)
            {
                mat.shader = Master;
            }
        }

        foreach (MeshRenderer still in gameObject.GetComponentsInChildren<MeshRenderer>())
        {
            foreach (Material mat in still.materials)
            {
                mat.shader = Master;
            }
        }

        return gameObject;
    }
}