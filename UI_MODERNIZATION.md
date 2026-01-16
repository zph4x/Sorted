# UI Modernization & WPF Migration Plan
## GCM Shop Editor - Complete UI Transformation Specification

**Version:** 1.0  
**Date:** 2026  
**Document Type:** Technical Migration & Modernization Plan  
**Target Framework:** .NET 8.0 (WPF)  
**Current Framework:** .NET Framework 4.5.2 (Windows Forms)

---

## 1. REFORMULATED OBJECTIVE

Migrate the GCM Shop Editor from Windows Forms to WPF (.NET 8.0) with modern UI/UX design patterns, implementing Material Design principles, MVVM architecture, data binding, command patterns, and responsive layouts to deliver a smooth, performant, and maintainable user experience.

---

## 2. LOGICAL STRUCTURE OF THE SOLUTION

The migration follows a phased approach ensuring zero functional regression while progressively modernizing the UI layer. Each phase builds upon the previous, maintaining backward compatibility with existing business logic and data access layers.

**Architecture Layers:**
1. **Presentation Layer (WPF)** - Views, ViewModels, Converters, Behaviors
2. **Application Layer** - Services, Commands (unchanged)
3. **Domain Layer** - Entities, Enums (unchanged)
4. **Infrastructure Layer** - I/O, Persistence (unchanged)

**Design Principles:**
- MVVM pattern for separation of concerns
- Dependency Injection for testability
- XAML-based declarative UI
- Data binding for automatic synchronization
- Command pattern for user actions
- Material Design 3.0 visual guidelines
- Responsive layouts with adaptive sizing
- Dark/Light theme support

---

## 3. FINAL VERSION READY FOR USE

### PHASE 0 — PROJECT FOUNDATION & MIGRATION SETUP
**Goal:** Establish WPF project structure and migration infrastructure without breaking existing functionality.

**Duration:** 3-5 days  
**Dependencies:** None

#### Atomic Tasks:

**Task 0.1: Create WPF Project Structure**
- Create new `UI.WPF` project targeting .NET 8.0
- Configure project file with WPF SDK (`<UseWPF>true</UseWPF>`)
- Set output type to `WinExe`
- Add project references: Application, Core, Infrastructure
- Configure `App.xaml` with global resources and startup window
- Add `App.xaml.cs` with application lifecycle handlers

**Task 0.2: Setup Dependency Injection Container**
- Install `Microsoft.Extensions.DependencyInjection` NuGet package
- Install `Microsoft.Extensions.Hosting` for application host
- Create `ServiceCollectionExtensions.cs` for DI registration
- Register all services (SearchService, ExportService, SqlGenerator, etc.)
- Register ViewModels as transient
- Register Views as transient
- Configure service lifetime scopes

**Task 0.3: Create MVVM Foundation Classes**
- Create `ViewModelBase.cs` implementing `INotifyPropertyChanged`
- Create `RelayCommand.cs` implementing `ICommand` with async support
- Create `AsyncRelayCommand.cs` for async operations
- Create `ObservableObject.cs` helper for property change notifications
- Create `IDialogService.cs` interface for modal dialogs
- Create `DialogService.cs` implementation using WPF windows

**Task 0.4: Create Theme System Foundation**
- Create `ThemeManager.cs` singleton for theme switching
- Create `AppTheme.cs` enum (Light, Dark, System)
- Create `ThemeResourceDictionary.xaml` with color definitions
- Create `MaterialDesignTheme.xaml` resource dictionary (or install MaterialDesignThemes NuGet)
- Create `ColorPalette.cs` static class mapping UITheme colors to WPF brushes
- Create `ThemeConverter.cs` for runtime theme switching

**Task 0.5: Create Base Window and UserControl Classes**
- Create `WindowBase.cs` abstract class inheriting `Window`
- Implement common window properties (Title, Icon, WindowState)
- Add theme application logic in `OnLoaded`
- Create `UserControlBase.cs` abstract class for reusable controls
- Add dependency property helpers for data binding

**Task 0.6: Setup Build Configuration**
- Update solution to include both UI (WinForms) and UI.WPF projects
- Configure build configurations: Debug, Release, Migration (both projects)
- Add conditional compilation symbols: `WPF_UI`, `WINFORMS_UI`
- Update Directory.Build.props if needed for WPF-specific settings
- Configure NuGet package restore

**Task 0.7: Create Migration Testing Framework**
- Create `MigrationTestHelper.cs` for side-by-side comparison
- Create test data fixtures matching current WinForms test scenarios
- Document feature parity checklist
- Create automated UI test scaffolding (optional: use TestStack.White or Appium)

---

### PHASE 1 — CORE VIEWMODELS & DATA BINDING
**Goal:** Implement ViewModels for all business logic, ensuring complete data binding coverage.

**Duration:** 5-7 days  
**Dependencies:** Phase 0

#### Atomic Tasks:

