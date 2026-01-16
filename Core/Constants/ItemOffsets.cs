namespace Sorted.Core.Constants
{
    public static class ItemOffsets
    {
        public const int RECORD_SIZE = 935; // 0x3A7
        public const int HEADER_SIZE = 0x08;

        public const int dwGoodsID = 0x0;
        public const int szItemName = 0x4;
        public const int szItemDesc = 0x68;
        public const int eItemKind = 0x1F8;
        public const int dwApplyMode = 0x1FC;
        public const int dwCharType = 0x200;
        public const int iNeedChangeJobLevelForEquippingItem = 0x204;
        public const int iNeedLevelForEquippingItem = 0x208;
        public const int iSetItemNumber = 0x20C;
        public const int dwSlotPosition = 0x210;
        public const int dwSlotPosition2 = 0x211;
        public const int dwSkillPosition = 0x214;
        public const int iAttack = 0x218;
        public const int iDefence = 0x21C;
        public const int iHealth = 0x220;
        public const int iLimitedLevelOfLevelRatioAbility = 0x224;
        public const int fLevelRatioAttackRate = 0x228;
        public const int fLevelRatioDefenceRate = 0x22C;
        public const int fLevelRatioHealthRate = 0x230;
        public const int iIncHPFrame = 0x234;
        public const int fIncHPRate = 0x238;
        public const int iIncMPFrame = 0x23C;
        public const int fIncMPRate = 0x240;
        public const int eUseGameItem = 0x244;
        public const int fUseGameItemRate = 0x248;
        public const int eReceiveGameItem = 0x24C;
        public const int fReceiveGameItemRate = 0x250;
        public const int fObtainExpRate = 0x254;
        public const int shCountDefencePercent = 0x258;
        public const int dwSourceSkill = 0x25A;
        public const int dwTargetSkill = 0x25E;
        public const int szSpecialSkill = 0x262; // Note: Project.md says int32 for this but name suggests string? Table says int32. Sticking to int32/offset.
        // Wait, offset 0x262 to 0x32A is 200 bytes (0xC8). szSpecialSkill as int32 would be 4 bytes. 
        // Let's re-read the table carefully for szSpecialSkill. 
        // 0x262 | 4 | szSpecialSkill | int32 | Special skill ID
        // The gap is big: 0x32A - 0x266 = 0xC4 (196 bytes). 
        // 196 + 4 = 200 bytes. This matches String size (100 wchars).
        // Maybe szSpecialSkill IS a string 0x262 to 0x32A?
        // "sz" prefix usually means string.
        // The table says "szSpecialSkill | int32". This is contradictory.
        // Given the gap is 200 bytes (which matches Name and Desc length), I suspect it's a string.
        // But the type in table says int32.
        // Let's look at the gap calculation:
        // 0x262 starts szSpecialSkill. Next is eMoneyType at 0x32A.
        // 0x32A - 0x262 = 200 (decimal). 
        // 200 bytes = 100 chars (UTF-16).
        // It is DEFINITELY a string. Table type "int32" is likely a typo in the PRD, or "Special skill ID" description is misleading or it's a string representation of ID.
        // I will assume it is a string offset 200 bytes long based on "sz" prefix and the gap size.
        
        public const int eMoneyType = 0x32A;
        public const int dwPrice = 0x32E;
        public const int eItemType = 0x332;
        public const int bAutoDecrease = 0x336;
        public const int iItemTypeValue = 0x337;
        public const int eAttribute = 0x33B;
        public const int iStrongLevel = 0x33F;
        public const int dwPatternA = 0x343;
        public const int dwPatternB = 0x347;
        public const int bNewItem = 0x34B;
        public const int iRecomLevel = 0x34C;
        public const int bNotBuyItem = 0x350;
        public const int iShowWeb = 0x350; // Overlaps
        public const int bNotSellItem = 0x351;
        public const int iNeedBlessing = 0x352;
        public const int iNeedItemAND = 0x356;
        public const int iNeedItemOR = 0x36A;
        public const int iNeedGuildLevelForBuyItem = 0x37E;
        public const int iNeedUserLevelForBuyItem = 0x382;
        public const int ePetItemKind = 0x386;
        public const int dwPetEquipItemSlot = 0x38A;
        public const int ePetEquipItemAttribute = 0x38E;
        public const int dwPetAttribute = 0x392;
        public const int iSupplyPetFood = 0x396;
        public const int dwPetGoodsIDOfOriginalPetEquipItemOfSkill = 0x39A;
        public const int shPetEquipItemPromotionLevel = 0x39E;
        public const int iBillingNumber = 0x3A0;
        public const int cEnchantLevel = 0x3A4;
        public const int cItemGrade = 0x3A5;
        public const int cEnchantGrade = 0x3A6;
        // Total size check: 0x3A6 + 1 = 0x3A7 = 935. Correct.
    }
}
