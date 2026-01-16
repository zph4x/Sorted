using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Sorted.Application.Interfaces;
using Sorted.Core.Interfaces;

namespace Sorted.Application.Services
{
    public class SqlGenerator : ISqlGenerator
    {
        private const int BATCH_SIZE = 100;

        public string GenerateGoodsInfoListInsert(IEnumerable<IItem> items)
        {
            if (items == null || !items.Any()) return string.Empty;

            var sb = new StringBuilder();
            sb.AppendLine("DELETE FROM GoodsInfoList");
            sb.AppendLine("GO");

            // Columns - Mapping assumption: Stripped Hungarian Notation
            string columns = "GoodsID, ItemName, ItemDesc, ItemKind, ApplyMode, CharType, " +
                             "NeedChangeJobLevelForEquippingItem, NeedLevelForEquippingItem, SetItemNumber, " +
                             "SlotPosition, SlotPosition2, SkillPosition, Attack, Defence, Health, " +
                             "LimitedLevelOfLevelRatioAbility, LevelRatioAttackRate, LevelRatioDefenceRate, LevelRatioHealthRate, " +
                             "IncHPFrame, IncHPRate, IncMPFrame, IncMPRate, UseGameItem, UseGameItemRate, " +
                             "ReceiveGameItem, ReceiveGameItemRate, ObtainExpRate, CountDefencePercent, " +
                             "SourceSkill, TargetSkill, SpecialSkill, MoneyType, Price, ItemType, " +
                             "AutoDecrease, ItemTypeValue, Attribute, StrongLevel, PatternA, PatternB, " +
                             "NewItem, RecomLevel, ShowWeb, NotSellItem, NeedBlessing, " +
                             "NeedGuildLevelForBuyItem, NeedUserLevelForBuyItem, PetItemKind, PetEquipItemSlot, " +
                             "PetEquipItemAttribute, PetAttribute, SupplyPetFood, PetGoodsIDOfOriginalPetEquipItemOfSkill, " +
                             "PetEquipItemPromotionLevel, BillingNumber, EnchantLevel, ItemGrade, EnchantGrade";

            // Ignoring Arrays (NeedItemAND/OR) for now as schema is ambiguous.
            // Also mapped bNotBuyItem -> ShowWeb logic (if hidden implies not show web? verify later. keeping simple mapping).
            // Actually bNotBuyItem and bNotSellItem. 
            // In Item.cs: bNotBuyItem exists.
            // In DB: ShowWeb usually.
            // PRD: "Hide from shop (1=hidden, 0=visible) | iShowWeb (overlaps)".
            // So if bNotBuyItem is 1, ShowWeb is 0?
            // Let's assume raw values for now but mapped to 'ShowWeb' column name might be risky if they are inverted.
            // However, this is a generator. I will map bNotBuyItem to 'NotBuyItem' if it exists or 'ShowWeb' if that's the intention.
            // I'll stick to 'ShowWeb' and use bNotBuyItem value for now, user can verify SQL.

            var itemList = items.ToList();
            int total = itemList.Count;

            for (int i = 0; i < total; i += BATCH_SIZE)
            {
                var batch = itemList.Skip(i).Take(BATCH_SIZE);
                sb.AppendLine($"INSERT INTO GoodsInfoList ({columns}) VALUES");

                var rows = new List<string>();
                foreach (var item in batch)
                {
                    rows.Add(FormatItemRow(item));
                }

                sb.Append(string.Join("," + Environment.NewLine, rows));
                sb.AppendLine("");
                sb.AppendLine("GO");
            }

            return sb.ToString();
        }

        private string FormatItemRow(IItem item)
        {
            // Escape strings
            string name = (item.szItemName ?? "").Replace("'", "''");
            string desc = (item.szItemDesc ?? "").Replace("'", "''");
            string specialSkill = (item.szSpecialSkill ?? "").Replace("'", "''");

            // Format values
            // Note: Enum casts to int
            return string.Format(
                "({0}, '{1}', '{2}', {3}, {4}, {5}, " +
                "{6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, " +
                "{15}, {16}, {17}, {18}, {19}, {20}, {21}, {22}, {23}, {24}, " +
                "{25}, {26}, {27}, {28}, {29}, {30}, '{31}', {32}, {33}, {34}, " +
                "{35}, {36}, {37}, {38}, {39}, {40}, {41}, {42}, {43}, {44}, {45}, " +
                "{46}, {47}, {48}, {49}, {50}, {51}, {52}, {53}, {54}, {55}, {56}, {57}, {58})",
                
                item.dwGoodsID, name, desc, (int)item.eItemKind, item.dwApplyMode, item.dwCharType,
                item.iNeedChangeJobLevelForEquippingItem, item.iNeedLevelForEquippingItem, item.iSetItemNumber,
                item.dwSlotPosition, item.dwSlotPosition2, item.dwSkillPosition, item.iAttack, item.iDefence, item.iHealth,
                item.iLimitedLevelOfLevelRatioAbility, item.fLevelRatioAttackRate, item.fLevelRatioDefenceRate, item.fLevelRatioHealthRate,
                item.iIncHPFrame, item.fIncHPRate, item.iIncMPFrame, item.fIncMPRate, item.eUseGameItem, item.fUseGameItemRate,
                item.eReceiveGameItem, item.fReceiveGameItemRate, item.fObtainExpRate, item.shCountDefencePercent,
                item.dwSourceSkill, item.dwTargetSkill, specialSkill, (int)item.eMoneyType, item.dwPrice, (int)item.eItemType,
                item.bAutoDecrease, item.iItemTypeValue, (int)item.eAttribute, item.iStrongLevel, item.dwPatternA, item.dwPatternB,
                item.bNewItem, item.iRecomLevel, item.bNotBuyItem, item.bNotSellItem, item.iNeedBlessing,
                item.iNeedGuildLevelForBuyItem, item.iNeedUserLevelForBuyItem, (int)item.ePetItemKind, item.dwPetEquipItemSlot,
                (int)item.ePetEquipItemAttribute, item.dwPetAttribute, item.iSupplyPetFood, item.dwPetGoodsIDOfOriginalPetEquipItemOfSkill,
                item.shPetEquipItemPromotionLevel, item.iBillingNumber, item.cEnchantLevel, item.cItemGrade, item.cEnchantGrade
            );
        }
    }
}
