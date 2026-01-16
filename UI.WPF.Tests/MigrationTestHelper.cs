using NUnit.Framework;
using System.Collections;
using System.Reflection;

namespace Sorted.UI.WPF.Tests
{
    public static class MigrationTestHelper
    {
        public static void AssertPropertiesEqual<T>(T expected, T actual, params string[] ignoreProperties)
        {
            if (expected == null && actual == null) return;
            if (expected == null || actual == null) Assert.Fail($"Null mismatch. Expected: {expected?.ToString() ?? "null"}, Actual: {actual?.ToString() ?? "null"}");

            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (var prop in properties)
            {
                if (ignoreProperties.Contains(prop.Name)) continue;

                var expectedValue = prop.GetValue(expected);
                var actualValue = prop.GetValue(actual);

                if (expectedValue is IEnumerable expectedList && actualValue is IEnumerable actualList && !(expectedValue is string))
                {
                    CollectionAssert.AreEqual(expectedList, actualList, $"Property '{prop.Name}' collection mismatch.");
                }
                else
                {
                    Assert.AreEqual(expectedValue, actualValue, $"Property '{prop.Name}' mismatch.");
                }
            }
        }

        public static void AssertViewModelMatchesEntity<TViewModel, TEntity>(TViewModel viewModel, TEntity entity)
        {
            // This method uses reflection to match ViewModel properties to Entity properties
            // adhering to the convention that ViewModel property names match Entity property names 
            // (or specific known mappings).
            
            var vmProps = typeof(TViewModel).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var entityProps = typeof(TEntity).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var vmProp in vmProps)
            {
                var entityProp = entityProps.FirstOrDefault(p => p.Name == vmProp.Name);
                if (entityProp != null)
                {
                    var vmValue = vmProp.GetValue(viewModel);
                    var entityValue = entityProp.GetValue(entity);
                    
                    // Handle type conversions if necessary (e.g. primitives)
                    Assert.AreEqual(entityValue, vmValue, $"Mapping mismatch for property '{vmProp.Name}'");
                }
            }
        }
    }
}
