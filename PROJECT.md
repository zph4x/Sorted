# Product Requirements Document (PRD)
## GCM Shop Editor - Complete Technical Specification

**Version:** 1.0  
**Date:** 2026  
**Document Type:** Technical PRD for Complete Rebuild  
**Target Framework:** .NET Framework 4.5  
**Application Type:** Windows Forms Desktop Application

---

## 1. REFORMULATED OBJECTIVE

Create a Windows Forms desktop application that enables binary file editing, searching, and database synchronization for game item shop configuration files (`.stg` format). The application must provide item property editing, multi-criteria search functionality, SQL query generation, and file translation capabilities for game server administration.

---

## 2. PROJECT STRUCTURE

### 2.1 Solution Architecture

**Solution Name:** `Sorted.sln`  
**Solution Format:** Visual Studio 2010+ (Format Version 12.00)  
**Projects:**
- **Main Project:** `Sorted` (Assembly Name: `Shop Editor`)
- **Test Project:** `Tests` (Unit Testing)

**Build Configurations:**
- `Debug|Any CPU`
- `Release|Any CPU`
- `Sorted Prime|Any CPU`

### 2.2 Namespace Structure

```
Sorted
├── Sorted (Main Application)
│   ├── Program.cs (Entry Point)
│   └── Sorted.Src
│       ├── Sort.cs (Core File Handler)
│       ├── Item.cs (Item Model)
│       ├── Pet.cs (Pet Enumerations)
│       ├── Characters.cs (Character Mappings)
│       ├── Enum.cs (Game Enumerations)
│       ├── DataBase.cs (Database Operations)
│       ├── Interface/
│       │   ├── IItem.cs
│       │   ├── IDataBase.cs
│       │   ├── IView.cs
│       │   └── IFactory.cs
│       ├── Factory/
│       │   ├── ItemFactory.cs
│       │   ├── DBFactory.cs
│       │   └── ViewFactory.cs
│       ├── Utils/
│       │   ├── ItemReader.cs
│       │   ├── ItemWriter.cs
│       │   ├── DataParse.cs
│       │   ├── StringProvider.cs
│       │   └── Endianess/
│       │       └── BigEndian.cs
│       ├── Views/
│       │   ├── Form1.cs (SortEditor - Main Form)
│       │   ├── ItemEditor.cs
│       │   ├── DatabaseTools.cs
│       │   ├── SortTranslate.cs
│       │   └── Credits.cs
│       └── Assets/
│           └── Configs.xml
└── Tests
    └── UnitTest1.cs
```

---

## 3. TECHNICAL SPECIFICATIONS

### 3.1 Target Framework and Dependencies

**Framework:** .NET Framework 4.5  
**Platform:** Windows (AnyCPU, Prefer32Bit: false)

**Assembly References:**
- `System`
- `System.Core`
- `System.Xml.Linq`
- `System.Data.DataSetExtensions`
- `Microsoft.CSharp`
- `System.Data`
- `System.Deployment`
- `System.Drawing`
- `System.Windows.Forms`
- `System.Xml`

**External Dependencies:**
- SQL Server (via `System.Data.SqlClient`)
- Visual Studio Unit Testing Framework (Tests project only)

### 3.2 File Format Specification

**Primary File Format:** Binary `.stg` files (Sort files)

**File Structure:**
- **Header:** 8 bytes (0x0 - 0x7)
  - First 4 bytes: Total item count (int32, big-endian)
  - Next 4 bytes: Reserved/Unknown
- **Item Records:** Fixed-size records starting at offset `0x8`
  - **Item Size:** `0x3A7` bytes (935 bytes) per item
  - **First Item Offset:** `0x8`
  - **Next Item Offset:** `0x3A7` (incremental)

**Data Encoding:**
- Integers: 32-bit, big-endian byte order
- Strings: Unicode (UTF-16LE), null-terminated, max 100 characters (200 bytes)
- Booleans: Single byte (0x00 = false, 0x01 = true)

### 3.3 Item Data Structure (Offsets)

All offsets are relative to the start of each item record (base position + `0x8` + `(itemIndex * 0x3A7)`).