**Task 1.1: Create MainWindowViewModel**
- Implement `MainWindowViewModel : ViewModelBase`
- Add `ObservableCollection<ItemViewModel> Items` property
- Add `ObservableCollection<ItemViewModel> FilteredItems` property
- Add `SearchCriteria CurrentSearchCriteria` property with change notifications
- Add `bool IsLoading` property for loading states
- Add `string StatusMessage` property
- Add `int ItemCount` property
- Add `ICommand OpenFileCommand`
- Add `ICommand RefreshCommand`
- Add `ICommand SearchCommand`
- Add `ICommand EditItemCommand` (takes ItemViewModel parameter)
- Add `ICommand OpenDatabaseToolsCommand`
- Inject `SearchService`, `IFileRepository` via constructor

**Task 1.2: Create ItemViewModel**
- Implement `ItemViewModel : ViewModelBase`
- Wrap `Item` entity with INotifyPropertyChanged properties
- Map all Item properties to ViewModel properties (dwGoodsID → GoodsId, etc.)
- Add `string FormattedPrice` computed property with thousand separators
- Add `string FormattedCharType` computed property (bitmask to string)
- Add `string FormattedMoneyType` computed property (enum to display string)
- Add `Brush PriceColor` computed property (conditional formatting for high prices)
- Add validation attributes for editable properties
- Implement `IEditableObject` for transaction-based editing

**Task 1.3: Create SearchViewModel**
- Implement `SearchViewModel : ViewModelBase`
- Add `SearchType SelectedSearchType` property
- Add `ObservableCollection<SearchType> AvailableSearchTypes` property
- Add `string SearchTerm` property with debounced change handler
- Add `CharacterType? SelectedCharacter` property (nullable for "All")
- Add `ObservableCollection<CharacterType> AvailableCharacters` property
- Add `ICommand ExecuteSearchCommand`
- Add `ICommand ClearSearchCommand`
- Inject `SearchService` via constructor

**Task 1.4: Create ItemEditorViewModel**
- Implement `ItemEditorViewModel : ViewModelBase`
- Add `ItemViewModel Item` property (editable)
- Add `ObservableCollection<GCITEM_KIND> ItemKinds` property
- Add `ObservableCollection<EMONEYTYPE> MoneyTypes` property
- Add `ObservableCollection<CharacterType> CharacterTypes` property
- Add `ObservableCollection<EPET_ITEM_KIND> PetKinds` property
- Add `ICommand SaveCommand` with validation
- Add `ICommand CancelCommand`
- Add `ICommand ValidateCommand` for real-time validation
- Add `Dictionary<string, string> ValidationErrors` property
- Inject `ItemWriter` service via constructor

**Task 1.5: Create DatabaseToolsViewModel**
- Implement `DatabaseToolsViewModel : ViewModelBase`
- Add `ObservableCollection<string> AvailableTasks` property
- Add `string SelectedTask` property
- Add `int ProgressValue` property (0-100)
- Add `string StatusMessage` property
- Add `bool IsGenerating` property
- Add `ICommand GenerateCommand` (toggles to CancelCommand when running)
- Add `ICommand CancelCommand`
- Inject `SqlGenerator`, `ExportService` via constructor

**Task 1.6: Create Value Converters**
- Create `BooleanToVisibilityConverter.cs` (standard WPF converter)
- Create `InverseBooleanConverter.cs` for negated boolean binding
- Create `PriceFormatterConverter.cs` for currency formatting
- Create `CharTypeToStringConverter.cs` for bitmask to display string
- Create `EnumToDisplayNameConverter.cs` for enum localization
- Create `NullToVisibilityConverter.cs` for null checks
- Create `MultiValueConverter.cs` base class for multi-binding
- Register all converters in `App.xaml` as resources

**Task 1.7: Create Validation Framework**
- Create `ValidationRule` base classes for common validations (IntRange, NonEmpty, etc.)
- Create `ValidationBehavior.cs` attached behavior for real-time validation
- Create `ErrorTemplate.xaml` for validation error display
- Create `ValidationHelper.cs` static class with validation methods
- Integrate with ViewModel validation properties

---

### PHASE 2 — MAIN WINDOW & NAVIGATION
**Goal:** Implement the main application window with search, filtering, and item list display.

**Duration:** 7-10 days  
**Dependencies:** Phase 1

#### Atomic Tasks:

**Task 2.1: Create MainWindow XAML**
- Create `MainWindow.xaml` with Grid layout
- Define Grid rows: Menu (Auto), SearchPanel (Auto), ItemList (Star), StatusBar (Auto)
- Define Grid columns for responsive layout
- Add `WindowBase` as base class
- Set window properties: Title, MinWidth, MinHeight, WindowStartupLocation
- Add window chrome styling (remove default title bar if using custom)

**Task 2.2: Implement Menu Bar**
- Create `MenuBar.xaml` UserControl
- Add Menu with File, Item, Tools, Help menus
- Implement File menu: Open (Ctrl+O), Refresh (F5), Exit
- Implement Item menu: New Item, Edit Item (placeholder)
- Implement Tools menu: Database Tools, Export Options (submenu)
- Implement Help menu: About, Credits
- Add keyboard shortcuts using `KeyBinding` elements
- Style menu items with Material Design icons (use MaterialDesignIcons NuGet)

