using System;

namespace Sorted.Core.Enums
{
    public enum GCITEM_KIND : int
    {
        GIK_NORMAL = 0x0,
        GIK_CERTIFICATE = 0x1,
        GIK_MAGIC_PAPER = 0x2,
        GIK_STRONG_ITEM = 0x3,
        GIK_STRONG_ITEM_NOT_STRONG = 0x4,
        GIK_PRINT_UID = 0x5,
        GIK_MISSION_SCROLL = 0x6,
        GIK_PET = 0x7,
        GIK_POINT_ITEM = 0x8,
        GIK_ENCHANT_ASIST_ITEM = 0x9,
        GIK_ENCHANT_ENABLE_ITEM = 0xA,
        GIK_ENCHANT_CORE = 0xB,
        GIK_RECIPE = 0xC,
        GIK_STUFF = 0xD,
        GIK_BOSS_RARE = 0xE,
        GIK_EQUIP = 0xF,
        GIK_EQUIP_RARE = 0x10,
        GIK_MISSION_STUFF = 0x11,
        GIK_SHORTCUT_SLOT = 0x12,
        GIK_TITLE_ITEM = 0x13,
        GIK_COUPLE_ITEM = 0x14,
        GIK_OPEN_UP_ITEM = 0x15,
        GIK_TREASUREBOX_ITEM = 0x16,
        GIK_MONSTER_CARD = 0x17,
        GIK_SELECT_LEVEL_ITEM = 0x18,
        GIK_COORDI_ITEM = 0x19,
        GIK_COORDI_PACKAGE7 = 0x1A,
        GIK_COORDI_PACKAGE15 = 0x1B,
        GIK_COORDIBOX = 0x1C
    }

    public enum EMONEYTYPE : int
    {
        EMT_GAMEPOINT = 0x0,
        EMT_CASH = 0x1,
        EMT_CRYSTAL = 0x2,
        EMT_GEM = 0x3
    }

    public enum GCITEM_TYPE : int
    {
        GCIT_PERIOD = 0x0,
        GCIT_COUNT = 0x1
    }

    public enum EITEMATTRIBUTE : int
    {
        EIATTR_NONE = 0x0,
        EIATTR_FIRE = 0x1,
        EIATTR_ICE = 0x2,
        EIATTR_LIGHTNING = 0x3,
        EIATTR_DARKNESS = 0x4,
        EIATTR_WIND = 0x5,
        EIATTR_GP_SHOES_SHIELD = 0x6,
        EIATTR_CASH_SHOES_SHIELD = 0x7,
        EIATTR_SHINING = 0x8,
        EIATTR_LOVE = 0x9,
        EIATTR_ROSE = 0xA,
        EIATTR_DEATH = 0xB,
        EIATTR_TIME = 0xC
    }

    public enum EPET_ITEM_KIND : int
    {
        EPET_KIND_INVALID = 0x0,
        EPET_KIND_PET = 0x1,
        EPET_KIND_FOOD = 0x2,
        EPET_KIND_EQUIP_ITEM = 0x4
    }

    [Flags]
    public enum EPET_EQUIP_ITEM_ATTRIBUTE : int
    {
        EPET_ATTR_INVALID = 0x0,
        EPET_ATTR_LIGHT = 0x1,
        EPET_ATTR_DARK = 0x2,
        EPET_ATTR_PHYSICAL = 0x4,
        EPET_ATTR_MAGIC = 0x8,
        EPET_ATTR_ICE = 0x10,
        EPET_ATTR_TEMP1 = 0x20,
        EPET_ATTR_TEMP2 = 0x40,
        EPET_ATTR_TEMP3 = 0x80
    }
}