| Offset (Hex) | Size | Field Name | Data Type | Description |
|--------------|------|------------|-----------|-------------|
| 0x0 | 4 | dwGoodsID | int32 | Item ID (unique identifier) |
| 0x4 | 100 | szItemName | Unicode string | Item display name |
| 0x68 | 100 | szItemDesc | Unicode string | Item description |
| 0x1F8 | 4 | eItemKind | int32 | Item category/kind |
| 0x1FC | 4 | dwApplyMode | int32 | Application mode |
| 0x200 | 4 | dwCharType | int32 | Character type bitmask |
| 0x204 | 4 | iNeedChangeJobLevelForEquippingItem | int32 | Required job change level |
| 0x208 | 4 | iNeedLevelForEquippingItem | int32 | Required character level |
| 0x20C | 4 | iSetItemNumber | int32 | Set item number |
| 0x210 | 1 | dwSlotPosition | byte | Primary equipment slot |
| 0x211 | 1 | dwSlotPosition2 | byte | Secondary slot (accessories) |
| 0x214 | 4 | dwSkillPosition | int32 | Skill slot position |
| 0x218 | 4 | iAttack | int32 | Attack value |
| 0x21C | 4 | iDefence | int32 | Defense value |
| 0x220 | 4 | iHealth | int32 | Health/HP value |
| 0x224 | 4 | iLimitedLevelOfLevelRatioAbility | int32 | Level ratio limit |
| 0x228 | 4 | fLevelRatioAttackRate | int32 | Level-based attack rate |
| 0x22C | 4 | fLevelRatioDefenceRate | int32 | Level-based defense rate |
| 0x230 | 4 | fLevelRatioHealthRate | int32 | Level-based health rate |
| 0x234 | 4 | iIncHPFrame | int32 | HP regeneration frame |
| 0x238 | 4 | fIncHPRate | int32 | HP regeneration rate |
| 0x23C | 4 | iIncMPFrame | int32 | MP regeneration frame |
| 0x240 | 4 | fIncMPRate | int32 | MP regeneration rate |
| 0x244 | 4 | eUseGameItem | int32 | Game item usage type |
| 0x248 | 4 | fUseGameItemRate | int32 | Game item usage rate |
| 0x24C | 4 | eReceiveGameItem | int32 | Receive game item type |
| 0x250 | 4 | fReceiveGameItemRate | int32 | Receive game item rate |
| 0x254 | 4 | fObtainExpRate | int32 | Experience gain rate |
| 0x258 | 2 | shCountDefencePercent | int16 | Defense percentage |
| 0x25A | 4 | dwSourceSkill | int32 | Source skill ID |
| 0x25E | 4 | dwTargetSkill | int32 | Target skill ID |
| 0x262 | 4 | szSpecialSkill | int32 | Special skill ID |
| 0x32A | 4 | eMoneyType | int32 | Currency type (0=GP, 1=Cash, 2=Crystal, 3=Gem) |
| 0x32E | 4 | dwPrice | int32 | Item price |
| 0x332 | 4 | eItemType | int32 | Item type (0=Period, 1=Count) |
| 0x336 | 1 | bAutoDecrease | byte | Auto-decrease flag |
| 0x337 | 4 | iItemTypeValue | int32 | Item type value (duration/count) |
| 0x33B | 4 | eAttribute | int32 | Item attribute (element) |
| 0x33F | 4 | iStrongLevel | int32 | Strengthening level |
| 0x343 | 4 | dwPatternA | int32 | Pattern A |
| 0x347 | 4 | dwPatternB | int32 | Pattern B |
| 0x34B | 1 | bNewItem | byte | New item flag |
| 0x34C | 4 | iRecomLevel | int32 | Recommended level |
| 0x350 | 1 | bNotBuyItem | byte | Hide from shop (1=hidden, 0=visible) |
| 0x350 | 1 | iShowWeb | byte | Show on web (overlaps with bNotBuyItem) |
| 0x351 | 1 | bNotSellItem | byte | Cannot sell flag |
| 0x352 | 4 | iNeedBlessing | int32 | Required blessing value |
| 0x356 | 20 | iNeedItemAND | int32[5] | Required items (AND condition) |
| 0x36A | 20 | iNeedItemOR | int32[5] | Required items (OR condition) |
| 0x37E | 4 | iNeedGuildLevelForBuyItem | int32 | Required guild level |
| 0x382 | 4 | iNeedUserLevelForBuyItem | int32 | Required user level |
| 0x386 | 4 | ePetItemKind | int32 | Pet item kind |
| 0x38A | 4 | dwPetEquipItemSlot | int32 | Pet equipment slot |
| 0x38E | 4 | ePetEquipItemAttribute | int32 | Pet equipment attribute |
| 0x392 | 4 | dwPetAttribute | int32 | Pet attribute |
| 0x396 | 1 | iSupplyPetFood | byte | Pet food supply flag |
| 0x39A | 4 | dwPetGoodsIDOfOriginalPetEquipItemOfSkill | int32 | Original pet equip item ID |
| 0x39E | 2 | shPetEquipItemPromotionLevel | int16 | Pet equip promotion level |
| 0x3A0 | 4 | iBillingNumber | int32 | Billing number |
| 0x3A4 | 1 | cEnchantLevel | byte | Enchantment level |
| 0x3A5 | 1 | cItemGrade | byte | Item grade |
| 0x3A6 | 1 | cEnchantGrade | byte | Enchantment grade |
| 0x169 | 4 | GCItemData | int32 | GC item data (special offset) |

**Note:** Offset `0x350` is used for both `bNotBuyItem` and `iShowWeb` (overlapping fields).

---

## 4. CORE FUNCTIONALITY

### 4.1 File Operations

#### 4.1.1 File Reading
- **Method:** `Sort.Init()`
- **Implementation:** Opens file using `BinaryReader` with ASCII encoding
- **File Stream:** Maintained in static `Sort.reader` (BinaryReader)
- **Position Management:** Static `Sort.Position` property controls read position
- **Error Handling:** Displays MessageBox on file access errors

