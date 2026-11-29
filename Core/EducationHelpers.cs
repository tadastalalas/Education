using System;
using System.Collections.Generic;
using Education.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace Education.Core;

internal static class EducationHelpers
{
    // Heroes in the main party except the main hero. Runs hourly: no LINQ.
    internal static List<Hero> GetPartyCompanionsList()
    {
        List<Hero> heroList = new();

        TroopRoster? roster = Hero.MainHero.PartyBelongedTo?.MemberRoster;
        if (roster == null) return heroList;

        MBList<TroopRosterElement> troops = roster.GetTroopRoster();
        if (troops == null) return heroList;

        for (int i = 0; i < troops.Count; i++)
        {
            Hero? hero = troops[i].Character?.HeroObject;
            if (hero != null && hero != Hero.MainHero) heroList.Add(hero);
        }

        return heroList;
    }

    internal static int GetPartyScoutingLevel(MobileParty party)
    {
        if (party == null) return 0;
        Hero? scout = party.EffectiveScout;
        if (scout == null) return 0;
        return scout.GetSkillValue(DefaultSkills.Scouting);
    }

    // The towns nearest to the settlement, nearest first; the settlement itself is excluded.
    internal static List<Settlement> GetClosestTownsFromSettlement(Settlement settlement, int amount)
    {
        List<Settlement> closestSettlements = new();
        try
        {
            if (settlement == null) return closestSettlements;

            if (settlement.IsTown) amount++;

            closestSettlements = GetClosestSettlements(settlement, amount, true);

            if (settlement.IsTown) closestSettlements.RemoveAt(0); // removing the origin town
        }
        catch (Exception ex)
        {
            EduLog.Error("GetClosestTownsFromSettlement failed.", ex);
        }
        return closestSettlements;
    }

    // The towns, castles and villages nearest to the settlement, nearest first; the settlement itself is excluded.
    internal static List<Settlement> GetClosestSettlementsFromSettlement(Settlement settlement, int amount)
    {
        List<Settlement> closestSettlements = new();
        try
        {
            if (settlement == null) return closestSettlements;

            amount++;

            closestSettlements = GetClosestSettlements(settlement, amount, false);

            closestSettlements.RemoveAt(0); // removing the origin settlement
        }
        catch (Exception ex)
        {
            EduLog.Error("GetClosestSettlementsFromSettlement failed.", ex);
        }
        return closestSettlements;
    }

    // Keeps the nearest 'amount' settlements sorted by distance; equal distances keep the game's list order.
    private static List<Settlement> GetClosestSettlements(Settlement origin, int amount, bool townsOnly)
    {
        List<Settlement> result = new(amount);
        List<float> distances = new(amount);
        if (amount <= 0) return result;

        MBReadOnlyList<Settlement> all = Settlement.All;
        for (int i = 0; i < all.Count; i++)
        {
            Settlement s = all[i];
            if (townsOnly ? !s.IsTown : !(s.IsTown || s.IsCastle || s.IsVillage)) continue;

            float distance = origin.GetPosition().DistanceSquared(s.GetPosition());
            if (result.Count == amount && distance >= distances[result.Count - 1]) continue;

            int insertAt = result.Count;
            while (insertAt > 0 && distances[insertAt - 1] > distance) insertAt--;

            result.Insert(insertAt, s);
            distances.Insert(insertAt, distance);
            if (result.Count > amount)
            {
                result.RemoveAt(result.Count - 1);
                distances.RemoveAt(distances.Count - 1);
            }
        }

        return result;
    }

    internal static Settlement? GetRandomTown()
    {
        int num = 0;
        foreach (Settlement settlement in Campaign.Current.Settlements)
        {
            if (settlement.IsTown)
            {
                num++;
            }
        }
        if (num == 0) return null;
        int num2 = MBRandom.RandomInt(num);
        foreach (Settlement settlement2 in Campaign.Current.Settlements)
        {
            if (settlement2.IsTown)
            {
                num2--;
                if (num2 < 0)
                {
                    return settlement2;
                }
            }
        }
        return null;
    }
}