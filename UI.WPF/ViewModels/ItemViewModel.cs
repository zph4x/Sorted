using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Windows.Media;
using Sorted.Core.Entities;
using Sorted.Core.Enums;
using Sorted.UI.WPF.Mvvm;

namespace Sorted.UI.WPF.ViewModels
{
    public class ItemViewModel : ViewModelBase, IEditableObject
    {
        private readonly Item _item;
        private Item? _backupItem;
        private bool _inTransaction;

        public ItemViewModel(Item item)
        {
            _item = item ?? throw new ArgumentNullException(nameof(item));
        }

        public Item Item => _item;

        // Basic Properties Mapping
        public int GoodsId
        {
            get => _item.dwGoodsID;
            set
            {
                if (_item.dwGoodsID != value)
                {
                    _item.dwGoodsID = value;
                    OnPropertyChanged();
                }
            }
        }

        [Required(ErrorMessage = "Item Name is required")]
        [MaxLength(64, ErrorMessage = "Item Name cannot exceed 64 characters")]
        public string ItemName
        {
            get => _item.szItemName;
            set
            {
                if (_item.szItemName != value)
                {
                    _item.szItemName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Description
        {
            get => _item.szItemDesc;
            set
            {
                if (_item.szItemDesc != value)
                {
                    _item.szItemDesc = value;
                    OnPropertyChanged();
                }
            }
        }

        public GCITEM_KIND ItemKind
        {
            get => _item.eItemKind;
            set
            {
                if (_item.eItemKind != value)
                {
                    _item.eItemKind = value;
                    OnPropertyChanged();
                }
            }
        }

        public EMONEYTYPE MoneyType
        {
            get => _item.eMoneyType;
            set
            {
                if (_item.eMoneyType != value)
                {
                    _item.eMoneyType = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FormattedMoneyType));
                }
            }
        }

        [Range(0, int.MaxValue, ErrorMessage = "Price must be non-negative")]
        public int Price
        {
            get => _item.dwPrice;
            set
            {
                if (_item.dwPrice != value)
                {
                    _item.dwPrice = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FormattedPrice));
                    OnPropertyChanged(nameof(PriceColor));
                }
            }
        }

