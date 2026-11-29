using System;
using System.Collections.Generic;
using System.Reflection;
using Education.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.Core;
using TaleWorlds.Core.ImageIdentifiers;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace Education.Behaviors;

// EDU-FEATURE: Smiths sell unlocks for weapon parts you have not learned yet; Trade, Smithing and Charm lower the price | gate: always
public partial class EducationBehaviour : CampaignBehaviorBase
{
    private const string CraftingOpenPartMethodName = "OpenPart";   // private CraftingCampaignBehavior.OpenPart(piece, template, bool)
    private const int CraftingOpenPartParameterCount = 3;
    private const int WeaponPartsMaxSelectable = 100;               // trade window selection limit
    private const string WeaponPartNameEllipsis = "..";

    private bool ProperWeaponPartsSeller()
    {
        CharacterObject co = CharacterObject.OneToOneConversationCharacter;
        if (co == null) return false;
        if (co.Occupation == Occupation.Blacksmith || co.Occupation == Occupation.Armorer || co.Occupation == Occupation.Weaponsmith) return true;
        return false;
    }

    private bool HasWeaponPartsToTrade()
    {
        // offers are not saved; fill them on the first smith talk after start/load instead of waiting a day
        if (_currentWeaponPartsInventory == null) RefreshWeaponPartsCurrentInventory();
        if (_currentWeaponPartsInventory == null) return false;
        if (_currentWeaponPartsInventory.Count == 0) return false;
        return true;
    }

    private void OpenWeaponPartsTrade()
    {

        List<InquiryElement> list = new();

        GameTexts.SetVariable("GOLD_ICON", "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"2\">");

        // format list
        foreach (CraftingPiece craftingPiece in _currentWeaponPartsInventory)
        {
            CraftingPiece p = craftingPiece;

            string pieceName = p.Name.ToString();
            if (pieceName.Length > EducationBalance.WeaponPartNameMaxLength) pieceName = pieceName.Substring(0, EducationBalance.WeaponPartNameMaxLength - WeaponPartNameEllipsis.Length) + WeaponPartNameEllipsis;

            string itemName = "{PieceName}{NewLine}Tier: {PieceTier}   {PieceCost}{GOLD_ICON}";
            itemName = itemName.Replace("{PieceType}", p.PieceType.Description()).Replace("{PieceTier}", Common.ToRoman(p.PieceTier).ToString()).Replace("{PieceName}", pieceName).Replace("{PieceCost}", this.GetWeaponPartPriceToUnlock(p).ToString()).Replace("{NewLine}", "\n");

            string itemNameTO = new TextObject(itemName, null).ToString();

            string itemHint = "{PieceName}{NewLine}[{PieceType}]   Tier: {PieceTier}   {PieceCost}{GOLD_ICON}";
            itemHint = itemHint.Replace("{PieceType}", p.PieceType.Description()).Replace("{PieceTier}", Common.ToRoman(p.PieceTier).ToString()).Replace("{PieceName}", p.Name.ToString()).Replace("{PieceCost}", this.GetWeaponPartPriceToUnlock(p).ToString()).Replace("{NewLine}", "\n");

            string hint = new TextObject(itemHint, null).ToString();
            bool activeItem = true;

            list.Add(new InquiryElement(craftingPiece, itemNameTO, new CraftingPieceImageIdentifier(craftingPiece, ""), activeItem, hint));
        }

        MultiSelectionInquiryData data = new(new TextObject(Texts.Ids.SelectWhatPartsTo).ToString(), "",
        list, true, 0, WeaponPartsMaxSelectable, new TextObject(Texts.Ids.Select).ToString(), new TextObject(Texts.Ids.Leave).ToString(), (List<InquiryElement> list) => {

            // what we do with selected items
            
            int totalPrice = 0;
            
            // count total price
            foreach (InquiryElement inquiryElement in list)
            {
                if (inquiryElement != null && inquiryElement.Identifier != null)
                {
                    CraftingPiece? craftingPiece = inquiryElement.Identifier as CraftingPiece;
                    if (craftingPiece != null)
                    {
                        int price = GetWeaponPartPriceToUnlock(craftingPiece);
                        totalPrice += price;

                        TextObject msg = new TextObject(Texts.Ids.Selected);
                        msg.SetTextVariable("PIECE_NAME", craftingPiece.Name.ToString());
                        msg.SetTextVariable("PRICE", price);
                        EducationMessages.ShowGrey(msg.ToString());
                    }
                }
            }

            // gold check
            if (totalPrice > Hero.MainHero.Gold)
            {
                TextObject msg = new TextObject(Texts.Ids.YouDontHaveEnough);
                msg.SetTextVariable("PRICE", totalPrice);
                EducationMessages.ShowAlert(msg.ToString());
            } else
            {
                // deduct gold
                GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, -1 * totalPrice, false);

                // all good, can purchase
                foreach (InquiryElement inquiryElement in list)
                {
                    if (inquiryElement != null && inquiryElement.Identifier != null)
                    {
                        CraftingPiece? craftingPiece = inquiryElement.Identifier as CraftingPiece;
                        if (craftingPiece != null)
                        {
                            // learn the part
                            this.OpenPart(craftingPiece);

                            // remove from the sale list
                            this._currentWeaponPartsInventory.Remove(craftingPiece);
                        }
                    }
                }
            }

        }, (List<InquiryElement> list) => { }, "");

