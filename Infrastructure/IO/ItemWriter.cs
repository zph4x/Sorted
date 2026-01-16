using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Sorted.Core.Constants;
using Sorted.Core.Entities;
using Sorted.Core.Enums;

namespace Sorted.Infrastructure.IO
{
    public class ItemWriter : IDisposable
    {
        private readonly Stream _stream;
        private readonly BinaryWriter _writer;
        private readonly bool _leaveOpen;
        private readonly string _originalPath;

        public ItemWriter(Stream stream, bool leaveOpen = false)
        {
            _stream = stream;
            _writer = new BinaryWriter(stream, Encoding.Unicode, leaveOpen);
            _leaveOpen = leaveOpen;
        }

        public ItemWriter(string path)
        {
            _originalPath = path;
            // For now, we open a write stream to the temp file or the actual file?
            // "Safe bulk save via .tmp file" suggests Save() should handle the file dance.
            // But if we want to modify in-place using Seek, we need the actual file.
            // Let's support both. If path is provided, we can allow random access writing if file exists.
            
            // However, the requirement says "Implement safe bulk save via .tmp file + atomic replace".
            // It also says "Implement in-place field writing using Seek".
            
            // So:
            // 1. Constructor opens file in ReadWrite mode if it exists, or Create if not?
            // 2. Save() creates a NEW temp file, writes everything, then overwrites original.
            
            _stream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            _writer = new BinaryWriter(_stream, Encoding.Unicode, false);
            _leaveOpen = false;
        }

        public void WriteItem(Item item, int index)
        {
            // In-place writing
            long offset = ItemOffsets.HEADER_SIZE + (long)index * ItemOffsets.RECORD_SIZE;
            
            // Check if stream is big enough? If not, we can't random write past end unless we pad.
            // Assuming the file is already populated or we are appending sequentially.
            // But Seek request implies random access on existing file.
            
            if (_stream.Position != offset)
                _stream.Seek(offset, SeekOrigin.Begin);

            WriteItemFields(item);
        }

