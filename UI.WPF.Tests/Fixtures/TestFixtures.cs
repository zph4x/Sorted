using Sorted.Core.Entities;

namespace Sorted.UI.WPF.Tests.Fixtures
{
    public static class TestFixtures
    {
        public static Item CreateTestItem()
        {
            return new Item
            {
                dwGoodsID = 1001,
                szItemName = "Test Sword",
                szItemDesc = "A powerful testing sword",
                dwPrice = 5000,
                bNotBuyItem = 0
            };
        }

        public static Item CreateComplexTestItem()
        {
             return new Item
            {
                dwGoodsID = 9999,
                szItemName = "Legendary Item",
                szItemDesc = "Artifact of testing",
                dwPrice = 1000000,
                bNotBuyItem = 1,
                // Add more complex properties as needed matching WinForms tests
            };
        }
    }
}
