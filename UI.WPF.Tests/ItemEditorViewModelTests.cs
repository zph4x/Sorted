using NUnit.Framework;
using Sorted.Core.Entities;
using Sorted.Core.Enums;
using Sorted.Infrastructure.IO;
using Sorted.UI.WPF.ViewModels;
using System.IO;
using System.Linq;

namespace Sorted.UI.WPF.Tests
{
    [TestFixture]
    public class ItemEditorViewModelTests
    {
        private ItemWriter _itemWriter;
        private MemoryStream _memoryStream;

        [SetUp]
        public void Setup()
        {
            _memoryStream = new MemoryStream();
            _itemWriter = new ItemWriter(_memoryStream);
        }

        [TearDown]
        public void TearDown()
        {
            _itemWriter.Dispose();
            _memoryStream.Dispose();
        }

        [Test]
        public void Constructor_ShouldInitializeCollections()
        {
            var editor = new ItemEditorViewModel(_itemWriter);

            Assert.That(editor.ItemKinds, Is.Not.Empty);
            Assert.That(editor.MoneyTypes, Is.Not.Empty);
            Assert.That(editor.CharacterTypes, Is.Not.Empty);
            Assert.That(editor.PetKinds, Is.Not.Empty);
        }

        [Test]
        public void SettingItem_ShouldTriggerBeginEdit()
        {
            var editor = new ItemEditorViewModel(_itemWriter);
            var item = new Item { szItemName = "Original" };
            var itemViewModel = new ItemViewModel(item);

            editor.Item = itemViewModel;
            
            // Modify item
            itemViewModel.ItemName = "Modified";
            
            // Cancel to check if it reverts - which implies BeginEdit was called
            editor.CancelCommand.Execute(null);

            Assert.That(itemViewModel.ItemName, Is.EqualTo("Original"));
        }

        [Test]
        public void SaveCommand_ShouldValidateAndCommit()
        {
            var editor = new ItemEditorViewModel(_itemWriter);
            var item = new Item { szItemName = "Original", dwPrice = 100 };
            var itemViewModel = new ItemViewModel(item);
            
            editor.Item = itemViewModel;
            itemViewModel.ItemName = "Modified"; // Valid change
            
            Assert.That(editor.SaveCommand.CanExecute(null), Is.True);
            
            editor.SaveCommand.Execute(null);
            
            Assert.That(itemViewModel.ItemName, Is.EqualTo("Modified"));
            Assert.That(editor.ValidationErrors, Is.Empty);
            
            // Verify changes are committed by trying to cancel
            itemViewModel.CancelEdit();
            Assert.That(itemViewModel.ItemName, Is.EqualTo("Modified"));
        }

        [Test]
        public void SaveCommand_ShouldFailValidation_WhenInvalid()
        {
            var editor = new ItemEditorViewModel(_itemWriter);
            var item = new Item { szItemName = "Original" };
            var itemViewModel = new ItemViewModel(item);

            editor.Item = itemViewModel;
            itemViewModel.ItemName = ""; // Invalid (Required)

            editor.SaveCommand.Execute(null);

            Assert.That(editor.ValidationErrors, Is.Not.Empty);
            Assert.That(editor.ValidationErrors.ContainsKey("ItemName"), Is.True);
        }

        [Test]
        public void ValidateCommand_ShouldPopulateErrors()
        {
            var editor = new ItemEditorViewModel(_itemWriter);
            var item = new Item { szItemName = "" }; // Invalid
            var itemViewModel = new ItemViewModel(item);

            editor.Item = itemViewModel;
            editor.ValidateCommand.Execute(null);

            Assert.That(editor.ValidationErrors.ContainsKey("ItemName"), Is.True);
        }
    }
}
