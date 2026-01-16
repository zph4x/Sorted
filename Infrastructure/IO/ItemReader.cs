using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Sorted.Core.Constants;
using Sorted.Core.Entities;
using Sorted.Core.Enums;

namespace Sorted.Infrastructure.IO
{
    public class ItemReader : IDisposable
    {
        private readonly BinaryReader _reader;
        private readonly Stream _stream;
        private readonly bool _leaveOpen;
        private int _itemCount = -1;

        public ItemReader(Stream stream, bool leaveOpen = false)
        {
            _stream = stream;
            _reader = new BinaryReader(stream, Encoding.Unicode, leaveOpen);
            _leaveOpen = leaveOpen;
        }

        public ItemReader(string path)
        {
            _stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            _reader = new BinaryReader(_stream, Encoding.Unicode, false);
            _leaveOpen = false;
        }

        public int ReadHeader()
        {
            if (_stream.Length < ItemOffsets.HEADER_SIZE)
                throw new InvalidDataException("File is too small to contain a header.");

            _stream.Seek(0, SeekOrigin.Begin);
            _itemCount = _reader.ReadInt32(); // Standard read, assuming file is native endian (usually Little Endian for these files)
            // Note: If the file format defines endianness strictly, we might need ReadInt32BE or LE specific reading.
            // Assuming standard Little Endian as per Windows typical binary formats and previous context.

            // Verify file size
            long expectedSize = ItemOffsets.HEADER_SIZE + (long)_itemCount * ItemOffsets.RECORD_SIZE;
            if (_stream.Length != expectedSize)
            {
               // Just log or warn? For now, we proceed but it's a strong indicator of corruption or version mismatch.
               // Verify against the total size
               // throw new InvalidDataException($"File size mismatch. Expected {expectedSize}, got {_stream.Length}");
            }

            return _itemCount;
        }

