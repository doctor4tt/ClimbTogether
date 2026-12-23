using HarmonyLib;
using UnityEngine;

[HarmonyPatch(typeof(Debug), nameof(Debug.Log), new[] { typeof(object) })]
public static class UnityLogPatch
{
    static bool Prefix(object message)
    {
        // Fix holly's shitty debug messages every 0.1 seconds
        if (message != null && message.ToString().Contains("Attempting to get gamemode trinket info for"))
        {
            return false;
        }
        return true;
    }
}