**Task 2.3: Implement Search Panel**
- Create `SearchPanel.xaml` UserControl
- Use `StackPanel` or `UniformGrid` for horizontal layout
- Add `ComboBox` for SearchType with data binding to `SearchViewModel.SelectedSearchType`
- Add `TextBox` for SearchTerm with data binding and `UpdateSourceTrigger=PropertyChanged`
- Add `ComboBox` for Character filter with data binding
- Add `Button` for Search with `Command` binding
- Add loading indicator (spinner) bound to `IsLoading`
- Style controls with Material Design theme
- Add tooltips using `ToolTipService`

**Task 2.4: Implement Item List (DataGrid)**
- Create `ItemListView.xaml` UserControl
- Add `DataGrid` control with virtualization enabled (`VirtualizingPanel.IsVirtualizing="True"`)
- Configure columns: GoodsID, ItemName, Description, MoneyType, Price, CharType, NeedBlessing
- Set `ItemsSource` binding to `FilteredItems`
- Configure column widths (Auto, *, Auto, etc.)
- Add row selection mode: Single, FullRow
- Add double-click event handler bound to `EditItemCommand`
- Style DataGrid with Material Design theme
- Add sorting support (click column headers)
- Add conditional row formatting (high-price items)
- Implement row grouping (optional: by ItemKind)

**Task 2.5: Implement Status Bar**
- Create `StatusBar.xaml` UserControl
- Add `StatusBar` control with `StatusBarItem` children
- Add status message label bound to `StatusMessage`
- Add item count label bound to `ItemCount` with string format
- Add progress bar bound to `IsLoading` (visibility) and progress value
- Style with subtle background and text colors
- Add separator between status items

**Task 2.6: Implement MainWindow Code-Behind**
- Create `MainWindow.xaml.cs`
- Set `DataContext` to `MainWindowViewModel` (via DI or factory)
- Handle window events: `Loaded`, `Closing`, `KeyDown`
- Implement keyboard shortcuts (Ctrl+O, Ctrl+F, F5, Esc, Delete)
- Handle window state persistence (size, position) using settings
- Add window drag region if using custom chrome

**Task 2.7: Implement File Open Dialog**
- Create `FileDialogService.cs` implementing `IFileDialogService`
- Add `OpenFileDialog` wrapper method returning file path
- Add file filter: "STG Files (*.stg)|*.stg|All Files (*.*)|*.*"
- Integrate with `MainWindowViewModel.OpenFileCommand`
- Show error dialogs using `MessageBox` or custom dialog service

**Task 2.8: Add Loading States & Animations**
- Create `LoadingOverlay.xaml` UserControl with semi-transparent background
- Add animated spinner (use MaterialDesign ProgressBar or custom)
- Bind visibility to `IsLoading` property
- Add fade-in/fade-out animations using `Storyboard`
- Create `BusyIndicator.cs` attached behavior for any control

**Task 2.9: Implement Keyboard Navigation**
- Add `FocusManager` settings for logical focus navigation
- Configure Tab order using `TabIndex` properties
- Add `AccessText` for Alt-key shortcuts on buttons
- Implement `PreviewKeyDown` handlers for custom navigation
- Add keyboard tooltips showing shortcuts

---

### PHASE 3 — ITEM EDITOR DIALOG
**Goal:** Implement the item editing dialog with all property editors and validation.

**Duration:** 5-7 days  
**Dependencies:** Phase 1, Phase 2

#### Atomic Tasks:

**Task 3.1: Create ItemEditorWindow XAML**
- Create `ItemEditorWindow.xaml` with `Window` base
- Configure window: `WindowStyle="ToolWindow"`, `ResizeMode="CanResize"`, `SizeToContent="WidthAndHeight"`
- Add `ScrollViewer` for content overflow
- Create `Grid` layout with sections: Item Info, Details, Properties, Pet Config
- Add `StackPanel` for button bar (Save, Cancel) at bottom
- Style with Material Design card layout

**Task 3.2: Implement Item Information Section**
- Create `ItemInfoSection.xaml` UserControl
- Add `GroupBox` or `Expander` with "Item Information" header
- Add `Grid` with 2 columns (Label, Input)
- Add TextBox for ID (ReadOnly, disabled style)
- Add TextBox for Title with validation binding
- Add TextBox for Description (Multiline, `AcceptsReturn="True"`, `TextWrapping="Wrap"`)
- Bind to `ItemEditorViewModel.Item` properties
- Add validation error display using `Validation.ErrorTemplate`

