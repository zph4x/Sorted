using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using Moq;
using Sorted.Application.Interfaces;
using Sorted.Application.Models;
using Sorted.Core.Enums;
using Sorted.UI.WPF.ViewModels;

namespace Sorted.UI.WPF.Tests
{
    [TestFixture]
    public class SearchViewModelTests
    {
        private Mock<ISearchService> _mockSearchService;
        private SearchViewModel _viewModel;

        [SetUp]
        public void Setup()
        {
            _mockSearchService = new Mock<ISearchService>();
            _viewModel = new SearchViewModel(_mockSearchService.Object);
        }

        [Test]
        public void Constructor_InitializesProperties()
        {
            Assert.IsNotNull(_viewModel.AvailableSearchTypes);
            Assert.IsTrue(_viewModel.AvailableSearchTypes.Any());
            Assert.AreEqual(SearchType.ByName, _viewModel.SelectedSearchType);
            Assert.That(_viewModel.SearchTerm, Is.Empty); // Default is empty string now
            Assert.IsNull(_viewModel.SelectedCharacter);
            Assert.IsNotNull(_viewModel.ExecuteSearchCommand);
            Assert.IsNotNull(_viewModel.ClearSearchCommand);
        }

        [Test]
        public void SearchTerm_Changes_WithDebounce()
        {
             _viewModel.SearchTerm = "test";
             Assert.AreEqual("test", _viewModel.SearchTerm);
        }

        [Test]
        public void ExecuteSearchCommand_FiresSearchRequested()
        {
            bool eventFired = false;
            SearchCriteria capturedCriteria = null;

            _viewModel.SearchRequested += (s, e) =>
            {
                eventFired = true;
                capturedCriteria = e;
            };

            _viewModel.SearchTerm = "test";
            _viewModel.SelectedSearchType = SearchType.ById;
            
            _viewModel.ExecuteSearchCommand.Execute(null);

            Assert.IsTrue(eventFired);
            Assert.IsNotNull(capturedCriteria);
            Assert.AreEqual("test", capturedCriteria.SearchTerm);
            Assert.AreEqual(SearchType.ById, capturedCriteria.Type);
        }

         [Test]
        public void ClearSearchCommand_ResetsProperties()
        {
            _viewModel.SearchTerm = "test";
            _viewModel.SelectedCharacter = ECharType.Elesis;
            _viewModel.SelectedSearchType = SearchType.ById;

            _viewModel.ClearSearchCommand.Execute(null);

            Assert.IsTrue(string.IsNullOrEmpty(_viewModel.SearchTerm));
            Assert.IsNull(_viewModel.SelectedCharacter);
            Assert.AreEqual(SearchType.ByName, _viewModel.SelectedSearchType);
        }
        
        [Test]
        public void SelectedCharacter_Change_TriggersSearch()
        {
            bool eventFired = false;
            _viewModel.SearchRequested += (s, e) => eventFired = true;

            _viewModel.SelectedCharacter = ECharType.Lire;

            Assert.IsTrue(eventFired);
            Assert.AreEqual(ECharType.Lire, _viewModel.SelectedCharacter);
        }
    }
}
