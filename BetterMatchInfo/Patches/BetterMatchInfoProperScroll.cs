using HarmonyLib;

namespace BetterMatchInfo;

[HarmonyPatch(typeof(MatchInfoGuide), "CreateNormalModeSettings")]
internal static class MatchInfoScrollPatch
{
    private static void Postfix(MatchInfoGuide __instance)
    {
        var scroller = __instance.MatchInfoRoleScroller;

        if (scroller == null)
            return;

        var bounds = scroller.GetYBounds();

        scroller.SetYBoundsMax(bounds.max + 2.0f);
        scroller.UpdateScrollBars();
    }
}