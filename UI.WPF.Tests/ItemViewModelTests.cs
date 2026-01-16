using System;
using System.ComponentModel.DataAnnotations;
using System.Windows.Media;
using NUnit.Framework;
using Sorted.Core.Entities;
using Sorted.Core.Enums;
using Sorted.UI.WPF.ViewModels;

namespace Sorted.UI.WPF.Tests
{
    [TestFixture]
    public class ItemViewModelTests
    {
        [Test]
        public void Constructor_ShouldInitializeWithItem()
        {
            var item = new Item { dwGoodsID = 123, szItemName = "TestItem" };
            var viewModel = new ItemViewModel(item);

            Assert.That(viewModel.GoodsId, Is.EqualTo(123));
            Assert.That(viewModel.ItemName, Is.EqualTo("TestItem"));
        }

        [Test]
        public void PropertyChange_ShouldUpdateUnderlyingItem()
        {
            var item = new Item();
            var viewModel = new ItemViewModel(item);

            viewModel.ItemName = "NewName";
            viewModel.Price = 500;

            Assert.That(item.szItemName, Is.EqualTo("NewName"));
            Assert.That(item.dwPrice, Is.EqualTo(500));
        }

        [Test]
        public void FormattedPrice_ShouldFormatCorrectly()
        {
            var item = new Item { dwPrice = 1234567 };
            var viewModel = new ItemViewModel(item);

            Assert.That(viewModel.FormattedPrice, Is.EqualTo("1,234,567"));
        }

        [Test]
        public void PriceColor_ShouldReturnDarkRed_WhenPriceIsHigh()
        {
            var item = new Item { dwPrice = 500001 };
            var viewModel = new ItemViewModel(item);

            Assert.That(viewModel.PriceColor, Is.EqualTo(Brushes.DarkRed));
        }

        [Test]
        public void PriceColor_ShouldReturnBlack_WhenPriceIsLow()
        {
            var item = new Item { dwPrice = 500000 };
            var viewModel = new ItemViewModel(item);

            Assert.That(viewModel.PriceColor, Is.EqualTo(Brushes.Black));
        }

        [Test]
        public void FormattedCharType_ShouldReturnEnumString()
        {
            var item = new Item { dwCharType = (int)ECharType.Elesis };
            var viewModel = new ItemViewModel(item);

            Assert.That(viewModel.FormattedCharType, Is.EqualTo("Elesis"));
        }

        [Test]
        public void BeginEdit_ShouldBackupState()
        {
            var item = new Item { szItemName = "Original", dwPrice = 100 };
            var viewModel = new ItemViewModel(item);

            viewModel.BeginEdit();
            viewModel.ItemName = "Changed";
            viewModel.Price = 200;

            Assert.That(viewModel.ItemName, Is.EqualTo("Changed"));
            Assert.That(item.szItemName, Is.EqualTo("Changed"));
        }

        [Test]
        public void CancelEdit_ShouldRestoreState()
        {
            var item = new Item { szItemName = "Original", dwPrice = 100 };
            var viewModel = new ItemViewModel(item);

            viewModel.BeginEdit();
            viewModel.ItemName = "Changed";
            viewModel.Price = 200;
            viewModel.CancelEdit();

            Assert.That(viewModel.ItemName, Is.EqualTo("Original"));
            Assert.That(viewModel.Price, Is.EqualTo(100));
            Assert.That(item.szItemName, Is.EqualTo("Original"));
            Assert.That(item.dwPrice, Is.EqualTo(100));
        }

        [Test]
        public void EndEdit_ShouldCommitState()
        {
            var item = new Item { szItemName = "Original", dwPrice = 100 };
            var viewModel = new ItemViewModel(item);

            viewModel.BeginEdit();
            viewModel.ItemName = "Changed";
            viewModel.EndEdit();

            // Should remain changed
            Assert.That(viewModel.ItemName, Is.EqualTo("Changed"));
            Assert.That(item.szItemName, Is.EqualTo("Changed"));
            
            // Try cancel after end edit - should do nothing (no active transaction)
            viewModel.CancelEdit();
            Assert.That(viewModel.ItemName, Is.EqualTo("Changed"));
        }

        [Test]
        public void Validation_ShouldFail_WhenNameIsEmpty()
        {
            var item = new Item { szItemName = "" };
            var viewModel = new ItemViewModel(item);

            var context = new ValidationContext(viewModel) { MemberName = "ItemName" };
            var results = new System.Collections.Generic.List<ValidationResult>();
            
            bool isValid = Validator.TryValidateProperty(viewModel.ItemName, context, results);
            
            Assert.That(isValid, Is.False);
            Assert.That(results[0].ErrorMessage, Does.Contain("Item Name is required"));
        }

        [Test]
        public void Validation_ShouldFail_WhenPriceIsNegative()
        {
            var item = new Item { dwPrice = -1 };
            var viewModel = new ItemViewModel(item);
            
            var context = new ValidationContext(viewModel) { MemberName = "Price" };
            var results = new System.Collections.Generic.List<ValidationResult>();
            
            bool isValid = Validator.TryValidateProperty(viewModel.Price, context, results);

            Assert.That(isValid, Is.False);
        }
    }
}