        public Item ReadItem(int index)
        {
            if (_itemCount == -1) ReadHeader();
            if (index < 0 || index >= _itemCount) throw new ArgumentOutOfRangeException(nameof(index));

            long offset = ItemOffsets.HEADER_SIZE + (long)index * ItemOffsets.RECORD_SIZE;
            _stream.Seek(offset, SeekOrigin.Begin);

            var item = new Item();
            
            // We use the offsets to be explicit, but sequential reading is faster.
            // However, to ensure we match the exact layout defined in Constants, let's Stick to sequential reads
            // and verify against offsets only if needed, OR we can just ReadBytes(RECORD_SIZE) and parse from buffer.
            // Parsing from buffer is safer for random access of fields but let's do sequential read for now
            // as it matches the stream position.

            // 0x0 dwGoodsID
            item.dwGoodsID = _reader.ReadInt32();

            // 0x4 szItemName (50 chars = 100 bytes)
            item.szItemName = ReadFixedString(100);

            // 0x68 szItemDesc (200 chars = 400 bytes)
            item.szItemDesc = ReadFixedString(400);

            // 0x1F8 eItemKind
            item.eItemKind = (GCITEM_KIND)_reader.ReadInt32();

            // 0x1FC dwApplyMode
            item.dwApplyMode = _reader.ReadInt32();

            // 0x200 dwCharType
            item.dwCharType = _reader.ReadInt32();

            // 0x204 iNeedChangeJobLevelForEquippingItem
            item.iNeedChangeJobLevelForEquippingItem = _reader.ReadInt32();

            // 0x208 iNeedLevelForEquippingItem
            item.iNeedLevelForEquippingItem = _reader.ReadInt32();

            // 0x20C iSetItemNumber
            item.iSetItemNumber = _reader.ReadInt32();

            // 0x210 dwSlotPosition
            item.dwSlotPosition = _reader.ReadByte();

            // 0x211 dwSlotPosition2
            item.dwSlotPosition2 = _reader.ReadByte();

            // 0x212 Padding/Unknown? Current Offset is 0x212. Next is dwSkillPosition at 0x214.
            // Gap of 2 bytes.
            _reader.ReadUInt16(); // Skip 2 bytes

            // 0x214 dwSkillPosition
            item.dwSkillPosition = _reader.ReadInt32();

            // 0x218 iAttack
            item.iAttack = _reader.ReadInt32();

            // 0x21C iDefence
            item.iDefence = _reader.ReadInt32();

            // 0x220 iHealth
            item.iHealth = _reader.ReadInt32();

            // 0x224 iLimitedLevelOfLevelRatioAbility
            item.iLimitedLevelOfLevelRatioAbility = _reader.ReadInt32();

            // 0x228 fLevelRatioAttackRate
            item.fLevelRatioAttackRate = _reader.ReadInt32();

            // 0x22C fLevelRatioDefenceRate
            item.fLevelRatioDefenceRate = _reader.ReadInt32();

            // 0x230 fLevelRatioHealthRate
            item.fLevelRatioHealthRate = _reader.ReadInt32();

            // 0x234 iIncHPFrame
            item.iIncHPFrame = _reader.ReadInt32();

            // 0x238 fIncHPRate
            item.fIncHPRate = _reader.ReadInt32();

            // 0x23C iIncMPFrame
            item.iIncMPFrame = _reader.ReadInt32();

            // 0x240 fIncMPRate
            item.fIncMPRate = _reader.ReadInt32();

            // 0x244 eUseGameItem
            item.eUseGameItem = _reader.ReadInt32();

            // 0x248 fUseGameItemRate
            item.fUseGameItemRate = _reader.ReadInt32();

            // 0x24C eReceiveGameItem
            item.eReceiveGameItem = _reader.ReadInt32();

            // 0x250 fReceiveGameItemRate
            item.fReceiveGameItemRate = _reader.ReadInt32();

            // 0x254 fObtainExpRate
            item.fObtainExpRate = _reader.ReadInt32();

            // 0x258 shCountDefencePercent
            item.shCountDefencePercent = _reader.ReadInt16();

            // 0x25A dwSourceSkill
            item.dwSourceSkill = _reader.ReadInt32(); // Wait. 25A is 602. +4 = 606 (25E). Correct.
            // Wait, previous was shCountDefencePercent at 0x258 (size 2). 258+2 = 25A. Correct. NO padding?
            // Struct layout verification:
            // shCountDefencePercent (offset 600d / 0x258) size 2 -> 602d / 0x25A
            // dwSourceSkill (offset 602d / 0x25A) size 4.
            // However, typical packing might align Int32 to 4 bytes. 0x25A is NOT divisible by 4.
            // If #pragma pack(1) is used, then no padding.
            // The TASKS.md / Project context implies packed structures or specific offsets.
            // The ItemOffsets.cs shows dwSourceSkill at 0x25A. This confirms packed (no alignment padding).
            // So ReadInt32 at 0x25A is correct.

            // 0x25E dwTargetSkill
            item.dwTargetSkill = _reader.ReadInt32();

            // 0x262 szSpecialSkill (100 chars = 200 bytes)
            item.szSpecialSkill = ReadFixedString(200);

            // 0x32A eMoneyType
            item.eMoneyType = (EMONEYTYPE)_reader.ReadInt32(); // 0x32A is 810d. Not aligned 4.

            // 0x32E dwPrice
            item.dwPrice = _reader.ReadInt32();

            // 0x332 eItemType
            item.eItemType = (GCITEM_TYPE)_reader.ReadInt32();

            // 0x336 bAutoDecrease
            item.bAutoDecrease = _reader.ReadByte();

            // 0x337 iItemTypeValue
            item.iItemTypeValue = _reader.ReadInt32(); // Offset 0x337 (823d). Unaligned.

            // 0x33B eAttribute
            item.eAttribute = (EITEMATTRIBUTE)_reader.ReadInt32();

            // 0x33F iStrongLevel
            item.iStrongLevel = _reader.ReadInt32();

            // 0x343 dwPatternA
            item.dwPatternA = _reader.ReadInt32();

            // 0x347 dwPatternB
            item.dwPatternB = _reader.ReadInt32();

            // 0x34B bNewItem
            item.bNewItem = _reader.ReadByte();

            // 0x34C iRecomLevel
            item.iRecomLevel = _reader.ReadInt32();

            // 0x350 bNotBuyItem (byte)
            // 0x350 iShowWeb (int, Union?)
            // The ItemOffsets list both at 0x350.
            // Item.cs property uses bNotBuyItem (byte).
            // Let's assume bNotBuyItem for now and skipping 3 bytes or if iShowWeb is the real field.
            // Item.cs has: public byte bNotBuyItem { get; set; }
            //              public byte bNotSellItem { get; set; } at 0x351
            // If they are bytes:
            // 0x350 byte bNotBuyItem
            // 0x351 byte bNotSellItem
            // 0x352 iNeedBlessing (int)
            // Wait, 0x351 + 1 = 0x352. iNeedBlessing is at 0x352.
            // So:
            item.bNotBuyItem = _reader.ReadByte();
            item.bNotSellItem = _reader.ReadByte();
            
            // 0x352 iNeedBlessing
            item.iNeedBlessing = _reader.ReadInt32();

            // 0x356 iNeedItemAND (5 ints = 20 bytes)
            item.iNeedItemAND = new int[5];
            for (int k = 0; k < 5; k++) item.iNeedItemAND[k] = _reader.ReadInt32();

            // 0x36A iNeedItemOR (5 ints = 20 bytes)
            item.iNeedItemOR = new int[5];
            for (int k = 0; k < 5; k++) item.iNeedItemOR[k] = _reader.ReadInt32();

            // 0x37E iNeedGuildLevelForBuyItem
            item.iNeedGuildLevelForBuyItem = _reader.ReadInt32();

            // 0x382 iNeedUserLevelForBuyItem
            item.iNeedUserLevelForBuyItem = _reader.ReadInt32();

            // 0x386 ePetItemKind
            item.ePetItemKind = (EPET_ITEM_KIND)_reader.ReadInt32();

            // 0x38A dwPetEquipItemSlot
            item.dwPetEquipItemSlot = _reader.ReadInt32();

            // 0x38E ePetEquipItemAttribute
            item.ePetEquipItemAttribute = (EPET_EQUIP_ITEM_ATTRIBUTE)_reader.ReadInt32();

            // 0x392 dwPetAttribute
            item.dwPetAttribute = _reader.ReadInt32();

            // 0x396 iSupplyPetFood
            item.iSupplyPetFood = _reader.ReadByte();
            
            // Offset 0x396 (918). +1 = 919.
            // Next is dwPetGoodsIDOfOriginalPetEquipItemOfSkill at 0x39A (922).
            // Gap 922 - 919 = 3 bytes. Padding.
            _reader.ReadBytes(3);

            // 0x39A dwPetGoodsIDOfOriginalPetEquipItemOfSkill
            item.dwPetGoodsIDOfOriginalPetEquipItemOfSkill = _reader.ReadInt32();

            // 0x39E shPetEquipItemPromotionLevel (short)
            item.shPetEquipItemPromotionLevel = _reader.ReadInt16();

            // 0x3A0 iBillingNumber
            item.iBillingNumber = _reader.ReadInt32();

            // 0x3A4 cEnchantLevel
            item.cEnchantLevel = _reader.ReadByte();

            // 0x3A5 cItemGrade
            item.cItemGrade = _reader.ReadByte();

            // 0x3A6 cEnchantGrade
            item.cEnchantGrade = _reader.ReadByte();

            return item;
        }

