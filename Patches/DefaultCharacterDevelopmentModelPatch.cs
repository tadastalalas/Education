using Education.Core;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Core;

namespace Education.Patches;

// EDU-FEATURE: Minimum learning rate | gate: always | Postfix: a skill can always be learned, but very slowly
[HarmonyPatch(typeof(DefaultCharacterDevelopmentModel), nameof(DefaultCharacterDevelopmentModel.CalculateLearningRate), typeof(IReadOnlyPropertyOwner<CharacterAttribute>), typeof(int), typeof(int), typeof(SkillObject), typeof(bool))]
internal static class DefaultCharacterDevelopmentModelPatch
{
    private static void Postfix(ref ExplainedNumber __result) => __result.LimitMin(EducationBalance.MinimumLearningRate);
}