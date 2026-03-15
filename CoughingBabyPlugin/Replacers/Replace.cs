using System.Collections.Generic;
using System.Text.RegularExpressions;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

namespace CoughingBaby;

public static class Replace
{
    public static void Global()
    {
        AssetBundle newImages = BundleTool.Load("baby.bundle");

        string path045 = "Assets/Materials/Environment/Paintings/045.mat";
        Material painting045 = Addressables.LoadAssetAsync<Material>(path045).WaitForCompletion();
        painting045.mainTexture = newImages.LoadAsset<Texture>("Assets/045.png");

        string path101 = "Assets/Materials/Environment/Paintings/101.mat";
        Material painting101 = Addressables.LoadAssetAsync<Material>(path101).WaitForCompletion();
        painting101.mainTexture = newImages.LoadAsset<Texture>("Assets/101.png");

        string path118 = "Assets/Materials/Environment/Paintings/118.mat";
        Material painting118 = Addressables.LoadAssetAsync<Material>(path118).WaitForCompletion();
        painting118.mainTexture = newImages.LoadAsset<Texture>("Assets/118.png");

        string path161 = "Assets/Materials/Environment/Paintings/161.mat";
        Material painting161 = Addressables.LoadAssetAsync<Material>(path161).WaitForCompletion();
        painting161.mainTexture = newImages.LoadAsset<Texture>("Assets/161.png");


        
        string path166 = "Assets/Materials/Environment/Paintings/166.mat";
        Material painting166 = Addressables.LoadAssetAsync<Material>(path166).WaitForCompletion();
        painting166.mainTexture = newImages.LoadAsset<Texture>("Assets/166.png");

        string path203 = "Assets/Materials/Environment/Paintings/203.mat";
        Material painting203 = Addressables.LoadAssetAsync<Material>(path203).WaitForCompletion();
        painting203.mainTexture = newImages.LoadAsset<Texture>("Assets/203.png");

        string path208 = "Assets/Materials/Environment/Paintings/208.mat";
        Material painting208 = Addressables.LoadAssetAsync<Material>(path208).WaitForCompletion();
        painting208.mainTexture = newImages.LoadAsset<Texture>("Assets/208.png");

        string path209 = "Assets/Materials/Environment/Paintings/209.mat";
        Material painting209 = Addressables.LoadAssetAsync<Material>(path209).WaitForCompletion();
        painting209.mainTexture = newImages.LoadAsset<Texture>("Assets/209.png");

        string path210 = "Assets/Materials/Environment/Paintings/210.mat";
        Material painting210 = Addressables.LoadAssetAsync<Material>(path210).WaitForCompletion();
        painting210.mainTexture = newImages.LoadAsset<Texture>("Assets/210.png");

        string path223 = "Assets/Materials/Environment/Paintings/223.mat";
        Material painting223 = Addressables.LoadAssetAsync<Material>(path223).WaitForCompletion();
        painting223.mainTexture = newImages.LoadAsset<Texture>("Assets/223.png");

        string path226 = "Assets/Materials/Environment/Paintings/226.mat";
        Material painting226 = Addressables.LoadAssetAsync<Material>(path226).WaitForCompletion();
        painting226.mainTexture = newImages.LoadAsset<Texture>("Assets/226.png");

        string path285 = "Assets/Materials/Environment/Paintings/285.mat";
        Material painting285 = Addressables.LoadAssetAsync<Material>(path285).WaitForCompletion();
        painting285.mainTexture = newImages.LoadAsset<Texture>("Assets/285.png");

        string path286 = "Assets/Materials/Environment/Paintings/286.mat";
        Material painting286 = Addressables.LoadAssetAsync<Material>(path286).WaitForCompletion();
        painting286.mainTexture = newImages.LoadAsset<Texture>("Assets/286.png");

        string path287 = "Assets/Materials/Environment/Paintings/287.mat";
        Material painting287 = Addressables.LoadAssetAsync<Material>(path287).WaitForCompletion();
        painting287.mainTexture = newImages.LoadAsset<Texture>("Assets/287.png");

        //archangel painting
        string pathMikePlate = "Assets/Models/Objects/Apartment/ArchangelNamePlateMichael.mat";
        Material nameplateMichael = Addressables.LoadAssetAsync<Material>(pathMikePlate).WaitForCompletion();
        nameplateMichael.mainTexture = newImages.LoadAsset<Texture>("Assets/ArchangelNamePlateMichael_png.png");
        
        string pathRaphPlate = "Assets/Models/Objects/Apartment/ArchangelNamePlateRaphael.mat";
        Material nameplateRaphael = Addressables.LoadAssetAsync<Material>(pathRaphPlate).WaitForCompletion();
        nameplateRaphael.mainTexture = newImages.LoadAsset<Texture>("Assets/ArchangelNamePlateRaphael_png.png");

        string pathGabePlate = "Assets/Models/Objects/Apartment/ArchangelNamePlateGabriel.mat";
        Material nameplateGabriel = Addressables.LoadAssetAsync<Material>(pathGabePlate).WaitForCompletion();
        nameplateGabriel.mainTexture = newImages.LoadAsset<Texture>("Assets/ArchangelNamePlateGabriel_png.png");

        //string pathVandPlate = "Assets/Models/Objects/Apartment/ArchangelNamePlateVandalized.mat";
        //Material nameplateVandalized = Addressables.LoadAssetAsync<Material>(pathVandPlate).WaitForCompletion();
        //nameplateVandalized.mainTexture = newImages.LoadAsset<Texture>("Assets/209.png");

        string pathPhanPlate = "Assets/Models/Objects/Apartment/ArchangelNamePlatePhanuel.mat";
        Material nameplatePhanuel = Addressables.LoadAssetAsync<Material>(pathPhanPlate).WaitForCompletion();
        nameplatePhanuel.mainTexture = newImages.LoadAsset<Texture>("Assets/ArchangelNamePlatePhanuel_png.png");

        //supermarket posters
        string adClothesPath = "Assets/Materials/Environment/Layer 8/Supermarket/Ad_Clothes.mat";
        string adClothesNoFogPath = "Assets/Materials/Environment/Layer 8/Supermarket/Ad_Clothes NoFog.mat";
        Material adClothes = Addressables.LoadAssetAsync<Material>(adClothesPath).WaitForCompletion();
        Material adClothesNoFog = Addressables.LoadAssetAsync<Material>(adClothesNoFogPath).WaitForCompletion();
        adClothes.mainTexture = newImages.LoadAsset<Texture>("Assets/ad_clothes 1.png");
        adClothesNoFog.mainTexture = newImages.LoadAsset<Texture>("Assets/ad_clothes 1.png");

        string adFoxPath = "Assets/Materials/Environment/Layer 8/Supermarket/Ad_Fox.mat";
        string adFoxNoFogPath = "Assets/Materials/Environment/Layer 8/Supermarket/Ad_Fox NoFog.mat";
        Material adFox = Addressables.LoadAssetAsync<Material>(adFoxPath).WaitForCompletion();
        Material adFoxNoFog = Addressables.LoadAssetAsync<Material>(adFoxNoFogPath).WaitForCompletion();
        adFox.mainTexture = newImages.LoadAsset<Texture>("Assets/ad_fox 1.png");
        adFoxNoFog.mainTexture = newImages.LoadAsset<Texture>("Assets/ad_fox 1.png");

        string adWingPath = "Assets/Materials/Environment/Layer 8/Supermarket/Ad_Wing.mat";
        string adWingNoFogPath = "Assets/Materials/Environment/Layer 8/Supermarket/Ad_Wing NoFog.mat";
        Material adWing = Addressables.LoadAssetAsync<Material>(adWingPath).WaitForCompletion();
        Material adWingNoFog = Addressables.LoadAssetAsync<Material>(adWingNoFogPath).WaitForCompletion();
        adWing.mainTexture = newImages.LoadAsset<Texture>("Assets/ad_wing 1.png");
        adWingNoFog.mainTexture = newImages.LoadAsset<Texture>("Assets/ad_wing 1.png");

        string path8_4 = "Assets/Materials/Environment/Paintings/CityoftheDeadSunPoster.mat";
        Material poster8_4 = Addressables.LoadAssetAsync<Material>(path8_4).WaitForCompletion();
        poster8_4.mainTexture = newImages.LoadAsset<Texture>("Assets/CityoftheDeadSunPoster.png");
       
        newImages.Unload(false);
    }