#### 4.1.2 File Writing
- **Method:** `ItemWriter.WriteInt()`, `ItemWriter.WriteBool()`, `ItemWriter.WriteString()`
- **Implementation:** Uses `FileStream` with `FileMode.Open`, `FileAccess.ReadWrite`
- **File Stream:** Maintained in static `Sort.writter` (FileStream)
- **Write Process:**
  1. Call `ItemWriter.Start()` to open file stream
  2. Calculate absolute position: `Sort.Position + offset`
  3. Write bytes at calculated position
  4. Close stream after each write operation
- **String Writing:** Clears string area before writing (nulls bytes)

### 4.2 Item Reading/Writing Utilities

#### 4.2.1 ItemReader Class
**Purpose:** Read data from binary file at specific offsets

**Methods:**
- `ReadInt(int offset)` - Reads 4-byte integer (big-endian conversion)
- `ReadBool(int offset)` - Reads 1-byte boolean
- `ReadBoolAsInt(int offset)` - Reads 1-byte as integer, converts to bool (1=true, else=false)
- `ReadUnicodeString(int offset)` - Reads Unicode string (size determined by StringProvider)
- `ReadBytes(int offset, int size)` - Reads raw byte array
- `ReadString(int offset)` - Reads null-terminated string

**Position Management:** All methods preserve current position, read at `Sort.Position + offset`, then restore position.

#### 4.2.2 ItemWriter Class
**Purpose:** Write data to binary file at specific offsets

**Methods:**
- `Start()` - Opens file stream for writing
- `WriteInt(int offset, int value)` - Writes 4-byte integer (little-endian, native)
- `WriteBool(int offset, bool value)` - Writes 1-byte boolean
- `WriteString(int offset, string value)` - Writes Unicode string (clears area first)
- `ClearString(int Pos)` - Nulls string area before writing

**File Management:** Uses static `sFileName` to determine target file (defaults to `Sort.SortFile`).

#### 4.2.3 DataParse Class
**Purpose:** Data conversion utilities

**Methods:**
- `ByteArrayToInt(byte[] buffer)` - Converts byte array to integer (reverses for big-endian)
- `ByteArrayToString(byte[] ba)` - Converts byte array to hex string
- `ParseToHex(byte[] Value)` - Converts bytes to hex string with "0x" prefix

#### 4.2.4 StringProvider Class
**Purpose:** Determines Unicode string length in file

**Method:**
- `CheckSize()` - Scans forward from current position until null terminator (00 00), returns character count

#### 4.2.5 BigEndian Class
**Purpose:** Endianness conversion

**Method:**
- `Convert(Byte[] Value)` - Reverses byte array for big-endian conversion

### 4.3 Item Model

#### 4.3.1 Item Class
**Implements:** `IItem` interface

**Properties:** 80+ properties mapping to file offsets (see Section 3.3)

**Key Properties:**
- `dwGoodsID` - Item identifier
- `szItemName` - Item name (Unicode)
- `szItemDesc` - Item description (Unicode)
- `dwPrice` - Item price
- `eMoneyType` - Currency type (0=GP, 1=Cash, 2=Crystal, 3=Gem)
- `eItemKind` - Item category
- `dwCharType` - Character compatibility (bitmask)
- `szCharType` - Character type string (computed from `dwCharType`)
- `szMoneyType` - Money type string (computed from `eMoneyType`)

**Methods:**
- `Search()` - Performs item search based on `SearchType` enum
- `ToDataGrid()` - Triggers `ItemToDataGrid` event with item data
- `KindToDB()` - Maps item kind/slot to database category ID

**Search Types (SearchHandle enum):**
- `SEARCH_BY_ID` (0) - Search by GoodsID
- `SEARCH_BY_NAME` (1) - Search by item name (case-insensitive, supports character filter)
- `SEARCH_BY_CHARACTER` (3) - Search by exact name and character
- `SEARCH_BY_NEEDBLESSING` (4) - Search by blessing requirement
- `SEARCH_BY_COUNTITEM` (5) - Search count-type items
- `SEARCH_BY_PERIODITEM` (6) - Search period-type items
- `NOT_SHOW` (7) - Skip item

**Event:**
- `ItemToDataGrid` - Fires with 12 string parameters: GoodsID, ItemName, Position, Description, HaveResource, MoneyType, Price, CharType, ItemTypeValue, NewItem, NeedBlessing, SetNum

### 4.4 Character System

#### 4.4.1 Characters Class
**Purpose:** Character type mappings

**Dictionaries:**
- `CHARTYPE` - Maps integer (0-20) to character name string
  - 0-19: Individual characters (Elesis, Lire, Arme, ..., Uno)
  - 20: "All"
- `ECHARTYPE` - Maps bitmask value to character name string
  - Uses power-of-2 values (1, 2, 4, 8, 16, 32, ..., 524288)
  - 1048575: "All" (all bits set)

**Character List:**
1. Elesis
2. Lire
3. Arme
4. Lass
5. Ryan
6. Ronan
7. Amy
8. Jin
9. Sieghart
10. Mari
11. Dio
12. Zero
13. Ley
14. Rufus
15. Rin
16. Asin
17. Lime
18. Edel
19. Veigas
20. Uno
21. All

### 4.5 Enumerations

#### 4.5.1 Enum Class

