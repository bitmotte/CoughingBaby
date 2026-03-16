using UnityEngine;

namespace CoughingBaby;

public static class ReplaceTools
{
    public static void ReplaceMatTexOnObject(GameObject gameObject, AssetBundle bundleToLoadFrom, string pathInBundle)
    {
        Renderer renderer = gameObject.GetComponentInChildren<Renderer>();
        if(renderer == null) {return;}

        renderer.material.mainTexture = bundleToLoadFrom.LoadAsset<Texture>(pathInBundle);
    }

    public static void ReplaceMatTexOnObject(Transform gameObject, AssetBundle bundleToLoadFrom, string pathInBundle)
    {
        Renderer renderer = gameObject.GetComponentInChildren<Renderer>();
        if(renderer == null) {return;}

        renderer.material.mainTexture = bundleToLoadFrom.LoadAsset<Texture>(pathInBundle);
    }

    public static Transform[] GetChildren(Transform gameObject)
    {
        Transform[] found = [];
        for (int i = 0; i < gameObject.childCount; i++)
        {
            found = [.. found, gameObject.GetChild(i)];
        }
        return found;
    }

    public static Replace.MatchedReplacement[] FindMatchesInChildrenRecursive(Transform[] rootReplacements, Transform[] rootTarget)
    {
        Replace.MatchedReplacement[] matches = [];

        foreach (Transform root in rootTarget)
        {
            foreach (Transform replacement in rootReplacements)
            {
                if(root.name == replacement.name)
                {
                    Plugin.Logger.LogInfo(root.name + " = " + replacement.name);
                    Replace.MatchedReplacement match = new Replace.MatchedReplacement(replacement,root);
                    if(match.replacer.CompareTag("Spider"))
                    {
                        match.isExactMatch = true;
                        matches = [.. matches, match];
                    }
                    else
                    {
                        matches = [.. matches, match];
                        matches = [.. matches, .. FindMatchesInChildrenRecursive(GetChildren(match.replacer), GetChildren(match.match))];
                    }
                }
                else
                {
                    Plugin.Logger.LogInfo(root.name + " != " + replacement.name);
                }
            }
        }

        //for (int i = 0; i < rootReplacements.Length; i++)
        //{
        //    if(rootReplacements[i].name == rootTarget[i].name)
        //    {
        //        //Plugin.Logger.LogInfo(rootReplacements[i].name + " = " + rootTarget[i].name);
        //        Replace.MatchedReplacement match = new Replace.MatchedReplacement(rootReplacements[i],rootTarget[i]);
        //        if(match.replacer.CompareTag("Spider"))
        //        {
        //            match.isExactMatch = true;
        //            matches = [.. matches, match];
        //        }
        //        else
        //        {
        //            matches = [.. matches, match];
        //            matches = [.. matches, .. FindMatchesInChildrenRecursive(GetChildren(match.replacer), GetChildren(match.match))];
        //        }
        //    }
        //    else
        //    {
        //        //Plugin.Logger.LogInfo(rootReplacements[i].name + " != " + rootTarget[i].name + " . . .");
        //    }
        //}

        return matches;
    }
}
