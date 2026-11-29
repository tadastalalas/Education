using System;
using System.Collections.Generic;
using Education.Core;
using Education.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace Education.Behaviors;

// EDU-FEATURE: Tutelage: every day the party hero best in each skill teaches that skill to the other party heroes | gate: always
internal class EducationTutelage
{

    // Runs daily: no LINQ, no allocations in loops.
    public static void TutelageRun()
    {

        if (Hero.MainHero.PartyBelongedTo == null) return;  // captive

        if (ModSettings.LoggingEnabled) EduLog.Debug("Tutelage");

        List<Hero> heroList = new();
        MBList<TroopRosterElement> troops = Hero.MainHero.PartyBelongedTo.MemberRoster.GetTroopRoster();
        for (int i = 0; i < troops.Count; i++)
        {
            Hero heroObject = troops[i].Character.HeroObject;
            if (heroObject != null && !heroObject.IsWounded) heroList.Add(heroObject);
        }

        if (heroList.Count < EducationBalance.TutelageMinPartyHeroes) return; // empty list, no companions/all wounded

        MBReadOnlyList<SkillObject> skills = Skills.All;
        for (int s = 0; s < skills.Count; s++)
        {
            SkillObject skill = skills[s];

            // tutor = first hero with the highest skill
            Hero tutor = heroList[0];
            int maxSkillLevel = tutor.GetSkillValue(skill);
            for (int h = 1; h < heroList.Count; h++)
            {
                int skillLevel = heroList[h].GetSkillValue(skill);
                if (skillLevel > maxSkillLevel)
                {
                    maxSkillLevel = skillLevel;
                    tutor = heroList[h];
                }
            }
            if (maxSkillLevel == 0) continue;

            float baseExp = (float)maxSkillLevel / EducationBalance.TutelageSkillToXpDivisor;
            int tutorCharm = tutor.GetSkillValue(DefaultSkills.Charm);

            if (ModSettings.LoggingEnabled) EduLog.Debug(skill.ToString() + "  BaseExp: " + baseExp + "  tutor charm: " + tutorCharm);

            // tutor charm [0..TutelageCharmForDoubleXp] adds exp ~[0%....+100%]
            baseExp += (baseExp * tutorCharm / EducationBalance.TutelageCharmForDoubleXp);
            if (ModSettings.LoggingEnabled) EduLog.Debug("  " + tutor.FirstName.ToString() + " best in " + skill.ToString() + " [" + maxSkillLevel.ToString() + "] exp: [" + baseExp.ToString() + "]");
            if ((int)baseExp == 0) continue;

            for (int h = 0; h < heroList.Count; h++)
            {
                Hero hero = heroList[h];
                if (hero.GetSkillValue(skill) < maxSkillLevel)  // filter out the tutor and other members with the exact same skill level
                {

                    int relation = CharacterRelationManager.GetHeroRelation(tutor, hero);
                    if (relation < EducationBalance.TutelageMinRelation) continue;  // no tutoring with such bad relations

                    // relation [TutelageMinRelation..0] drops exp [-100%..0%]
                    float expChange;
                    if (relation > 0) expChange = 0;
                    else if (relation < EducationBalance.TutelageMinRelation) expChange = baseExp;
                    else expChange = (baseExp / EducationBalance.TutelageMinRelation) * relation;

                    float heroExp = baseExp - expChange;

                    int social = hero.GetAttributeValue(DefaultCharacterAttributes.Social);
                    int intelligence = hero.GetAttributeValue(DefaultCharacterAttributes.Intelligence);
                    heroExp = heroExp * (social + intelligence) / EducationBalance.TutelageAttributeDivisor * EducationBalance.TutelageXpMultiplier;

                    hero.AddSkillXp(skill, (int)Math.Round(heroExp, MidpointRounding.ToEven));

                    if (ModSettings.LoggingEnabled) EduLog.Debug("    " + hero.FirstName.ToString() + " +[" + heroExp.ToString() + "/" + (int)Math.Round(heroExp, MidpointRounding.ToEven) + "] " + skill.ToString());

                }
            }
        }

    }

}