        MBInformationManager.ShowMultiSelectionInquiry(data);
    }

    public void OpenPart(CraftingPiece selectedPiece)
    {
        ICraftingCampaignBehavior? craftingBehavior = Campaign.Current.GetCampaignBehavior<ICraftingCampaignBehavior>();
        MethodInfo? dynMethod = craftingBehavior?.GetType().GetMethod(CraftingOpenPartMethodName, BindingFlags.Instance | BindingFlags.NonPublic);

        if (craftingBehavior == null || dynMethod == null)
        {
            EducationMessages.ShowRed(Texts.Ids.EducationUnableToCall);
            return;
        }

        int parameters = dynMethod.GetParameters().Length;

        if (parameters == CraftingOpenPartParameterCount)
        {
            foreach (CraftingTemplate craftingTemplate in CraftingTemplate.All)
            {
                dynMethod.Invoke(craftingBehavior, new object[]
                {
                    selectedPiece,
                    craftingTemplate,
                    false
                });
            }
        }
        else
        {
            EducationMessages.ShowRed(Texts.Ids.EducationUnableToCall);
        }
        
    }

    public void RefreshWeaponPartsCurrentInventory()
    {
        this.RefreshLockedWeaponParts();

        // list of parts that hero has enough money to purchase
        List<CraftingPiece> myList = new List<CraftingPiece>();
        for (int i = 0; i < this._lockedWeaponParts.Count; i++)
        {
            CraftingPiece piece = this._lockedWeaponParts[i];
            if (this.GetWeaponPartPriceToUnlock(piece) < Hero.MainHero.Gold) myList.Add(piece);
        }

        this._currentWeaponPartsInventory = new List<CraftingPiece>();

        Random r = new Random(DateTime.Now.Millisecond);
        for (int i = 0; i < EducationBalance.WeaponPartsMaxOffers; i++)
        {
            if (myList.Count == 0) break;

            int num = r.Next(myList.Count);
            this._currentWeaponPartsInventory.Add(myList[num]);
            myList.Remove(myList[num]);
        }
    }

    public void RefreshLockedWeaponParts()
    {
        // get locked parts
        this._lockedWeaponParts = new List<CraftingPiece>();
        MBReadOnlyList<CraftingPiece> allPieces = CraftingPiece.All;
        for (int i = 0; i < allPieces.Count; i++)
        {
            CraftingPiece piece = allPieces[i];
            if (!piece.IsGivenByDefault && !CraftingPieceIsOpened(piece)) this._lockedWeaponParts.Add(piece);
        }
    }

    bool CraftingPieceIsOpened(CraftingPiece piece)
    {
        ICraftingCampaignBehavior craftingBehavior = Campaign.Current.GetCampaignBehavior<ICraftingCampaignBehavior>();
        MBReadOnlyList<CraftingTemplate> templates = CraftingTemplate.All;
        for (int i = 0; i < templates.Count; i++)
        {
            if (craftingBehavior.IsOpened(piece, templates[i])) return true;
        }
        return false;
    }

    private int GetWeaponPartPriceToUnlock(CraftingPiece p)
    {
        int priceToUnlock = 0;
        int basePrice = EducationBalance.WeaponPartPriceDefault;

        switch (p.PieceTier)
        {
            case 1: basePrice = EducationBalance.WeaponPartPriceTier1; break;
            case 2: basePrice = EducationBalance.WeaponPartPriceTier2; break;
            case 3: basePrice = EducationBalance.WeaponPartPriceTier3; break;
            case 4: basePrice = EducationBalance.WeaponPartPriceTier4; break;
            case 5: basePrice = EducationBalance.WeaponPartPriceTier5; break;
        }

        int tradeSkillValue = Hero.MainHero.GetSkillValue(DefaultSkills.Trade);
        int smithSkillValue = Hero.MainHero.GetSkillValue(DefaultSkills.Crafting);
        int charmSkillValue = Hero.MainHero.GetSkillValue(DefaultSkills.Charm);

        if (tradeSkillValue > EducationBalance.WeaponPartDiscountSkillCap) tradeSkillValue = EducationBalance.WeaponPartDiscountSkillCap;
        if (smithSkillValue > EducationBalance.WeaponPartDiscountSkillCap) smithSkillValue = EducationBalance.WeaponPartDiscountSkillCap;
        if (charmSkillValue > EducationBalance.WeaponPartDiscountSkillCap) charmSkillValue = EducationBalance.WeaponPartDiscountSkillCap;

        float tradeDiscount = (float)tradeSkillValue / EducationBalance.WeaponPartDiscountSkillPerPercent;
        float smithDiscount = (float)smithSkillValue / EducationBalance.WeaponPartDiscountSkillPerPercent;
        float charmDiscount = (float)charmSkillValue / EducationBalance.WeaponPartDiscountSkillPerPercent;

        float totalDiscount = (float)tradeDiscount + (float)smithDiscount + (float)charmDiscount;

        priceToUnlock = (int)((float)basePrice / EducationBalance.WeaponPartFullPricePercent * (EducationBalance.WeaponPartFullPricePercent - totalDiscount));

        if (!_bannerKingsActive) priceToUnlock /= EducationBalance.WeaponPartPriceDivisorWithoutBannerKings; // lower prices if not BK

        return priceToUnlock;
    }

}
