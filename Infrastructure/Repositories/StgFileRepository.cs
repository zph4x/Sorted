using System;
using System.Collections.Generic;
using System.IO;
using Sorted.Core.Interfaces;
using Sorted.Core.Entities;
using Sorted.Infrastructure.IO;

namespace Sorted.Infrastructure.Repositories
{
    public class StgFileRepository : IFileRepository
    {
        public IEnumerable<IItem> LoadItems(string filePath)
        {
            if (string.IsNullOrEmpty(filePath)) 
                throw new ArgumentNullException(nameof(filePath));

            if (!File.Exists(filePath))
                throw new FileNotFoundException("STG file not found", filePath);

            using (var reader = new ItemReader(filePath))
            {
               foreach(var item in reader.ReadAllItems())
               {
                   yield return item;
               }
            }
        }

        public void SaveItems(string filePath, IEnumerable<IItem> items)
        {
             if (string.IsNullOrEmpty(filePath)) 
                throw new ArgumentNullException(nameof(filePath));

             var itemList = new List<Item>();
             foreach(var i in items)
             {
                 if (i is Item concreteItem)
                 {
                     itemList.Add(concreteItem);
                 }
                 else
                 {
                     throw new InvalidOperationException("Repository only supports concrete Item entities.");
                 }
             }

             using (var writer = new ItemWriter(filePath))
             {
                 writer.Save(itemList);
             }
        }
    }
}