    public static void HurtbreakWonderland() {
        AssetBundle newImages = BundleTool.Load("baby.bundle");
        GameObject replace = newImages.LoadAsset<GameObject>("Assets/ManualReplace/8_1/8_1.prefab");
        
        SceneReplaceFromPrefab(replace.transform);

        newImages.Unload(false);
    }

    public static void ThroughTheMirror() {
        AssetBundle newImages = BundleTool.Load("baby.bundle");

        GameObject replace = newImages.LoadAsset<GameObject>("Assets/ManualReplace/8_2/8_2.prefab");
        SceneReplaceFromPrefab(replace.transform);

        GameObject add = newImages.LoadAsset<GameObject>("Assets/ManualReplace/8_2/8_2_add.prefab");
        SceneAddFromPrefab(add.transform);

        newImages.Unload(false);
    }

    public static void DisintegrationLoop() {
        AssetBundle newImages = BundleTool.Load("baby.bundle");

        GameObject replace = newImages.LoadAsset<GameObject>("Assets/ManualReplace/8_3/8_3.prefab");
        SceneReplaceFromPrefab(replace.transform);

        GameObject add = newImages.LoadAsset<GameObject>("Assets/ManualReplace/8_3/8_3_add.prefab");
        SceneAddFromPrefab(add.transform);

        newImages.Unload(false);
    }

