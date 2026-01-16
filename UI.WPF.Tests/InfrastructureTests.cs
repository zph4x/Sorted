using NUnit.Framework;
using Sorted.UI.WPF.Tests.Fixtures;
using Sorted.Core.Entities;

namespace Sorted.UI.WPF.Tests
{
    [TestFixture]
    public class InfrastructureTests
    {
        [Test]
        public void VerifyTestHelperComparison()
        {
            // Arrange
            var item1 = TestFixtures.CreateTestItem();
            var item2 = TestFixtures.CreateTestItem();

            // Act & Assert
            // Should pass for identical items
            MigrationTestHelper.AssertPropertiesEqual(item1, item2);
        }

        [Test]
        public void VerifyTestHelperDetectsDifferences()
        {
            // Arrange
            var item1 = TestFixtures.CreateTestItem();
            var item2 = TestFixtures.CreateTestItem();
            item2.szItemName = "Different Name";

            // Act & Assert
            // Should fail
            Assert.Throws<AssertionException>(() => MigrationTestHelper.AssertPropertiesEqual(item1, item2));
        }
    }
}