        // Helper to write fields
        private void WriteItemFields(Item item)
        {
            // 0x0 dwGoodsID
            _writer.Write(item.dwGoodsID);

            // 0x4 szItemName (200 bytes)
            WriteFixedString(item.szItemName, 200);

            // 0x68 szItemDesc (400 bytes)
            WriteFixedString(item.szItemDesc, 400);

            // 0x1F8 eItemKind
            _writer.Write((int)item.eItemKind);

            // 0x1FC dwApplyMode
            _writer.Write(item.dwApplyMode);

            // 0x200 dwCharType
            _writer.Write(item.dwCharType);

            // 0x204 iNeedChangeJobLevelForEquippingItem
            _writer.Write(item.iNeedChangeJobLevelForEquippingItem);

            // 0x208 iNeedLevelForEquippingItem
            _writer.Write(item.iNeedLevelForEquippingItem);

            // 0x20C iSetItemNumber
            _writer.Write(item.iSetItemNumber);

            // 0x210 dwSlotPosition
            _writer.Write(item.dwSlotPosition);

            // 0x211 dwSlotPosition2
            _writer.Write(item.dwSlotPosition2);

            // 0x212 Padding (2 bytes)
            _writer.Write((ushort)0);

            // 0x214 dwSkillPosition
            _writer.Write(item.dwSkillPosition);

            // 0x218 iAttack
            _writer.Write(item.iAttack);

            // 0x21C iDefence
            _writer.Write(item.iDefence);

            // 0x220 iHealth
            _writer.Write(item.iHealth);

            // 0x224 iLimitedLevelOfLevelRatioAbility
            _writer.Write(item.iLimitedLevelOfLevelRatioAbility);

            // 0x228 fLevelRatioAttackRate
            _writer.Write(item.fLevelRatioAttackRate);

            // 0x22C fLevelRatioDefenceRate
            _writer.Write(item.fLevelRatioDefenceRate);

            // 0x230 fLevelRatioHealthRate
            _writer.Write(item.fLevelRatioHealthRate);

            // 0x234 iIncHPFrame
            _writer.Write(item.iIncHPFrame);

            // 0x238 fIncHPRate
            _writer.Write(item.fIncHPRate);

            // 0x23C iIncMPFrame
            _writer.Write(item.iIncMPFrame);

            // 0x240 fIncMPRate
            _writer.Write(item.fIncMPRate);

            // 0x244 eUseGameItem
            _writer.Write(item.eUseGameItem);

            // 0x248 fUseGameItemRate
            _writer.Write(item.fUseGameItemRate);

            // 0x24C eReceiveGameItem
            _writer.Write(item.eReceiveGameItem);

            // 0x250 fReceiveGameItemRate
            _writer.Write(item.fReceiveGameItemRate);

            // 0x254 fObtainExpRate
            _writer.Write(item.fObtainExpRate);

            // 0x258 shCountDefencePercent
            _writer.Write(item.shCountDefencePercent);

            // 0x25A dwSourceSkill (4 bytes) - No padding before
            _writer.Write(item.dwSourceSkill);

            // 0x25E dwTargetSkill
            _writer.Write(item.dwTargetSkill);

            // 0x262 szSpecialSkill (200 bytes)
            WriteFixedString(item.szSpecialSkill, 200);

            // 0x32A eMoneyType
            _writer.Write((int)item.eMoneyType);

            // 0x32E dwPrice
            _writer.Write(item.dwPrice);

            // 0x332 eItemType
            _writer.Write((int)item.eItemType);

            // 0x336 bAutoDecrease
            _writer.Write(item.bAutoDecrease);

            // 0x337 iItemTypeValue
            _writer.Write(item.iItemTypeValue);

            // 0x33B eAttribute
            _writer.Write((int)item.eAttribute);

            // 0x33F iStrongLevel
            _writer.Write(item.iStrongLevel);

            // 0x343 dwPatternA
            _writer.Write(item.dwPatternA);

            // 0x347 dwPatternB
            _writer.Write(item.dwPatternB);

            // 0x34B bNewItem
            _writer.Write(item.bNewItem);

            // 0x34C iRecomLevel
            _writer.Write(item.iRecomLevel);

            // 0x350 bNotBuyItem
            _writer.Write(item.bNotBuyItem);

            // 0x351 bNotSellItem
            _writer.Write(item.bNotSellItem);

            // 0x352 iNeedBlessing
            _writer.Write(item.iNeedBlessing);

            // 0x356 iNeedItemAND
            for (int k = 0; k < 5; k++) _writer.Write(item.iNeedItemAND[k]);

            // 0x36A iNeedItemOR
            for (int k = 0; k < 5; k++) _writer.Write(item.iNeedItemOR[k]);

            // 0x37E iNeedGuildLevelForBuyItem
            _writer.Write(item.iNeedGuildLevelForBuyItem);

            // 0x382 iNeedUserLevelForBuyItem
            _writer.Write(item.iNeedUserLevelForBuyItem);

            // 0x386 ePetItemKind
            _writer.Write((int)item.ePetItemKind);

            // 0x38A dwPetEquipItemSlot
            _writer.Write(item.dwPetEquipItemSlot);

            // 0x38E ePetEquipItemAttribute
            _writer.Write((int)item.ePetEquipItemAttribute);

            // 0x392 dwPetAttribute
            _writer.Write(item.dwPetAttribute);

            // 0x396 iSupplyPetFood
            _writer.Write(item.iSupplyPetFood);

            // Padding 3 bytes
            _writer.Write((byte)0);
            _writer.Write((byte)0);
            _writer.Write((byte)0);

            // 0x39A dwPetGoodsIDOfOriginalPetEquipItemOfSkill
            _writer.Write(item.dwPetGoodsIDOfOriginalPetEquipItemOfSkill);

            // 0x39E shPetEquipItemPromotionLevel
            _writer.Write(item.shPetEquipItemPromotionLevel);

            // 0x3A0 iBillingNumber
            _writer.Write(item.iBillingNumber);

            // 0x3A4 cEnchantLevel
            _writer.Write(item.cEnchantLevel);

            // 0x3A5 cItemGrade
            _writer.Write(item.cItemGrade);

            // 0x3A6 cEnchantGrade
            _writer.Write(item.cEnchantGrade);
        }

        private void WriteFixedString(string str, int byteLength)
        {
            var bytes = new byte[byteLength];
            if (!string.IsNullOrEmpty(str))
            {
                var strBytes = Encoding.Unicode.GetBytes(str);
                // Clamp to byteLength
                int copyLen = Math.Min(strBytes.Length, byteLength);
                Array.Copy(strBytes, bytes, copyLen);
            }
            // Zeros are already there by default allocation
            _writer.Write(bytes);
        }