**GCITEM_KIND (Item Categories):**
- GIK_NORMAL (0x0)
- GIK_CERTIFICATE (0x1)
- GIK_MAGIC_PAPER (0x2)
- GIK_STRONG_ITEM (0x3)
- GIK_STRONG_ITEM_NOT_STRONG (0x4)
- GIK_PRINT_UID (0x5)
- GIK_MISSION_SCROLL (0x6)
- GIK_PET (0x7)
- GIK_POINT_ITEM (0x8)
- GIK_ENCHANT_ASIST_ITEM (0x9)
- GIK_ENCHANT_ENABLE_ITEM (0xA)
- GIK_ENCHANT_CORE (0xB)
- GIK_RECIPE (0xC)
- GIK_STUFF (0xD)
- GIK_BOSS_RARE (0xE)
- GIK_EQUIP (0xF)
- GIK_EQUIP_RARE (0x10)
- GIK_MISSION_STUFF (0x11)
- GIK_SHORTCUT_SLOT (0x12)
- GIK_TITLE_ITEM (0x13)
- GIK_COUPLE_ITEM (0x14)
- GIK_OPEN_UP_ITEM (0x15)
- GIK_TREASUREBOX_ITEM (0x16)
- GIK_MONSTER_CARD (0x17)
- GIK_SELECT_LEVEL_ITEM (0x18)
- GIK_COORDI_ITEM (0x19)
- GIK_COORDI_PACKAGE7 (0x1A)
- GIK_COORDI_PACKAGE15 (0x1B)
- GIK_COORDIBOX (0x1C)

**EMONEYTYPE (Currency Types):**
- EMT_GAMEPOINT (0x0) - "GAMEPOINT"
- EMT_CASH (0x1) - "CASH"
- EMT_CRYSTAL (0x2) - "CRISTAL"
- EMT_GEM (0x3) - "GEM"

**GCITEM_TYPE (Item Types):**
- GCIT_PERIOD (0x0) - Time-based item
- GCIT_COUNT (0x1) - Usage-count item

**EITEMATTRIBUTE (Item Attributes/Elements):**
- EIATTR_NONE (0x0)
- EIATTR_FIRE (0x1)
- EIATTR_ICE (0x2)
- EIATTR_LIGHTNING (0x3)
- EIATTR_DARKNESS (0x4)
- EIATTR_WIND (0x5)
- EIATTR_GP_SHOES_SHIELD (0x6)
- EIATTR_CASH_SHOES_SHIELD (0x7)
- EIATTR_SHINING (0x8)
- EIATTR_LOVE (0x9)
- EIATTR_ROSE (0xA)
- EIATTR_DEATH (0xB)
- EIATTR_TIME (0xC)

#### 4.5.2 Pet Class

**EPET_ITEM_KIND:**
- EPET_KIND_INVALID (0x0)
- EPET_KIND_PET (0x1)
- EPET_KIND_FOOD (0x2)
- EPET_KIND_EQUIP_ITEM (0x4)

**EPET_EQUIP_ITEM_ATTRIBUTE:**
- EPET_ATTR_INVALID (0x0)
- EPET_ATTR_LIGHT (0x1)
- EPET_ATTR_DARK (0x2)
- EPET_ATTR_PHYSICAL (0x4)
- EPET_ATTR_MAGIC (0x8)
- EPET_ATTR_ICE (0x10)
- EPET_ATTR_TEMP1 (0x20)
- EPET_ATTR_TEMP2 (0x40)
- EPET_ATTR_TEMP3 (0x80)

### 4.6 Database Integration

#### 4.6.1 DataBase Class
**Implements:** `IDataBase` interface

**Configuration:**
- Loads from XML: `Configs.xml` (in `Src/Assets/`)
- XML Structure:
  ```xml
  <config>
    <Server></Server>
    <Database>gc_01kr</Database>
    <Login>gc</Login>
    <Password>sqlpassword</Password>
    <Port>1443</Port>
  </config>
  ```

**Connection String Format:**
```
Data Source={Server};Initial Catalog={Database};User ID={Login};Password={Password};Connect Timeout=3000
```

**Methods:**
- `LoadSettings()` - Loads database config from XML
- `Connect()` - Establishes SQL Server connection
- `SaveItem(IItem item)` - Inserts item into `GoodsInfoList` table
- `CheckExists(IItem item)` - Checks if item exists in database
- `UpdatePriceAndVisibility(IItem item)` - Updates price and visibility
- `UpdateItemCashPrice(IItem item)` - Updates cash item price in `IPGAItemPrice` table
- `UpdateVisibility(IItem item)` - Updates web visibility flag

**Database Tables:**
- `GoodsInfoList` - Main item catalog table
- `IPGAItemPrice` - Cash item pricing table
- `GStrongItemInfo` - Strengthening item information
- `ItemPriceByPeriod` - Period-based pricing
- `IIISItemInfoSort` - Complete item data table
- `SIGStrongItem` - Strong item configuration

### 4.7 Core Operations (Sort Class)

#### 4.7.1 File Iteration
**Method:** `Sort.Iterator(IItem item)`
- Iterates through all items in file
- Loop: `for (int i = 0x8; i <= streamLength - 0x3AB; i += 0x3A7)`
- Sets `Sort.Position = i` for each item
- Calls `item.Search()` to filter items
- Closes reader when complete