    public static void SceneReplaceFromPrefab(Transform reference)
    {
        Plugin.Logger.LogInfo("replacing");
        Scene scene = SceneManager.GetActiveScene();
        List<GameObject> rootSceneObjects = [];
        scene.GetRootGameObjects(rootSceneObjects);

        Transform[] rootMatchObjects = [];
        foreach (GameObject rootObject in rootSceneObjects)
        {
            //Plugin.Logger.LogInfo(rootObject.name);
            rootMatchObjects = [.. rootMatchObjects, rootObject.transform];
        }

        //Plugin.Logger.LogInfo("--------------------------");

        MatchedReplacement[] matches = ReplaceTools.FindMatchesInChildrenRecursive(ReplaceTools.GetChildren(reference), rootMatchObjects);
        MatchedReplacement[] matchesOnlyExact = [];

        foreach (MatchedReplacement match in matches)
        {
            //Plugin.Logger.LogInfo("match : " + match.match.name + " . . . replacement : " + match.replacer.name + " . . . exact: " + match.isExactMatch);
            if(match.isExactMatch)
            {
                matchesOnlyExact = [.. matchesOnlyExact, match];   
            }
        }

        foreach (MatchedReplacement match in matchesOnlyExact)
        {
            GameObject instantiated = Object.Instantiate(match.replacer.gameObject);

            instantiated.transform.parent = match.match.parent;
            instantiated.transform.position = match.match.position;
            instantiated.transform.rotation = match.match.rotation;

            //special cases
            string name = match.match.name;
            if(name == "PlanetSphere" || name == "Eyeball" || name == "Eyeball (1)")
            {
                GameObject baby = instantiated.transform.GetChild(0).gameObject;
                //Sprites/Default
                baby.GetComponent<MeshRenderer>().material.shader = 
                Addressables.LoadAssetAsync<Material>("Assets/Materials/Dev/FadeToWhite.mat").WaitForCompletion().shader;

                baby.AddComponent<RandomRotation>();
            }
            else
            {
                SetupResource.FixShader(instantiated);
            }

            Object.Destroy(match.match.gameObject);
        }
    }

    public static void SceneAddFromPrefab(Transform reference)
    {
        Plugin.Logger.LogInfo("adding");
        Scene scene = SceneManager.GetActiveScene();
        List<GameObject> rootSceneObjects = [];
        scene.GetRootGameObjects(rootSceneObjects);

        Transform[] rootMatchObjects = [];
        foreach (GameObject rootObject in rootSceneObjects)
        {
            //Plugin.Logger.LogInfo(rootObject.name);
            rootMatchObjects = [.. rootMatchObjects, rootObject.transform];
        }

        //Plugin.Logger.LogInfo("--------------------------");

        MatchedReplacement[] matches = ReplaceTools.FindMatchesInChildrenRecursive(ReplaceTools.GetChildren(reference), rootMatchObjects);
        MatchedReplacement[] matchesOnlyExact = [];

        foreach (MatchedReplacement match in matches)
        {
            //Plugin.Logger.LogInfo("match : " + match.match.name + " . . . replacement : " + match.replacer.name + " . . . exact: " + match.isExactMatch);
            if(match.isExactMatch)
            {
                matchesOnlyExact = [.. matchesOnlyExact, match];   
            }
        }

        foreach (MatchedReplacement match in matchesOnlyExact)
        {
            Transform[] addedChildren = ReplaceTools.GetChildren(match.replacer);
            foreach (Transform item in addedChildren)
            {
                GameObject instantiated = Object.Instantiate(item.gameObject);

                Vector3 ogPos = instantiated.transform.position;                
                instantiated.transform.parent = match.match;
                instantiated.transform.position = ogPos;

                //special cases
                if(instantiated.name.Contains("Baby"))
                {
                    GameObject baby = instantiated.gameObject;
                    //Sprites/Default
                    baby.GetComponent<MeshRenderer>().material.shader = 
                    Addressables.LoadAssetAsync<Material>("Assets/Materials/Dev/FadeToWhite.mat").WaitForCompletion().shader;
                    baby.AddComponent<RandomRotation>();
                }
                else
                {
                    SetupResource.FixShader(instantiated);
                }
            }
        }
    }

    public struct MatchedReplacement(Transform replacer, Transform match)
    {
        public Transform replacer = replacer;
        public Transform match = match;
        public bool isExactMatch;
    }
}