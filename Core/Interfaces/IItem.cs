using System;
using Sorted.Core.Enums;

namespace Sorted.Core.Interfaces
{
    public interface IItem
    {
        int dwGoodsID { get; set; }
        string szItemName { get; set; }
        string szItemDesc { get; set; }
        GCITEM_KIND eItemKind { get; set; }
        int dwApplyMode { get; set; }
        int dwCharType { get; set; }
        int iNeedChangeJobLevelForEquippingItem { get; set; }
        int iNeedLevelForEquippingItem { get; set; }
        int iSetItemNumber { get; set; }
        byte dwSlotPosition { get; set; }
        byte dwSlotPosition2 { get; set; }
        int dwSkillPosition { get; set; }
        int iAttack { get; set; }
        int iDefence { get; set; }
        int iHealth { get; set; }
        int iLimitedLevelOfLevelRatioAbility { get; set; }
        int fLevelRatioAttackRate { get; set; }
        int fLevelRatioDefenceRate { get; set; }
        int fLevelRatioHealthRate { get; set; }
        int iIncHPFrame { get; set; }
        int fIncHPRate { get; set; }
        int iIncMPFrame { get; set; }
        int fIncMPRate { get; set; }
        int eUseGameItem { get; set; }
        int fUseGameItemRate { get; set; }
        int eReceiveGameItem { get; set; }
        int fReceiveGameItemRate { get; set; }
        int fObtainExpRate { get; set; }
        short shCountDefencePercent { get; set; }
        int dwSourceSkill { get; set; }
        int dwTargetSkill { get; set; }
        string szSpecialSkill { get; set; } // int32 in table but size implies string
        EMONEYTYPE eMoneyType { get; set; }
        int dwPrice { get; set; }
        GCITEM_TYPE eItemType { get; set; }
        byte bAutoDecrease { get; set; }
        int iItemTypeValue { get; set; }
        EITEMATTRIBUTE eAttribute { get; set; }
        int iStrongLevel { get; set; }
        int dwPatternA { get; set; }
        int dwPatternB { get; set; }
        byte bNewItem { get; set; }
        int iRecomLevel { get; set; }
        byte bNotBuyItem { get; set; }
        byte bNotSellItem { get; set; }
        int iNeedBlessing { get; set; }
        int[] iNeedItemAND { get; set; } // Size 5
        int[] iNeedItemOR { get; set; }  // Size 5
        int iNeedGuildLevelForBuyItem { get; set; }
        int iNeedUserLevelForBuyItem { get; set; }
        EPET_ITEM_KIND ePetItemKind { get; set; }
        int dwPetEquipItemSlot { get; set; }
        EPET_EQUIP_ITEM_ATTRIBUTE ePetEquipItemAttribute { get; set; }
        int dwPetAttribute { get; set; }
        byte iSupplyPetFood { get; set; }
        int dwPetGoodsIDOfOriginalPetEquipItemOfSkill { get; set; }
        short shPetEquipItemPromotionLevel { get; set; }
        int iBillingNumber { get; set; }
        byte cEnchantLevel { get; set; }
        byte cItemGrade { get; set; }
        byte cEnchantGrade { get; set; }
    }
}