#### 4.7.2 Search Operations
**Method:** `Sort.Iterator(IItem item)` (called from UI)
- Uses item's `SearchType` property
- Item's `Search()` method filters based on criteria
- Matching items trigger `ItemToDataGrid` event
- Event handler adds rows to DataGridView

#### 4.7.3 SQL Query Generation

**SortToDB:**
- Generates `GoodsInfoList.sql` with INSERT statements
- Generates `GStrongItemInfo.sql` for enchant items
- Generates `ItemPriceByPeriod.sql` for period items
- Batches queries with `GO` statements every 100 items
- Includes DELETE statements at start

**PriceToDB:**
- Generates `IPGAItemPrice.sql`
- Maps money types: 0→2 (GP), 1→1 (Cash), 2→4 (Crystal)
- Batches with `GO` every 100 items

**UpdatePrice:**
- Generates UPDATE queries for `GoodsInfoList` and `IPGAItemPrice`
- Batches with `GO` every 8 items

**UpdateVisibility:**
- Generates UPDATE queries for `ShowWeb` column
- One `GO` per item

**SortToIIISItemInfoSort:**
- Generates complete item data INSERT statements
- Includes all 60+ item properties
- Batches with `GO` every 100 items

#### 4.7.4 Export Operations

**ExportItemNameToSTG:**
- Exports to `ItemNames.stg`
- Format: `{GoodsID}\t{ItemName} | {CharType}\n`

**ExportItemDescToSTG:**
- Exports to `sort_itemdesc_4.stg`
- Format: `{ItemDesc}\n` (one per line)

**ExportItemBlessingToSTG:**
- Exports to `sort_needblessinglist.stg`
- Only items with `iNeedBlessing > 30000`
- Format: `{iNeedBlessing}\n`

**ExportCrestIDToSTG:**
- Exports to `sort_crestsid.stg`
- Only items with `eItemKind == 19` (GIK_COORDI_ITEM)
- Format: `{GoodsID},\n`

**ExportNecklaceQuery:**
- Exports to `sort_necklaces.sql`
- Only items with `GoodsID >= 1803230` and `eItemKind == 3 or 4`
- Format: `INSERT [dbo].[SIGStrongItem] ([ItemID], [CharType], [Kind], [Level], [UnableStrong]) VALUES ({GoodsID}, {CharType}, {eAttribute}, {iStrongLevel}, '{UnableStrong}')\n`

**CoordiToLua:**
- Exports to `Lua\InitLookEquip.lua`
- Only items with `eItemKind == 25` (GIK_COORDI_ITEM)
- Format: `{GoodsID},\n`

#### 4.7.5 File Translation
**Method:** `Sort.FromSort1ToSort2()`
- Copies selected fields from one sort file to another
- Fields: Title, Description, Price, ShowWeb
- Validates GoodsID match between files
- Shows error message on mismatch
- Updates progress bar during operation

#### 4.7.6 Duplicate Detection
**Method:** `Sort.CheckForKogPlicates()`
- Detects duplicate GoodsID values
- Exports to `STG\DuplicatedList.stg`
- Format: `{GoodsID}\n`

---

## 5. USER INTERFACE SPECIFICATIONS

### 5.1 Main Form (SortEditor)

**Form Class:** `Sorted.SortEditor`  
**File:** `Sorted/Src/Views/Form1.cs`  
**Implements:** `IView` interface

**Form Properties:**
- **Title:** "GCM Shop Editor"
- **Size:** 1061 x 568 pixels
- **FormBorderStyle:** FixedSingle
- **MaximizeBox:** false
- **StartPosition:** CenterScreen
- **Icon:** `Favicon.ico`
- **BackColor:** HighlightText (white)

**Menu Structure (MenuStrip - TopMenu):**

**File Menu:**
- Open - Opens file dialog for `.stg` file
- Refresh - Reloads and searches all items
- Close - (Placeholder)

**Item Menu:**
- Edit Item - (Placeholder)
- New Item - (Placeholder)

**Tools Menu:**
- Export Excel - (Placeholder)
- Import Excel - (Placeholder)
- Translate Sort - Opens SortTranslate form
- Database Tools - Opens DatabaseTools form
- Export STG (Submenu):
  - Export Name - Exports item names
  - Export Desc - Exports descriptions
  - Export NeedBlessing - Exports blessing requirements
  - Export Crests - Exports crest IDs
  - Export Necklaces - Exports necklace SQL
- Duplicate Detector - Detects duplicate IDs

**Help Menu:**
- Credits - Opens Credits form

**Search Panel (GroupBox):**
- **Location:** (12, 30)
- **Size:** 1040 x 72
- **Controls:**
  - SearchTypeBox (ComboBox) - Search type selector
    - Items: "ID", "Title", "NeedBlessing", "Count Items", "Period Items"
    - Location: (14, 28), Size: 76 x 21
  - SearchEdit (TextBox) - Search input
    - Location: (97, 29), Size: 765 x 20
  - CharacterSearchBox (ComboBox) - Character filter
    - Items: All 21 characters (Elesis through All)
    - Location: (868, 29), Size: 81 x 21
  - SearchButton (Button) - Execute search
    - Text: "Search"
    - Location: (955, 29), Size: 75 x 23