**Task 3.3: Implement Details Section**
- Create `ItemDetailsSection.xaml` UserControl
- Add `GroupBox` with "Details" header
- Create `UniformGrid` or `Grid` with 2 columns, 4 rows
- Add TextBoxes for: Level, Recom, Price, Attack, Defense, HP, SetNum, Period
- Add `NumericUpDown` custom control or TextBox with numeric validation
- Bind all fields to ViewModel with `UpdateSourceTrigger=PropertyChanged`
- Add input validation rules (range, format)

**Task 3.4: Implement Properties Section**
- Create `ItemPropertiesSection.xaml` UserControl
- Add `GroupBox` with "Properties" header
- Create `Grid` layout (2x3 or 4x2)
- Add `ComboBox` for ItemKind with enum binding
- Add `ComboBox` for MoneyType with enum binding
- Add `ComboBox` for CharacterType with enum binding
- Add `ComboBox` for CharacterJob (1ST, 2ND, 3RD, 4TH)
- Add `TextBox` for SlotPosition with numeric validation
- Add `CheckBox` for "Show in Shop" (bNotBuyItem inverse)
- Style ComboBoxes with Material Design dropdown

**Task 3.5: Implement Pet Configuration Section**
- Create `ItemPetSection.xaml` UserControl
- Add `GroupBox` with "Pet Configuration" header
- Create `Grid` layout
- Add `ComboBox` for PetKind
- Add `ComboBox` for PetItemAttribute
- Add `TextBox` for PetAttribute (numeric)
- Add `CheckBox` for "Supply Pet Food"
- Add `TextBox` for PetSlot (numeric)
- Add `TextBox` for SkillID (numeric)
- Bind all to ViewModel properties

**Task 3.6: Implement Save/Cancel Buttons**
- Add `StackPanel` with `Orientation="Horizontal"` and `HorizontalAlignment="Right"`
- Add `Button` for Save with `Command` binding to `SaveCommand`
- Style Save button as primary (Material Design accent)
- Add `Button` for Cancel with `Command` binding to `CancelCommand`
- Add keyboard shortcuts: Enter (Save), Esc (Cancel)
- Disable Save button when validation errors exist

**Task 3.7: Implement Real-Time Validation**
- Add `ValidationRule` for each input field
- Create `IntRangeValidationRule` for numeric fields
- Create `RequiredValidationRule` for mandatory fields
- Create `StringLengthValidationRule` for text fields
- Bind `Validation.ErrorTemplate` to custom error template
- Show validation errors inline below each field
- Update ViewModel `ValidationErrors` dictionary on property change

**Task 3.8: Implement ItemEditorWindow Code-Behind**
- Create `ItemEditorWindow.xaml.cs`
- Set `DataContext` to `ItemEditorViewModel` (via constructor parameter)
- Handle `Window.Closing` event to prompt on unsaved changes
- Implement `DialogResult` pattern (return true/false on Save/Cancel)
- Handle window size/position persistence

**Task 3.9: Create Custom Numeric Input Control**
- Create `NumericTextBox.xaml` UserControl
- Inherit from `TextBox` or create custom control
- Add `DependencyProperty` for `Minimum`, `Maximum`, `Value`
- Implement numeric-only input filtering
- Add up/down arrow buttons (optional)
- Add validation for range
- Style with Material Design

**Task 3.10: Integrate with MainWindow**
- Modify `MainWindowViewModel.EditItemCommand` to open `ItemEditorWindow`
- Use `IDialogService` to show modal dialog
- Handle dialog result (Save/Cancel)
- Refresh item list if item was saved
- Update `ItemViewModel` in collection if edited

---

### PHASE 4 — DATABASE TOOLS DIALOG
**Goal:** Implement the database tools dialog with progress tracking and task execution.

**Duration:** 3-5 days  
**Dependencies:** Phase 1, Phase 2

#### Atomic Tasks:

**Task 4.1: Create DatabaseToolsWindow XAML**
- Create `DatabaseToolsWindow.xaml`
- Configure window: `WindowStyle="ToolWindow"`, `ResizeMode="NoResize"`
- Add `StackPanel` with vertical orientation
- Add spacing between controls using `Margin`

**Task 4.2: Implement Task Selection**
- Add `Label` for "Task:"
- Add `ComboBox` bound to `AvailableTasks`
- Bind `SelectedItem` to `SelectedTask`
- Style ComboBox with Material Design

**Task 4.3: Implement Progress Display**
- Add `ProgressBar` bound to `ProgressValue` (0-100)
- Add `Label` for status message bound to `StatusMessage`
- Style progress bar with Material Design indeterminate style option
- Add percentage display label (computed from ProgressValue)

**Task 4.4: Implement Generate/Cancel Button**
- Add `Button` with `Content` bound to button text ("Generate" or "Cancel")
- Bind `Command` to `GenerateCommand` or `CancelCommand` (toggle based on `IsGenerating`)
- Style as primary button
- Disable ComboBox when `IsGenerating` is true

**Task 4.5: Implement DatabaseToolsWindow Code-Behind**
- Create `DatabaseToolsWindow.xaml.cs`
- Set `DataContext` to `DatabaseToolsViewModel` (via constructor)
- Handle window closing to cancel operation if running
- Show completion message on success

