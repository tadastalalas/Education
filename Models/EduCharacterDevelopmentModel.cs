using Education.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.Core;

namespace Education.Models;

// EDU-FEATURE: Minimum learning rate | gate: always | Wrapper: wraps the active CharacterDevelopmentModel (Default, War Sails or another mod's) so a skill can always be learned, slowly, and other mods' changes stay
internal class EduCharacterDevelopmentModel : CharacterDevelopmentModel
{
    public override int MaxAttribute => BaseModel.MaxAttribute;

    public override int MaxFocusPerSkill => BaseModel.MaxFocusPerSkill;

    public override int MaxSkillRequiredForEpicPerkBonus => BaseModel.MaxSkillRequiredForEpicPerkBonus;

    public override int MinSkillRequiredForEpicPerkBonus => BaseModel.MinSkillRequiredForEpicPerkBonus;

    public override int FocusPointsPerLevel => BaseModel.FocusPointsPerLevel;

    public override int FocusPointsAtStart => BaseModel.FocusPointsAtStart;

    public override int AttributePointsAtStart => BaseModel.AttributePointsAtStart;

    public override int LevelsPerAttributePoint => BaseModel.LevelsPerAttributePoint;

    public override int SkillsRequiredForLevel(int level) =>
        BaseModel.SkillsRequiredForLevel(level);

    public override int GetMaxSkillPoint() =>
        BaseModel.GetMaxSkillPoint();

    public override int GetXpRequiredForSkillLevel(int skillLevel) =>
        BaseModel.GetXpRequiredForSkillLevel(skillLevel);

    public override int GetSkillLevelChange(Hero hero, SkillObject skill, float skillXp) =>
        BaseModel.GetSkillLevelChange(hero, skill, skillXp);

    public override int GetXpAmountForSkillLevelChange(Hero hero, SkillObject skill, int skillLevelChange) =>
        BaseModel.GetXpAmountForSkillLevelChange(hero, skill, skillLevelChange);

    public override void GetTraitLevelForTraitXp(Hero hero, TraitObject trait, int newValue, out int traitLevel, out int traitXp) =>
        BaseModel.GetTraitLevelForTraitXp(hero, trait, newValue, out traitLevel, out traitXp);

    public override int GetTraitXpRequiredForTraitLevel(TraitObject trait, int traitLevel) =>
        BaseModel.GetTraitXpRequiredForTraitLevel(trait, traitLevel);

    public override ExplainedNumber CalculateLearningLimit(IReadOnlyPropertyOwner<CharacterAttribute> characterAttributes, int focusValue, SkillObject skill, bool includeDescriptions = false) =>
        BaseModel.CalculateLearningLimit(characterAttributes, focusValue, skill, includeDescriptions);

    public override ExplainedNumber CalculateLearningRate(IReadOnlyPropertyOwner<CharacterAttribute> characterAttributes, int focusValue, int skillValue, SkillObject skill, bool includeDescriptions = false)
    {
        ExplainedNumber result = BaseModel.CalculateLearningRate(characterAttributes, focusValue, skillValue, skill, includeDescriptions);
        result.LimitMin(EducationBalance.MinimumLearningRate);
        return result;
    }

    public override SkillObject GetNextSkillToAddFocus(Hero hero) =>
        BaseModel.GetNextSkillToAddFocus(hero);

    public override CharacterAttribute GetNextAttributeToUpgrade(Hero hero) =>
        BaseModel.GetNextAttributeToUpgrade(hero);

    public override PerkObject GetNextPerkToChoose(Hero hero, PerkObject perk) =>
        BaseModel.GetNextPerkToChoose(hero, perk);
}