**Item List (DataGridView - ItemList):**
- **Location:** (0, 124)
- **Size:** 1061 x 444
- **Dock:** Bottom
- **ReadOnly:** true
- **SelectionMode:** CellSelect
- **Columns (12):**
  1. GoodsID (TextBoxColumn)
  2. ItemName (TextBoxColumn)
  3. Position (TextBoxColumn, Hidden)
  4. Description (TextBoxColumn)
  5. HaveResource (TextBoxColumn)
  6. MoneyType (TextBoxColumn)
  7. Price (TextBoxColumn)
  8. CharType (TextBoxColumn)
  9. ItemTypeValue (TextBoxColumn)
  10. NewItem (TextBoxColumn, Hidden)
  11. NeedBlessingCol (TextBoxColumn) - "Need Blessing"
  12. SetNum (TextBoxColumn, Width: 125)

**Event Handlers:**
- `ItemList_CellContentDoubleClick` - Opens ItemEditor for selected item
- `SearchButton_Click` - Executes search
- `SearchTypeBox_SelectedIndexChanged` - Updates search type
- `CharacterSearchBox_SelectedIndexChanged` - Updates character filter
- `SearchEdit_TextChanged` - Updates search text

### 5.2 Item Editor Form

**Form Class:** `Sorted.Src.Views.ItemEditor`  
**File:** `Sorted/Src/Views/ItemEditor.cs`

**Form Properties:**
- **Title:** "ItemEditor"
- **Size:** 532 x 571 pixels
- **FormBorderStyle:** FixedToolWindow
- **MaximizeBox:** false
- **StartPosition:** CenterScreen
- **Opacity:** 0.95
- **BackColor:** InactiveBorder

**Layout (4 GroupBoxes + Save Button):**

**GroupBox 1 - "Item" (Location: 12, 10, Size: 271 x 195):**
- Label3 + TextBox3: ID
- Label1 + TextBox1: Title
- Label2 + TextBox2: Description

**GroupBox 2 - "Details" (Location: 293, 12, Size: 225 x 193):**
- Label4 + TextBox4: Level
- Label10 + TextBox10: Recom
- Label8 + TextBox8: Price
- Label5 + TextBox5: Attack
- Label6 + TextBox6: Defense
- Label9 + TextBox9: HP
- Label11 + TextBox11: SetNum
- Label7 + TextBox7: Period

**GroupBox 3 - "Properties" (Location: 12, 211, Size: 506 x 135):**
- Label12 + ComboBox1: Item Kind (29 items)
- Label13 + ComboBox2: Money Type (4 items: GAMEPOINT, CASH, CRISTAL, GEM)
- Label16 + ComboBox5: Character Type (21 items)
- Label15 + ComboBox4: Character Job (4 items: 1ST, 2ND, 3RD, 4TH)
- Label14 + TextBox15: Slot Position
- Label23 + CheckBox2: Shop (ShowWeb)
- Label14: Slot Position label

**GroupBox 4 - "PET" (Location: 12, 352, Size: 506 x 177):**
- Label17 + ComboBox6: Pet Kind (5 items: INVALID, PET, FOOD, EQUIP_ITEM, PET_ATTACK)
- Label19 + ComboBox8: Pet Item Attribute (9 items)
- Label20 + TextBox16: Pet Attribute
- Label21 + CheckBox1: Pet Supply Food
- Label18 + TextBox14: Pet Item Slot
- Label22 + TextBox12: GoodsId Item Skill

**Save Button:**
- Location: (12, 538)
- Size: 75 x 23
- Text: "Save"
- Event: `button1_Click` - Saves all field values to item properties

**Load Behavior:**
- `ItemEditor_Load` - Initializes file reader, sets position, loads values, closes reader

### 5.3 Database Tools Form

**Form Class:** `Sorted.Src.Views.DatabaseTools`  
**File:** `Sorted/Src/Views/DatabaseTools.cs`

**Form Properties:**
- **Title:** "Database Tools"
- **Size:** 419 x 123 pixels
- **FormBorderStyle:** FixedToolWindow
- **MaximizeBox:** false
- **MinimizeBox:** false
- **StartPosition:** CenterScreen
- **BackColor:** ControlLightLight

**Controls:**
- Label1: "Task" (Location: 9, 22)
- ComboBox1: Task selector (Location: 53, 18, Size: 121 x 21)
  - Items: "Sort To DB", "Price To DB", "Update Price", "Update Visibility", "Coordi To Lua"
- ProgressBar1: Progress indicator (Location: 12, 53, Size: 395 x 23)
- Button1: "Generate" (Location: 12, 82, Size: 75 x 23)

**Methods:**
- `ReportProgress(int Percent)` - Updates progress bar value
- `SetMaxProgress(int MaxProgress)` - Sets progress bar maximum (thread-safe via Invoke)

**Event Handler:**
- `button1_Click` - Executes selected database operation based on ComboBox1.SelectedIndex

### 5.4 Sort Translate Form

**Form Class:** `Sorted.Src.Views.SortTranslate`  
**File:** `Sorted/Src/Views/SortTranslate.cs`

**Form Properties:**
- **Title:** "Sort Translate"
- **Size:** 476 x 208 pixels
- **FormBorderStyle:** FixedToolWindow
- **MaximizeBox:** false
- **MinimizeBox:** false
- **StartPosition:** CenterScreen
- **BackColor:** ControlLightLight