**Task 4.6: Implement Async Task Execution**
- Update `DatabaseToolsViewModel.GenerateCommand` to execute async operation
- Use `IProgress<int>` for progress reporting
- Handle cancellation via `CancellationToken`
- Update `IsGenerating` property during execution
- Show error dialogs on exceptions

**Task 4.7: Add File Save Dialog Integration**
- Create `SaveFileDialogService.cs` implementing `ISaveFileDialogService`
- Integrate with `ExportService` to save generated SQL files
- Show success notification after file save

---

### PHASE 5 — THEME SYSTEM & STYLING
**Goal:** Implement comprehensive theming with Material Design 3.0, dark/light modes, and custom styling.

**Duration:** 5-7 days  
**Dependencies:** Phase 0, Phase 2

#### Atomic Tasks:

**Task 5.1: Install Material Design Libraries**
- Install `MaterialDesignThemes` NuGet package
- Install `MaterialDesignColors` NuGet package
- Install `MaterialDesignIcons` NuGet package (or use font-based icons)
- Configure `App.xaml` to include Material Design resource dictionaries
- Set primary and accent color swatches

**Task 5.2: Create Theme Resource Dictionaries**
- Create `Themes/LightTheme.xaml` ResourceDictionary
- Create `Themes/DarkTheme.xaml` ResourceDictionary
- Define color brushes: Primary, Secondary, Background, Surface, TextPrimary, TextSecondary
- Define control templates for Button, TextBox, ComboBox, DataGrid
- Define styles for common controls
- Merge into `App.xaml` based on selected theme

**Task 5.3: Implement Theme Switching**
- Update `ThemeManager.cs` to load/unload theme dictionaries
- Add `CurrentTheme` property with change notification
- Add `SwitchTheme(AppTheme theme)` method
- Persist theme selection in user settings
- Add theme toggle in settings or menu

**Task 5.4: Create Custom Control Styles**
- Create `ButtonStyles.xaml` with Primary, Secondary, Text button variants
- Create `TextBoxStyles.xaml` with Material Design outlined/filled variants
- Create `ComboBoxStyles.xaml` with Material Design styling
- Create `DataGridStyles.xaml` with alternating rows, hover effects
- Create `CardStyles.xaml` for card-based layouts (elevation, shadows)

**Task 5.5: Implement Ripple Effects**
- Add Material Design ripple effect to buttons
- Use `RippleAssist` attached property from MaterialDesign
- Configure ripple color based on button style

**Task 5.6: Add Icon Support**
- Install icon font (MaterialDesignIcons or FontAwesome)
- Create `IconHelper.cs` for icon name to character mapping
- Add `Icon` property to buttons using `TextBlock` with icon font
- Replace text-based icons with font icons in menus

**Task 5.7: Implement Elevation & Shadows**
- Add elevation system using Material Design `Elevation` attached property
- Apply elevation to cards, dialogs, floating action buttons
- Configure shadow colors for light/dark themes

**Task 5.8: Create Animation System**
- Define `Storyboard` resources for common animations (fade, slide, scale)
- Create `AnimationHelper.cs` for programmatic animation triggers
- Add page transition animations (optional)
- Add loading spinner animations

**Task 5.9: Implement Responsive Layout**
- Add `ResponsiveBehavior.cs` attached behavior for adaptive layouts
- Create breakpoint system (Small, Medium, Large, XLarge)
- Adjust control visibility/sizing based on window size
- Use `Grid` with `ColumnDefinition` and `RowDefinition` star sizing
- Test at different DPI settings (96, 120, 144, 192)

**Task 5.10: Add Accessibility Support**
- Add `AutomationProperties` to all interactive controls
- Set `AutomationProperties.Name` for screen readers
- Set `AutomationProperties.HelpText` for tooltips
- Configure keyboard navigation with `TabIndex`
- Test with screen reader (Narrator)

---

### PHASE 6 — PERFORMANCE OPTIMIZATION
**Goal:** Optimize UI performance for large datasets, smooth scrolling, and responsive interactions.

**Duration:** 4-6 days  
**Dependencies:** Phase 2, Phase 3

#### Atomic Tasks:

**Task 6.1: Optimize DataGrid Virtualization**
- Enable `VirtualizingPanel.IsVirtualizing="True"` on DataGrid
- Enable `VirtualizingPanel.VirtualizationMode="Recycling"`
- Set `VirtualizingPanel.ScrollUnit="Pixel"` for smooth scrolling
- Configure `DataGrid.EnableRowVirtualization="True"`
- Test with 10,000+ items

**Task 6.2: Implement Data Virtualization for Item List**
- Create `VirtualizingCollection<T>` wrapper if needed
- Use `AsyncVirtualizingCollection` for async data loading
- Implement `IItemsProvider<T>` interface for data fetching
- Add pagination or incremental loading