        public void Save(List<Item> items)
        {
            if (string.IsNullOrEmpty(_originalPath))
                throw new InvalidOperationException("Cannot perform safe save without a valid file path.");

            string tempPath = _originalPath + ".tmp";
            using (var tempStream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var tempWriter = new BinaryWriter(tempStream, Encoding.Unicode))
            {
                // Write Header
                tempWriter.Write(items.Count);
                // Padding for header if needed? Header size is 8.
                // read method: ReadInt32() then check size.
                // "HEADER_SIZE = 0x08".
                // 4 bytes count + 4 bytes padding?
                tempWriter.Write(0); // Padding to reach 8 bytes

                // Write items using the same logic, but we need to duplicate WriteItemFields or make it static/internal helper.
                // Refactored to private WriteItemFields above, but it uses _writer. 
                // We should make a helper that takes a BinaryWriter.
                
                // Let's create a temporary ItemWriter for the temp stream to reuse code
                // Or just refactor WriteItemFields to take a BinaryWriter.
                // Refactoring is cleaner.
                
                foreach (var item in items)
                {
                   WriteItemFieldsToWriter(item, tempWriter);
                }
            }

            // Dispose current stream/writer to release lock on original file
            Dispose();

            // Atomic Replace
            if (File.Exists(_originalPath))
            {
                string backupPath = _originalPath + ".bak";
                if (File.Exists(backupPath)) File.Delete(backupPath);
                File.Move(_originalPath, backupPath);
            }
            File.Move(tempPath, _originalPath);
        }

