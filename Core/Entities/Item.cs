using System;
using Sorted.Core.Enums;
using Sorted.Core.Interfaces;

namespace Sorted.Core.Entities
{
    public class Item : IItem
    {
        public Item()
        {
            iNeedItemAND = new int[5];
            iNeedItemOR = new int[5];
        }

        public int dwGoodsID { get; set; }
        public string szItemName { get; set; }
        public string szItemDesc { get; set; }
        public GCITEM_KIND eItemKind { get; set; }
        public int dwApplyMode { get; set; }
        public int dwCharType { get; set; }
        public int iNeedChangeJobLevelForEquippingItem { get; set; }
        public int iNeedLevelForEquippingItem { get; set; }
        public int iSetItemNumber { get; set; }
        public byte dwSlotPosition { get; set; }
        public byte dwSlotPosition2 { get; set; }
        public int dwSkillPosition { get; set; }
        public int iAttack { get; set; }
        public int iDefence { get; set; }
        public int iHealth { get; set; }
        public int iLimitedLevelOfLevelRatioAbility { get; set; }
        public int fLevelRatioAttackRate { get; set; }
        public int fLevelRatioDefenceRate { get; set; }
        public int fLevelRatioHealthRate { get; set; }
        public int iIncHPFrame { get; set; }
        public int fIncHPRate { get; set; }
        public int iIncMPFrame { get; set; }
        public int fIncMPRate { get; set; }
        public int eUseGameItem { get; set; }
        public int fUseGameItemRate { get; set; }
        public int eReceiveGameItem { get; set; }
        public int fReceiveGameItemRate { get; set; }
        public int fObtainExpRate { get; set; }
        public short shCountDefencePercent { get; set; }
        public int dwSourceSkill { get; set; }
        public int dwTargetSkill { get; set; }
        public string szSpecialSkill { get; set; }
        public EMONEYTYPE eMoneyType { get; set; }
        public int dwPrice { get; set; }
        public GCITEM_TYPE eItemType { get; set; }
        public byte bAutoDecrease { get; set; }
        public int iItemTypeValue { get; set; }
        public EITEMATTRIBUTE eAttribute { get; set; }
        public int iStrongLevel { get; set; }
        public int dwPatternA { get; set; }
        public int dwPatternB { get; set; }
        public byte bNewItem { get; set; }
        public int iRecomLevel { get; set; }
        public byte bNotBuyItem { get; set; }
        public byte bNotSellItem { get; set; }
        public int iNeedBlessing { get; set; }
        public int[] iNeedItemAND { get; set; }
        public int[] iNeedItemOR { get; set; }
        public int iNeedGuildLevelForBuyItem { get; set; }
        public int iNeedUserLevelForBuyItem { get; set; }
        public EPET_ITEM_KIND ePetItemKind { get; set; }
        public int dwPetEquipItemSlot { get; set; }
        public EPET_EQUIP_ITEM_ATTRIBUTE ePetEquipItemAttribute { get; set; }
        public int dwPetAttribute { get; set; }
        public byte iSupplyPetFood { get; set; }
        public int dwPetGoodsIDOfOriginalPetEquipItemOfSkill { get; set; }
        public short shPetEquipItemPromotionLevel { get; set; }
        public int iBillingNumber { get; set; }
        public byte cEnchantLevel { get; set; }
        public byte cItemGrade { get; set; }
        public byte cEnchantGrade { get; set; }
    }
}