**Menu:**
- File > Open - Selects target sort file (SortFile2)

**Controls:**
- GroupBox1: "Offsets To Copy" (Location: 22, 34, Size: 442 x 82)
  - CheckBox1: "Title"
  - CheckBox2: "Description"
  - CheckBox3: "Price"
  - CheckBox4: "ShowWeb"
- ProgressBar1: (Location: 22, 125, Size: 442 x 36)
- Button1: "Start" (Location: 22, 169, Size: 75 x 23)

**Functionality:**
- Copies selected fields from `Sort.SortFile` to `Sort.SortFile2`
- Validates GoodsID match
- Shows progress during operation

### 5.5 Credits Form

**Form Class:** `Sorted.Src.Views.Credits`  
**File:** `Sorted/Src/Views/Credits.cs`

**Purpose:** Display application credits/information  
**Implementation:** Basic form (designer details not fully specified in codebase)

---

## 6. FACTORY PATTERN IMPLEMENTATION

### 6.1 ItemFactory
**Class:** `Sorted.Src.Factory.ItemFactory`  
**Method:** `FactoryMethod() -> IItem`  
**Returns:** New `Item()` instance

### 6.2 DBFactory
**Class:** `Sorted.Src.Factory.DBFactory`  
**Method:** `FactoryMethod() -> DataBase`  
**Returns:** New `DataBase()` instance with connection established

### 6.3 ViewFactory
**Class:** `Sorted.Src.Factory.ViewFactory`  
**Method:** `FactoryMethod(int view) -> SortEditor`  
**Returns:** New `SortEditor()` instance (view parameter currently unused)

---

## 7. THREADING MODEL

### 7.1 Background Operations
- **File Iteration:** Runs in separate thread (`Thread Iterator`)
- **Search Operations:** Executed in background thread
- **Export Operations:** All export functions run in background threads
- **Database Operations:** SQL generation runs in background thread
- **File Translation:** Runs in background thread

### 7.2 Thread Safety
- **UI Updates:** Uses `BeginInvoke` or `Invoke` for cross-thread UI updates
- **Progress Reporting:** `DatabaseTools.ReportProgress()` uses `Invoke` for thread-safe updates
- **DataGridView Updates:** `ItemListAdd()` uses `BeginInvoke` for thread-safe row addition

---

## 8. CONFIGURATION FILES

### 8.1 App.config
```xml
<?xml version="1.0"?>
<configuration>
    <startup> 
        <supportedRuntime version="v4.0" sku=".NETFramework,Version=v4.5"/>
    </startup>
</configuration>
```

### 8.2 app.manifest
- UAC Level: `asInvoker`
- No special Windows version requirements specified

### 8.3 Configs.xml
**Location:** `Src/Assets/Configs.xml`  
**Structure:**
```xml
<config>
    <Server></Server>
    <Database>gc_01kr</Database>
    <Login>gc</Login>
    <Password>sqlpassword</Password>
    <Port>1443</Port>
</config>
```

---

## 9. OUTPUT FILES AND DIRECTORIES

### 9.1 Generated Directories
- `Querys/` - SQL query files
- `Lua/` - Lua script files
- `STG/` - STG export files

### 9.2 Generated Files
- `Querys/GoodsInfoList.sql`
- `Querys/IPGAItemPrice.sql`
- `Querys/GStrongItemInfo.sql`
- `Querys/ItemPriceByPeriod.sql`
- `Querys/UpdateVisibility.sql`
- `Querys/IIISItemInfoSort.sql`
- `Querys/sort_necklaces.sql`
- `Lua/InitLookEquip.lua`
- `ItemNames.stg`
- `sort_itemdesc_4.stg`
- `sort_needblessinglist.stg`
- `sort_crestsid.stg`
- `STG/DuplicatedList.stg`

---

## 10. DATABASE SCHEMA REQUIREMENTS

### 10.1 GoodsInfoList Table
**Columns (30+):**
- GoodsID (int, PK)
- GoodsName (nvarchar)
- Description (nvarchar)
- IsLimited (bit)
- Duration (int)
- CharType (int)
- Kind (int)
- ItemType (int)
- ShowWeb (bit)
- HotCount (int)
- Price (int)
- IsNewGoods (bit)
- Cash (bit)
- GoodsClass (int)
- Img (nvarchar)
- RegDate (datetime)
- IsSubSetGoods (bit)
- SetGoodsNum (int)
- Recom (int)
- Category (int)
- Attack (int)
- Defence (int)
- HpInc (int)
- HotCountWeb (int)
- Gem (int)
- StrongLevel (int)
- ShowEffect (int)
- StrongItemKind (int)
- UnableStrong (int)
- Crystal (int)
- Shop (int)

### 10.2 IPGAItemPrice Table
**Columns:**
- MoneyType (int)
- ItemID (int)
- Period (int)
- Duration (int)
- Price (int)

### 10.3 GStrongItemInfo Table
**Columns:**
- ItemID (int)

### 10.4 ItemPriceByPeriod Table
**Columns:**
- ItemID (int)
- Period (int)
- Price (int)
- HotCount (int)