**Task 6.3: Optimize Property Change Notifications**
- Review ViewModel property setters for unnecessary notifications
- Use `SetProperty` helper to only notify if value changed
- Batch property changes using `BeginUpdate`/`EndUpdate` pattern
- Use `Dispatcher.BeginInvoke` for non-critical UI updates

**Task 6.4: Implement Lazy Loading**
- Load item details on-demand (when row expanded or edited)
- Defer image loading if icons are added later
- Load enum lists only when dialogs open

**Task 6.5: Add Caching for Computed Properties**
- Cache `FormattedPrice`, `FormattedCharType` computed properties
- Invalidate cache on source property change
- Use weak references if needed for memory efficiency

**Task 6.6: Optimize Search Performance**
- Implement debouncing for search text input (300ms delay)
- Use `Task.Run` for search operations on background thread
- Implement search result caching
- Add search cancellation support

**Task 6.7: Profile UI Thread Performance**
- Use Visual Studio Performance Profiler
- Identify UI thread blocking operations
- Move heavy computations to background threads
- Use `ConfigureAwait(false)` in async methods

**Task 6.8: Optimize XAML Parsing**
- Minimize XAML complexity (avoid deep nesting)
- Use `x:Shared="False"` for templates if needed
- Pre-compile XAML if possible (XamlCompilation)
- Remove unused resources from merged dictionaries

**Task 6.9: Implement Progressive Rendering**
- Show skeleton loaders while data loads
- Render visible items first, then load remaining
- Use `ItemsControl` virtualization for large lists
- Add "Load More" button for pagination (optional)

**Task 6.10: Memory Management**
- Dispose ViewModels when windows close
- Unsubscribe from events in `Dispose` methods
- Use weak event patterns for long-lived subscriptions
- Profile memory usage with dotMemory or PerfView

---

### PHASE 7 — ADVANCED FEATURES & POLISH
**Goal:** Add advanced UI features, animations, and polish for production-ready experience.

**Duration:** 5-7 days  
**Dependencies:** Phase 2, Phase 3, Phase 4, Phase 5

#### Atomic Tasks:

**Task 7.1: Implement Undo/Redo System**
- Create `UndoRedoService.cs` with command history stack
- Implement `IUndoableCommand` interface
- Add Undo/Redo commands to ViewModels
- Add keyboard shortcuts (Ctrl+Z, Ctrl+Y)
- Add Undo/Redo buttons to toolbar

**Task 7.2: Add Context Menus**
- Create `ItemListContextMenu.xaml` with right-click options
- Add menu items: Edit, Delete, Copy, Properties
- Bind commands to ViewModel
- Style with Material Design

**Task 7.3: Implement Drag & Drop**
- Add drag support for item list (reorder, export)
- Implement `IDropTarget` for file drop on main window
- Add visual feedback during drag operations
- Handle drag cancellation

**Task 7.4: Add Toolbar with Quick Actions**
- Create `ToolBar.xaml` UserControl
- Add buttons: New Item, Edit, Delete, Refresh, Export
- Add separator groups
- Style with Material Design icons
- Bind commands to ViewModel

**Task 7.5: Implement Search History**
- Create `SearchHistoryService.cs` to store recent searches
- Add dropdown to search box showing history
- Persist history to user settings
- Add "Clear History" option

**Task 7.6: Add Export Options Dialog**
- Create `ExportOptionsWindow.xaml`
- Add options: Format (SQL, CSV, Excel), File path, Filters
- Bind to `ExportViewModel`
- Integrate with existing export services

**Task 7.7: Implement Settings Window**
- Create `SettingsWindow.xaml`
- Add settings: Theme, Default file path, Auto-save, Validation rules
- Persist settings using `ApplicationSettingsBase` or JSON file
- Add "Reset to Defaults" button

**Task 7.8: Add Notification System**
- Create `NotificationService.cs` for toast notifications
- Create `ToastNotification.xaml` UserControl
- Show notifications for: Save success, Export complete, Errors
- Add auto-dismiss with fade animation
- Position notifications (top-right corner)

**Task 7.9: Implement Multi-Select in Item List**
- Enable `SelectionMode="Extended"` on DataGrid
- Add bulk operations: Delete Selected, Export Selected, Edit Selected
- Show selection count in status bar
- Add "Select All" / "Deselect All" commands

**Task 7.10: Add Keyboard Shortcuts Help**
- Create `KeyboardShortcutsWindow.xaml` showing all shortcuts
- Add menu item "Help > Keyboard Shortcuts"
- Display shortcuts in categorized groups
- Style as modal dialog

**Task 7.11: Implement Auto-Save**
- Create `AutoSaveService.cs` with configurable interval
- Save item changes automatically (if enabled in settings)
- Show auto-save indicator in status bar
- Handle conflicts if file changed externally

**Task 7.12: Add Splash Screen**
- Create `SplashScreen.xaml` window
- Show application logo, version, loading progress
- Display during application startup
- Close when main window loads

**Task 7.13: Implement Recent Files Menu**
- Create `RecentFilesService.cs` to track opened files
- Add "File > Recent Files" submenu
- Persist recent files list to settings
- Limit to 10 most recent files