        public int CharType
        {
            get => _item.dwCharType;
            set
            {
                if (_item.dwCharType != value)
                {
                    _item.dwCharType = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FormattedCharType));
                }
            }
        }

        public int NeedBlessing
        {
            get => _item.iNeedBlessing;
            set
            {
                if (_item.iNeedBlessing != value)
                {
                    _item.iNeedBlessing = value;
                    OnPropertyChanged();
                }
            }
        }
        
        // Add other mapped properties as needed based on common usage
        // Mapped a subset for now, but should ideally map all. 
        // Given the requirement "Map all Item properties", I will add the rest.
        
        public int ApplyMode { get => _item.dwApplyMode; set { if (_item.dwApplyMode != value) { _item.dwApplyMode = value; OnPropertyChanged(); } } }
        public int NeedChangeJobLevelForEquippingItem { get => _item.iNeedChangeJobLevelForEquippingItem; set { if (_item.iNeedChangeJobLevelForEquippingItem != value) { _item.iNeedChangeJobLevelForEquippingItem = value; OnPropertyChanged(); } } }
        public int NeedLevelForEquippingItem { get => _item.iNeedLevelForEquippingItem; set { if (_item.iNeedLevelForEquippingItem != value) { _item.iNeedLevelForEquippingItem = value; OnPropertyChanged(); } } }
        public int SetItemNumber { get => _item.iSetItemNumber; set { if (_item.iSetItemNumber != value) { _item.iSetItemNumber = value; OnPropertyChanged(); } } }
        public byte SlotPosition { get => _item.dwSlotPosition; set { if (_item.dwSlotPosition != value) { _item.dwSlotPosition = value; OnPropertyChanged(); } } }
        public byte SlotPosition2 { get => _item.dwSlotPosition2; set { if (_item.dwSlotPosition2 != value) { _item.dwSlotPosition2 = value; OnPropertyChanged(); } } }
        public int SkillPosition { get => _item.dwSkillPosition; set { if (_item.dwSkillPosition != value) { _item.dwSkillPosition = value; OnPropertyChanged(); } } }
        public int Attack { get => _item.iAttack; set { if (_item.iAttack != value) { _item.iAttack = value; OnPropertyChanged(); } } }
        public int Defence { get => _item.iDefence; set { if (_item.iDefence != value) { _item.iDefence = value; OnPropertyChanged(); } } }
        public int Health { get => _item.iHealth; set { if (_item.iHealth != value) { _item.iHealth = value; OnPropertyChanged(); } } }
        public int LimitedLevelOfLevelRatioAbility { get => _item.iLimitedLevelOfLevelRatioAbility; set { if (_item.iLimitedLevelOfLevelRatioAbility != value) { _item.iLimitedLevelOfLevelRatioAbility = value; OnPropertyChanged(); } } }
        public int LevelRatioAttackRate { get => _item.fLevelRatioAttackRate; set { if (_item.fLevelRatioAttackRate != value) { _item.fLevelRatioAttackRate = value; OnPropertyChanged(); } } }
        public int LevelRatioDefenceRate { get => _item.fLevelRatioDefenceRate; set { if (_item.fLevelRatioDefenceRate != value) { _item.fLevelRatioDefenceRate = value; OnPropertyChanged(); } } }
        public int LevelRatioHealthRate { get => _item.fLevelRatioHealthRate; set { if (_item.fLevelRatioHealthRate != value) { _item.fLevelRatioHealthRate = value; OnPropertyChanged(); } } }
        public int IncHPFrame { get => _item.iIncHPFrame; set { if (_item.iIncHPFrame != value) { _item.iIncHPFrame = value; OnPropertyChanged(); } } }
        public int IncHPRate { get => _item.fIncHPRate; set { if (_item.fIncHPRate != value) { _item.fIncHPRate = value; OnPropertyChanged(); } } }
        public int IncMPFrame { get => _item.iIncMPFrame; set { if (_item.iIncMPFrame != value) { _item.iIncMPFrame = value; OnPropertyChanged(); } } }
        public int IncMPRate { get => _item.fIncMPRate; set { if (_item.fIncMPRate != value) { _item.fIncMPRate = value; OnPropertyChanged(); } } }
        public int UseGameItem { get => _item.eUseGameItem; set { if (_item.eUseGameItem != value) { _item.eUseGameItem = value; OnPropertyChanged(); } } }
        public int UseGameItemRate { get => _item.fUseGameItemRate; set { if (_item.fUseGameItemRate != value) { _item.fUseGameItemRate = value; OnPropertyChanged(); } } }
        public int ReceiveGameItem { get => _item.eReceiveGameItem; set { if (_item.eReceiveGameItem != value) { _item.eReceiveGameItem = value; OnPropertyChanged(); } } }
        public int ReceiveGameItemRate { get => _item.fReceiveGameItemRate; set { if (_item.fReceiveGameItemRate != value) { _item.fReceiveGameItemRate = value; OnPropertyChanged(); } } }
        public int ObtainExpRate { get => _item.fObtainExpRate; set { if (_item.fObtainExpRate != value) { _item.fObtainExpRate = value; OnPropertyChanged(); } } }
        public short CountDefencePercent { get => _item.shCountDefencePercent; set { if (_item.shCountDefencePercent != value) { _item.shCountDefencePercent = value; OnPropertyChanged(); } } }
        public int SourceSkill { get => _item.dwSourceSkill; set { if (_item.dwSourceSkill != value) { _item.dwSourceSkill = value; OnPropertyChanged(); } } }
        public int TargetSkill { get => _item.dwTargetSkill; set { if (_item.dwTargetSkill != value) { _item.dwTargetSkill = value; OnPropertyChanged(); } } }
        public string SpecialSkill { get => _item.szSpecialSkill; set { if (_item.szSpecialSkill != value) { _item.szSpecialSkill = value; OnPropertyChanged(); } } }
        public GCITEM_TYPE ItemType { get => _item.eItemType; set { if (_item.eItemType != value) { _item.eItemType = value; OnPropertyChanged(); } } }
        public byte AutoDecrease { get => _item.bAutoDecrease; set { if (_item.bAutoDecrease != value) { _item.bAutoDecrease = value; OnPropertyChanged(); } } }
        public int ItemTypeValue { get => _item.iItemTypeValue; set { if (_item.iItemTypeValue != value) { _item.iItemTypeValue = value; OnPropertyChanged(); } } }
        public EITEMATTRIBUTE Attribute { get => _item.eAttribute; set { if (_item.eAttribute != value) { _item.eAttribute = value; OnPropertyChanged(); } } }
        public int StrongLevel { get => _item.iStrongLevel; set { if (_item.iStrongLevel != value) { _item.iStrongLevel = value; OnPropertyChanged(); } } }
        public int PatternA { get => _item.dwPatternA; set { if (_item.dwPatternA != value) { _item.dwPatternA = value; OnPropertyChanged(); } } }
        public int PatternB { get => _item.dwPatternB; set { if (_item.dwPatternB != value) { _item.dwPatternB = value; OnPropertyChanged(); } } }
        public byte NewItem { get => _item.bNewItem; set { if (_item.bNewItem != value) { _item.bNewItem = value; OnPropertyChanged(); } } }
        public int RecomLevel { get => _item.iRecomLevel; set { if (_item.iRecomLevel != value) { _item.iRecomLevel = value; OnPropertyChanged(); } } }
        public byte NotBuyItem { get => _item.bNotBuyItem; set { if (_item.bNotBuyItem != value) { _item.bNotBuyItem = value; OnPropertyChanged(); } } }
        public byte NotSellItem { get => _item.bNotSellItem; set { if (_item.bNotSellItem != value) { _item.bNotSellItem = value; OnPropertyChanged(); } } }
        public int NeedGuildLevelForBuyItem { get => _item.iNeedGuildLevelForBuyItem; set { if (_item.iNeedGuildLevelForBuyItem != value) { _item.iNeedGuildLevelForBuyItem = value; OnPropertyChanged(); } } }
        public int NeedUserLevelForBuyItem { get => _item.iNeedUserLevelForBuyItem; set { if (_item.iNeedUserLevelForBuyItem != value) { _item.iNeedUserLevelForBuyItem = value; OnPropertyChanged(); } } }
        public EPET_ITEM_KIND PetItemKind { get => _item.ePetItemKind; set { if (_item.ePetItemKind != value) { _item.ePetItemKind = value; OnPropertyChanged(); } } }
        public int PetEquipItemSlot { get => _item.dwPetEquipItemSlot; set { if (_item.dwPetEquipItemSlot != value) { _item.dwPetEquipItemSlot = value; OnPropertyChanged(); } } }
        public EPET_EQUIP_ITEM_ATTRIBUTE PetEquipItemAttribute { get => _item.ePetEquipItemAttribute; set { if (_item.ePetEquipItemAttribute != value) { _item.ePetEquipItemAttribute = value; OnPropertyChanged(); } } }
        public int PetAttribute { get => _item.dwPetAttribute; set { if (_item.dwPetAttribute != value) { _item.dwPetAttribute = value; OnPropertyChanged(); } } }
        public byte SupplyPetFood { get => _item.iSupplyPetFood; set { if (_item.iSupplyPetFood != value) { _item.iSupplyPetFood = value; OnPropertyChanged(); } } }
        public int PetGoodsIDOfOriginalPetEquipItemOfSkill { get => _item.dwPetGoodsIDOfOriginalPetEquipItemOfSkill; set { if (_item.dwPetGoodsIDOfOriginalPetEquipItemOfSkill != value) { _item.dwPetGoodsIDOfOriginalPetEquipItemOfSkill = value; OnPropertyChanged(); } } }
        public short PetEquipItemPromotionLevel { get => _item.shPetEquipItemPromotionLevel; set { if (_item.shPetEquipItemPromotionLevel != value) { _item.shPetEquipItemPromotionLevel = value; OnPropertyChanged(); } } }
        public int BillingNumber { get => _item.iBillingNumber; set { if (_item.iBillingNumber != value) { _item.iBillingNumber = value; OnPropertyChanged(); } } }
        public byte EnchantLevel { get => _item.cEnchantLevel; set { if (_item.cEnchantLevel != value) { _item.cEnchantLevel = value; OnPropertyChanged(); } } }
        public byte ItemGrade { get => _item.cItemGrade; set { if (_item.cItemGrade != value) { _item.cItemGrade = value; OnPropertyChanged(); } } }
        public byte EnchantGrade { get => _item.cEnchantGrade; set { if (_item.cEnchantGrade != value) { _item.cEnchantGrade = value; OnPropertyChanged(); } } }

        // Arrays (simplified for now as just int arrays reference)
        // Handling arrays in Mvvm is trickier, usually need ObservableCollection wrapper if we want individual element notifications.
        // For now just exposing the arrays.
        public int[] NeedItemAND { get => _item.iNeedItemAND; set { if (_item.iNeedItemAND != value) { _item.iNeedItemAND = value; OnPropertyChanged(); } } }
        public int[] NeedItemOR { get => _item.iNeedItemOR; set { if (_item.iNeedItemOR != value) { _item.iNeedItemOR = value; OnPropertyChanged(); } } }


        // Computed Properties
        
        public string FormattedPrice => _item.dwPrice.ToString("N0");

        public string FormattedCharType
        {
            get
            {
                // Basic implementation: cast to ECharType and ToString
                // If it's 0 it might be none. If it's a combo, Flags enum handles it.
                return ((ECharType)_item.dwCharType).ToString();
            }
        }

        public string FormattedMoneyType => _item.eMoneyType.ToString();

        public Brush PriceColor
        {
            get
            {
                if (_item.dwPrice > 500000)
                {
                    return Brushes.DarkRed; // Using DarkRed as seen in SortEditor logic (it used DarkRed)
                }
                return Brushes.Black; // Default color
            }
        }


        // IEditableObject Implementation
        public void BeginEdit()
        {
            if (_inTransaction) return;

            // Simple clone for backup because Item is POCO
            _backupItem = new Item();
            CopyProperties(_item, _backupItem);
            
            _inTransaction = true;
        }

        public void CancelEdit()
        {
            if (!_inTransaction) return;

            if (_backupItem != null)
            {
                CopyProperties(_backupItem, _item);
            }
            
            // Notify all properties changed since we don't track individual diffs in this simple implementation
            // Ideally we'd optimize this but for this task it ensures UI consistency
            OnPropertyChanged(string.Empty); 
            
            _backupItem = null;
            _inTransaction = false;
        }

        public void EndEdit()
        {
            if (!_inTransaction) return;
            
            _backupItem = null;
            _inTransaction = false;
        }

        private void CopyProperties(Item source, Item dest)
        {
            if (source == null || dest == null) return;
            
            // Use reflection or manual copy. Manual is tedious but safe. Reflection is easier.
            var props = typeof(Item).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (var prop in props)
            {
                if (prop.CanWrite && prop.CanRead)
                {
                    prop.SetValue(dest, prop.GetValue(source));
                }
            }
        }
    }
}
