using System.Collections.Generic;
using System.Linq;
using Sorted.Core.Interfaces;

namespace Sorted.Application.Services
{
    public class DuplicateDetectionService
    {
        public IEnumerable<int> FindDuplicates(IEnumerable<IItem> items)
        {
            if (items == null)
                return Enumerable.Empty<int>();

            return items.GroupBy(x => x.dwGoodsID)
                        .Where(g => g.Count() > 1)
                        .Select(g => g.Key);
        }
    }
}