**Task 7.14: Add Export Preview**
- Create `ExportPreviewWindow.xaml` showing generated SQL/CSV
- Add syntax highlighting for SQL (use AvalonEdit or similar)
- Allow editing before saving
- Add "Copy to Clipboard" button

---

### PHASE 8 — TESTING & VALIDATION
**Goal:** Comprehensive testing of all UI functionality, performance, and user experience.

**Duration:** 5-7 days  
**Dependencies:** All previous phases

#### Atomic Tasks:

**Task 8.1: Create UI Test Framework**
- Install `FlaUI` or `TestStack.White` for WPF UI testing
- Create test base class `UITestBase.cs`
- Create test fixtures for each window/view
- Add test data factories

**Task 8.2: Test MainWindow Functionality**
- Test file open dialog and file loading
- Test search functionality with various criteria
- Test item list display and selection
- Test keyboard shortcuts
- Test menu items
- Test status bar updates

**Task 8.3: Test ItemEditor Functionality**
- Test all input fields and validation
- Test save/cancel operations
- Test enum dropdowns
- Test numeric input validation
- Test error display
- Test unsaved changes warning

**Task 8.4: Test DatabaseTools Functionality**
- Test all task types (Sort To DB, Price To DB, etc.)
- Test progress reporting
- Test cancellation
- Test error handling
- Test file generation

**Task 8.5: Test Theme Switching**
- Test light/dark theme switching
- Test theme persistence
- Test all controls in both themes
- Test color contrast for accessibility

**Task 8.6: Performance Testing**
- Load test with 10,000+ items
- Measure search response time
- Measure file load time
- Measure UI responsiveness (FPS during scrolling)
- Memory leak testing (open/close windows 100 times)

**Task 8.7: Accessibility Testing**
- Test with screen reader (Narrator)
- Test keyboard navigation (Tab, Arrow keys, Enter, Esc)
- Test high contrast mode
- Test at different DPI settings (96, 120, 144, 192)
- Validate color contrast ratios (WCAG AA)

**Task 8.8: Cross-Platform Testing (if applicable)**
- Test on Windows 10
- Test on Windows 11
- Test on different screen resolutions
- Test on touch devices (if supported)

**Task 8.9: User Acceptance Testing**
- Create UAT test scenarios document
- Test all user workflows end-to-end
- Document bugs and issues
- Prioritize fixes

**Task 8.10: Regression Testing**
- Compare functionality with WinForms version
- Verify feature parity checklist
- Test edge cases and error conditions
- Test with corrupted/invalid data files

---

### PHASE 9 — DOCUMENTATION & DEPLOYMENT
**Goal:** Complete documentation and prepare for deployment.

**Duration:** 3-5 days  
**Dependencies:** Phase 8

#### Atomic Tasks:

**Task 9.1: Create User Documentation**
- Write user manual with screenshots
- Document all features and workflows
- Create keyboard shortcuts reference
- Add troubleshooting section
- Create video tutorials (optional)

**Task 9.2: Create Developer Documentation**
- Document MVVM architecture
- Document ViewModel patterns
- Document custom controls and behaviors
- Create code style guide
- Add XML comments to all public APIs

**Task 9.3: Create Deployment Package**
- Configure application manifest
- Set application icon
- Configure version information
- Create installer (WiX, InnoSetup, or MSIX)
- Add prerequisites (.NET 8.0 runtime)

**Task 9.4: Setup CI/CD Pipeline**
- Configure build pipeline (Azure DevOps, GitHub Actions)
- Add automated tests to pipeline
- Configure code coverage reporting
- Add automated deployment to test environment

**Task 9.5: Create Migration Guide**
- Document migration from WinForms to WPF
- List breaking changes (if any)
- Provide upgrade instructions
- Create rollback plan

**Task 9.6: Performance Benchmarking**
- Document performance metrics
- Compare with WinForms version
- Create performance tuning guide
- Document known limitations

**Task 9.7: Security Review**
- Review data handling (file I/O, database connections)
- Review user input validation
- Review error message content (no sensitive data)
- Add security best practices documentation

**Task 9.8: Final Code Review**
- Review all code for consistency
- Remove debug code and comments
- Optimize imports and namespaces
- Run code analysis tools (SonarQube, ReSharper)

---

## 4. VALIDATION CHECKLIST

### Functional Requirements
- [ ] All WinForms features replicated in WPF
- [ ] File open/close operations work correctly
- [ ] Item search by all criteria functions properly
- [ ] Item editing saves changes correctly
- [ ] Database tools generate valid SQL files
- [ ] All keyboard shortcuts work
- [ ] All menu items function correctly
- [ ] Progress indicators update during long operations
- [ ] Error messages display appropriately
- [ ] Validation prevents invalid data entry

