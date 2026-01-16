using NUnit.Framework;
using Sorted.UI.Views;
using Sorted.Core.Entities;
using System.Reflection;
using System.Windows.Forms;
using System;
using System.Threading;

namespace Sorted.Tests
{
    [TestFixture]
    public class ItemEditorTests
    {
        [Test]
        public void VerifyItemEditorFieldsAndMethods()
        {
            // Arrange
            var item = new Item();
            item.szItemName = "TestItem";
            
            // Act
            // We need to run this on an STA thread because it involves UI components
            ItemEditor editor = null;
            System.Threading.Thread thread = new System.Threading.Thread(() =>
            {
                editor = new ItemEditor(item);
                
                // Force handle creation to trigger Load/Initialize if needed, 
                // though InitializeComponent is called in constructor.
                var handle = editor.Handle; 
            });
            thread.SetApartmentState(System.Threading.ApartmentState.STA);
            thread.Start();
            thread.Join();

            // Assert
            Assert.IsNotNull(editor, "Could not instantiate ItemEditor");

            // Check for fields reported as "undeclared or never assigned"
            string[] requiredFields = new string[] 
            {
                "txtLevel", "txtRecom", "txtPrice", "txtAttack", "txtDefense", "txtHp", "txtSetNum", "txtPeriod"
            };

            foreach (var fieldName in requiredFields)
            {
                FieldInfo field = typeof(ItemEditor).GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
                Assert.IsNotNull(field, $"Field '{fieldName}' should exist.");
                
                object value = field.GetValue(editor);
                Assert.IsNotNull(value, $"Field '{fieldName}' should be initialized (not null).");
                Assert.IsInstanceOf<TextBox>(value, $"Field '{fieldName}' should be a TextBox.");
            }

            // Check for CreateEnums / InitializeEnums issue
            // User reported: Method 'System.Windows.Forms.Form.CreateEnums' not found.
            // We verify that we are NOT calling CreateEnums on Form, but using InitializeEnums defined in ItemEditor.
            
            MethodInfo initEnums = typeof(ItemEditor).GetMethod("InitializeEnums", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(initEnums, "Method 'InitializeEnums' should exist.");

            // Verify CreateEnums does NOT exist (to confirm we aren't confusing names)
            MethodInfo createEnums = typeof(ItemEditor).GetMethod("CreateEnums", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNull(createEnums, "Method 'CreateEnums' should NOT exist (it was likely renamed to InitializeEnums or never existed).");

            Console.WriteLine("ItemEditor verification passed: All fields exist and are initialized.");
        }


        [STAThread]
        public static void Main(string[] args)
        {
            try
            {
                new ItemEditorTests().VerifyItemEditorFieldsAndMethods();
                Console.WriteLine("VERIFICATION SUCCESS");
                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"VERIFICATION FAILED: {ex}");
                Environment.Exit(1);
            }
        }
    }
}
