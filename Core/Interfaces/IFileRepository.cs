using System.Collections.Generic;
using Sorted.Core.Interfaces;

namespace Sorted.Core.Interfaces
{
    public interface IFileRepository
    {
        IEnumerable<IItem> LoadItems(string filePath);
        void SaveItems(string filePath, IEnumerable<IItem> items);
    }
}
