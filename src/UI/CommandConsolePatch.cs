using HarmonyLib;

[HarmonyPatch(typeof(CommandConsole), "LateUpdate")]
public static class SuppressCommandBindsPatch
{
    public static bool DisableBinds = false;
    private static object _savedBinds;

    private static readonly AccessTools.FieldRef<object> LoadedBindsRef =
        (AccessTools.FieldRef<object>)AccessTools.StaticFieldRefAccess<object>(
            AccessTools.Field(typeof(CommandConsole), "loadedBinds"));

    static void Prefix()
    {
        if (!DisableBinds) return;
        _savedBinds = LoadedBindsRef();
        LoadedBindsRef() = null;
    }

    static void Postfix()
    {
        if (_savedBinds == null) return;
        LoadedBindsRef() = _savedBinds;
        _savedBinds = null;
    }
}