        private void WriteItemFieldsToWriter(Item item, BinaryWriter writer)
        {
             // 0x0 dwGoodsID
            writer.Write(item.dwGoodsID);

            // 0x4 szItemName (200 bytes)
            WriteFixedStringToWriter(item.szItemName, 200, writer);

            // 0x68 szItemDesc (400 bytes)
            WriteFixedStringToWriter(item.szItemDesc, 400, writer);

            // 0x1F8 eItemKind
            writer.Write((int)item.eItemKind);

            // 0x1FC dwApplyMode
            writer.Write(item.dwApplyMode);

            // 0x200 dwCharType
            writer.Write(item.dwCharType);

            // 0x204 iNeedChangeJobLevelForEquippingItem
            writer.Write(item.iNeedChangeJobLevelForEquippingItem);

            // 0x208 iNeedLevelForEquippingItem
            writer.Write(item.iNeedLevelForEquippingItem);

            // 0x20C iSetItemNumber
            writer.Write(item.iSetItemNumber);

            // 0x210 dwSlotPosition
            writer.Write(item.dwSlotPosition);

            // 0x211 dwSlotPosition2
            writer.Write(item.dwSlotPosition2);

            // 0x212 Padding (2 bytes)
            writer.Write((ushort)0);

            // 0x214 dwSkillPosition
            writer.Write(item.dwSkillPosition);

            // 0x218 iAttack
            writer.Write(item.iAttack);

            // 0x21C iDefence
            writer.Write(item.iDefence);

            // 0x220 iHealth
            writer.Write(item.iHealth);

            // 0x224 iLimitedLevelOfLevelRatioAbility
            writer.Write(item.iLimitedLevelOfLevelRatioAbility);

            // 0x228 fLevelRatioAttackRate
            writer.Write(item.fLevelRatioAttackRate);

            // 0x22C fLevelRatioDefenceRate
            writer.Write(item.fLevelRatioDefenceRate);

            // 0x230 fLevelRatioHealthRate
            writer.Write(item.fLevelRatioHealthRate);

            // 0x234 iIncHPFrame
            writer.Write(item.iIncHPFrame);

            // 0x238 fIncHPRate
            writer.Write(item.fIncHPRate);

            // 0x23C iIncMPFrame
            writer.Write(item.iIncMPFrame);

            // 0x240 fIncMPRate
            writer.Write(item.fIncMPRate);

            // 0x244 eUseGameItem
            writer.Write(item.eUseGameItem);

            // 0x248 fUseGameItemRate
            writer.Write(item.fUseGameItemRate);

            // 0x24C eReceiveGameItem
            writer.Write(item.eReceiveGameItem);

            // 0x250 fReceiveGameItemRate
            writer.Write(item.fReceiveGameItemRate);

            // 0x254 fObtainExpRate
            writer.Write(item.fObtainExpRate);

            // 0x258 shCountDefencePercent
            writer.Write(item.shCountDefencePercent);

            // 0x25A dwSourceSkill (4 bytes)
            writer.Write(item.dwSourceSkill);

            // 0x25E dwTargetSkill
            writer.Write(item.dwTargetSkill);

            // 0x262 szSpecialSkill (200 bytes)
            WriteFixedStringToWriter(item.szSpecialSkill, 200, writer);

            // 0x32A eMoneyType
            writer.Write((int)item.eMoneyType);

            // 0x32E dwPrice
            writer.Write(item.dwPrice);

            // 0x332 eItemType
            writer.Write((int)item.eItemType);

            // 0x336 bAutoDecrease
            writer.Write(item.bAutoDecrease);

            // 0x337 iItemTypeValue
            writer.Write(item.iItemTypeValue);

            // 0x33B eAttribute
            writer.Write((int)item.eAttribute);

            // 0x33F iStrongLevel
            writer.Write(item.iStrongLevel);

            // 0x343 dwPatternA
            writer.Write(item.dwPatternA);

            // 0x347 dwPatternB
            writer.Write(item.dwPatternB);

            // 0x34B bNewItem
            writer.Write(item.bNewItem);

            // 0x34C iRecomLevel
            writer.Write(item.iRecomLevel);

            // 0x350 bNotBuyItem
            writer.Write(item.bNotBuyItem);

            // 0x351 bNotSellItem
            writer.Write(item.bNotSellItem);

            // 0x352 iNeedBlessing
            writer.Write(item.iNeedBlessing);

            // 0x356 iNeedItemAND
            for (int k = 0; k < 5; k++) writer.Write(item.iNeedItemAND[k]);

            // 0x36A iNeedItemOR
            for (int k = 0; k < 5; k++) writer.Write(item.iNeedItemOR[k]);

            // 0x37E iNeedGuildLevelForBuyItem
            writer.Write(item.iNeedGuildLevelForBuyItem);

            // 0x382 iNeedUserLevelForBuyItem
            writer.Write(item.iNeedUserLevelForBuyItem);

            // 0x386 ePetItemKind
            writer.Write((int)item.ePetItemKind);

            // 0x38A dwPetEquipItemSlot
            writer.Write(item.dwPetEquipItemSlot);

            // 0x38E ePetEquipItemAttribute
            writer.Write((int)item.ePetEquipItemAttribute);

            // 0x392 dwPetAttribute
            writer.Write(item.dwPetAttribute);

            // 0x396 iSupplyPetFood
            writer.Write(item.iSupplyPetFood);

            // Padding 3 bytes
            writer.Write((byte)0);
            writer.Write((byte)0);
            writer.Write((byte)0);

            // 0x39A dwPetGoodsIDOfOriginalPetEquipItemOfSkill
            writer.Write(item.dwPetGoodsIDOfOriginalPetEquipItemOfSkill);

            // 0x39E shPetEquipItemPromotionLevel
            writer.Write(item.shPetEquipItemPromotionLevel);

            // 0x3A0 iBillingNumber
            writer.Write(item.iBillingNumber);

            // 0x3A4 cEnchantLevel
            writer.Write(item.cEnchantLevel);

            // 0x3A5 cItemGrade
            writer.Write(item.cItemGrade);

            // 0x3A6 cEnchantGrade
            writer.Write(item.cEnchantGrade);
        }

        private void WriteFixedStringToWriter(string str, int byteLength, BinaryWriter writer)
        {
            var bytes = new byte[byteLength];
            if (!string.IsNullOrEmpty(str))
            {
                var strBytes = Encoding.Unicode.GetBytes(str);
                int copyLen = Math.Min(strBytes.Length, byteLength);
                Array.Copy(strBytes, bytes, copyLen);
            }
            writer.Write(bytes);
        }

        public void Dispose()
        {
            if (!_leaveOpen)
            {
                _writer?.Dispose();
                _stream?.Dispose();
            }
        }
    }
}