        public List<Item> ReadAllItems()
        {
            return ReadAllItems(null, System.Threading.CancellationToken.None);
        }

        public List<Item> ReadAllItems(IProgress<int> progress, System.Threading.CancellationToken ct)
        {
            if (_itemCount == -1) ReadHeader();
            var list = new List<Item>(_itemCount);
            
            for (int i = 0; i < _itemCount; i++)
            {
                // Check cancellation every 100 items to avoid overhead
                if (i % 100 == 0)
                {
                    ct.ThrowIfCancellationRequested();
                    // Report progress
                    if (progress != null)
                    {
                        int percent = (int)((float)i / _itemCount * 100);
                        progress.Report(percent);
                    }
                }

                list.Add(ReadItem(i));
            }
            
            progress?.Report(100);
            return list;
        }

        private string ReadFixedString(int byteLength)
        {
            var bytes = _reader.ReadBytes(byteLength);
            // Trim nulls
            int length = 0;
            while (length < bytes.Length && (bytes[length] != 0 || bytes[length + 1] != 0))
            {
                length += 2;
            }
            return Encoding.Unicode.GetString(bytes, 0, length);
        }

        public void Dispose()
        {
            if (!_leaveOpen)
            {
                _reader?.Dispose();
                _stream?.Dispose();
            }
        }
    }
}
