using System.Collections.Generic;
using AmongUs.GameOptions;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace BetterMatchInfo;

[HarmonyPatch(
    typeof(MatchInfoRolePanel),
    nameof(MatchInfoRolePanel.SetPanel)
)]
internal static class MatchInfoRolePatch
{
    private static void Postfix(
        MatchInfoRolePanel __instance,
        RoleBehaviour role)
    {
        var options = GameOptionsManager
            .Instance.CurrentGameOptions;

        if (options == null ||
            role == null ||
            role.AllGameSettings == null)
        {
            return;
        }

        var details = new List<string>();

        for (int i = 0; i < role.AllGameSettings.Count; i++)
        {
            var setting = role.AllGameSettings[i];

            if (setting == null)
                continue;

            if (!TryGetValue(setting, options, out float value))
                continue;

            string title = TranslationController.Instance.GetString(
                setting.Title,
                new Il2CppReferenceArray<Il2CppSystem.Object>(0)
            );

            string formattedValue = setting.GetValueString(value);

            details.Add($"{title}: {formattedValue}");
        }

        if (details.Count == 0)
            return;

        var description = __instance.roleDescription;

        description.enableAutoSizing = true;

        description.text += "\n" + string.Join("\n", details);
    }

    private static bool TryGetValue(
        BaseGameSetting setting,
        IGameOptions options,
        out float value)
    {
        value = 0;

        var floatSetting = setting.TryCast<FloatGameSetting>();

        if (floatSetting != null)
        {
            return options.TryGetFloat(
                floatSetting.OptionName,
                out value
            );
        }

        var checkbox = setting.TryCast<CheckboxGameSetting>();

        if (checkbox != null)
        {
            if (!options.TryGetBool(checkbox.OptionName, out bool b))
                return false;

            value = b ? 1f : 0f;
            return true;
        }

        var intSetting = setting.TryCast<IntGameSetting>();

        if (intSetting != null)
        {
            if (!options.TryGetInt(intSetting.OptionName, out int n))
                return false;

            value = n;
            return true;
        }

        var stringSetting = setting.TryCast<StringGameSetting>();

        if (stringSetting != null)
        {
            if (!options.TryGetInt(stringSetting.OptionName, out int n))
                return false;

            value = n;
            return true;
        }

        return false;
    }
}