using System.Collections.Generic;
using Sorted.Core.Interfaces;

namespace Sorted.Application.Interfaces
{
    public interface ISqlGenerator
    {
        string GenerateGoodsInfoListInsert(IEnumerable<IItem> items);
        // Add other generation methods as needed
    }
}