### 10.5 IIISItemInfoSort Table
**Columns (60+):**
- All item properties from file structure
- See `Sort.SortToIIISItemInfoSort()` for complete list

### 10.6 SIGStrongItem Table
**Columns:**
- ItemID (int)
- CharType (int)
- Kind (int)
- Level (int)
- UnableStrong (bit/string)

---

## 11. ERROR HANDLING

### 11.1 File Operations
- File access errors: MessageBox display
- File not found: MessageBox display
- Invalid file format: No explicit validation (may cause exceptions)

### 11.2 Database Operations
- Connection errors: MessageBox display
- SQL errors: Exception propagation (may cause crashes)
- Missing config: Exception on `LoadSettings()`

### 11.3 Data Validation
- Integer parsing: Uses `Convert.ToInt32()` (may throw exceptions)
- String operations: No null checks in some areas
- Position validation: No bounds checking before file access

---

## 12. KNOWN LIMITATIONS AND EDGE CASES

### 12.1 File Format
- No file version validation
- Assumes fixed item size (0x3A7 bytes)
- No header validation
- Overlapping offset (0x350 for bNotBuyItem and iShowWeb)

### 12.2 String Handling
- String size determined dynamically (may be slow)
- No maximum length enforcement on write
- Unicode strings may contain null bytes

### 12.3 Threading
- No cancellation support for long operations
- File streams may not be properly closed on exception
- Progress updates may lag on large files

### 12.4 Database
- No transaction support
- No rollback on errors
- Connection may remain open on errors

---

## 13. BUILD AND DEPLOYMENT

### 13.1 Build Requirements
- Visual Studio 2010 or later
- .NET Framework 4.5 SDK
- Windows SDK (for manifest)

### 13.2 Build Output
- **Assembly Name:** `Shop Editor.exe`
- **Output Paths:**
  - Debug: `bin\Debug\`
  - Release: `bin\Release\`
  - Sorted Prime: `bin\Sorted Prime\`

### 13.3 Deployment
- Requires .NET Framework 4.5 runtime
- Requires SQL Server client libraries (for database features)
- No installer specified (manual deployment)

---

## 14. VALIDATION CHECKLIST

### 14.1 Functional Requirements
- [ ] File open/close operations work correctly
- [ ] Item search by ID functions properly
- [ ] Item search by name (case-insensitive) works
- [ ] Character filtering works correctly
- [ ] Item editing saves changes to file
- [ ] SQL query generation produces valid SQL
- [ ] Database connection establishes successfully
- [ ] File translation copies selected fields correctly
- [ ] Export functions generate correct file formats
- [ ] Duplicate detection identifies all duplicates

### 14.2 Technical Requirements
- [ ] All file offsets match specification
- [ ] Big-endian conversion works correctly
- [ ] Unicode string reading/writing functions properly
- [ ] Thread-safe UI updates work correctly
- [ ] File streams are properly closed
- [ ] Error handling covers all failure cases
- [ ] Configuration file loading works
- [ ] Factory pattern implementations are correct

### 14.3 UI Requirements
- [ ] Main form displays correctly
- [ ] Search panel functions properly
- [ ] DataGridView populates with search results
- [ ] Item editor form opens on double-click
- [ ] Item editor saves changes correctly
- [ ] Database tools form executes operations
- [ ] Progress bars update during long operations
- [ ] Menu items trigger correct actions

### 14.4 Data Integrity
- [ ] Item data reads correctly from file
- [ ] Item data writes correctly to file
- [ ] String fields handle special characters
- [ ] Integer fields handle edge cases (negative, large values)
- [ ] Boolean fields convert correctly
- [ ] Character type mappings are accurate
- [ ] Money type mappings are accurate

---

## 15. ADDITIONAL NOTES

### 15.1 Code Quality Observations
- Some methods have commented-out code
- Error handling is minimal in many areas
- No unit tests for core functionality (Tests project exists but minimal)
- Magic numbers used throughout (offsets, sizes)
- Some code duplication in similar operations

### 15.2 Potential Improvements
- Add file format validation
- Implement proper error handling with logging
- Add unit tests for core operations
- Extract magic numbers to constants
- Add cancellation support for long operations
- Implement proper transaction handling for database operations
- Add input validation for user-entered data

### 15.3 Security Considerations
- Database credentials stored in plain XML file
- No input sanitization for SQL queries (though queries are generated, not user-input)
- File operations don't validate file paths
- No authentication/authorization

---

## 16. CONCLUSION

This PRD provides complete technical specifications for rebuilding the GCM Shop Editor application. All file formats, data structures, UI layouts, and business logic are documented with sufficient detail for implementation. The document includes offset tables, enumeration values, method signatures, and UI specifications necessary for an identical rebuild.

**Key Implementation Priorities:**
1. Implement binary file reading/writing with exact offset specifications
2. Create Item model with all 80+ properties
3. Build UI forms matching exact specifications
4. Implement search functionality with all filter types
5. Create SQL query generation for all database operations
6. Implement file translation and export functions

**Estimated Complexity:** Medium-High  
**Estimated Development Time:** 4-6 weeks for experienced .NET developer  
**Required Expertise:** C#, Windows Forms, Binary File I/O, SQL Server, Threading

---

**END OF DOCUMENT**