### Technical Requirements
- [ ] MVVM pattern implemented consistently
- [ ] All ViewModels implement INotifyPropertyChanged
- [ ] All commands use ICommand pattern
- [ ] Data binding works for all properties
- [ ] Theme switching works without errors
- [ ] Virtualization enabled for large lists
- [ ] No memory leaks (tested with 100 open/close cycles)
- [ ] UI remains responsive under load
- [ ] All async operations use proper cancellation
- [ ] Dependency injection configured correctly

### UI/UX Requirements
- [ ] Material Design 3.0 guidelines followed
- [ ] Dark and light themes both functional
- [ ] All controls styled consistently
- [ ] Animations smooth and performant
- [ ] Responsive layout works at different window sizes
- [ ] High DPI scaling works correctly
- [ ] Keyboard navigation logical and complete
- [ ] Tooltips provide helpful information
- [ ] Error states clearly indicated
- [ ] Loading states provide user feedback

### Performance Requirements
- [ ] Application starts in < 3 seconds
- [ ] File load (10,000 items) completes in < 5 seconds
- [ ] Search results appear in < 500ms
- [ ] UI remains at 60 FPS during scrolling
- [ ] Memory usage stable (no growth over time)
- [ ] No UI thread blocking operations

### Accessibility Requirements
- [ ] Screen reader compatible (Narrator tested)
- [ ] Keyboard navigation complete (no mouse-only operations)
- [ ] Color contrast meets WCAG AA standards
- [ ] All interactive elements have accessible names
- [ ] Focus indicators visible
- [ ] High contrast mode supported

### Documentation Requirements
- [ ] User manual complete with screenshots
- [ ] Developer documentation complete
- [ ] API documentation generated (XML comments)
- [ ] Migration guide available
- [ ] Known issues documented

---

## 5. SUCCESS CRITERIA

**Absolute Clarity:**
- Every task is atomic and unambiguous
- Dependencies explicitly stated
- Acceptance criteria defined for each task

**No Internal Contradictions:**
- Architecture decisions consistent across phases
- Naming conventions uniform
- Design patterns applied consistently

**Reusable Outcome:**
- MVVM framework reusable for future features
- Theme system extensible
- Custom controls reusable
- Service layer unchanged (backward compatible)

**Zero Generic Content:**
- All tasks specific to this application
- All code examples use actual class/namespace names
- All UI mockups reference actual features

---

## 6. TECHNOLOGY STACK

**UI Framework:** WPF (.NET 8.0)  
**Design System:** Material Design 3.0 (MaterialDesignThemes)  
**Architecture:** MVVM Pattern  
**Dependency Injection:** Microsoft.Extensions.DependencyInjection  
**Icons:** MaterialDesignIcons  
**Testing:** FlaUI or TestStack.White (UI), xUnit (Unit)  
**Build Tool:** MSBuild / .NET SDK  
**Package Manager:** NuGet  

**Key NuGet Packages:**
- `MaterialDesignThemes` (v4.x)
- `MaterialDesignColors` (v2.x)
- `Microsoft.Extensions.DependencyInjection` (v8.x)
- `Microsoft.Extensions.Hosting` (v8.x)
- `CommunityToolkit.Mvvm` (v8.x) - Optional, provides ViewModelBase, RelayCommand

---

## 7. ESTIMATED TIMELINE

**Total Duration:** 45-65 days (9-13 weeks)

**Phase Breakdown:**
- Phase 0: 3-5 days
- Phase 1: 5-7 days
- Phase 2: 7-10 days
- Phase 3: 5-7 days
- Phase 4: 3-5 days
- Phase 5: 5-7 days
- Phase 6: 4-6 days
- Phase 7: 5-7 days
- Phase 8: 5-7 days
- Phase 9: 3-5 days

**Team Size Recommendation:** 2-3 developers
- 1 Senior WPF/MVVM specialist
- 1-2 Mid-level developers

---

## 8. RISK MITIGATION

**Risk 1: Learning Curve for WPF**
- *Mitigation:* Provide WPF training sessions, pair programming, code reviews

**Risk 2: Performance with Large Datasets**
- *Mitigation:* Early performance testing, virtualization from start, profiling tools

**Risk 3: Theme System Complexity**
- *Mitigation:* Use proven Material Design library, incremental theme implementation

**Risk 4: Migration Breaking Existing Functionality**
- *Mitigation:* Maintain WinForms version in parallel, feature parity testing, gradual rollout

**Risk 5: Timeline Overruns**
- *Mitigation:* Prioritize core features, defer advanced features to post-MVP, regular sprint reviews

---

## 9. POST-MIGRATION ENHANCEMENTS (Future Phases)

**Phase 10: Advanced Features**
- Multi-language support (localization)
- Plugin system architecture
- Advanced filtering and sorting
- Export to additional formats (JSON, XML)
- Cloud sync capabilities

**Phase 11: Mobile Companion App**
- REST API for data access
- Mobile app for item browsing (read-only)
- Cross-platform data synchronization

**Phase 12: Analytics & Reporting**
- Usage analytics dashboard
- Export statistics
- Performance monitoring

---

**END OF DOCUMENT**
