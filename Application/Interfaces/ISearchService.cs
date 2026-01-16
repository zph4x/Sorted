using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Sorted.Application.Models;
using Sorted.Core.Interfaces;

namespace Sorted.Application.Interfaces
{
    public interface ISearchService
    {
        /// <summary>
        /// Indexes the items for O(1) retrieval by ID.
        /// </summary>
        /// <param name="items">The items to index.</param>
        void IndexItems(IEnumerable<IItem> items);

        /// <summary>
        /// Retrieves an item by its ID using the built index.
        /// </summary>
        /// <param name="id">The GoodsID.</param>
        /// <returns>The item if found, null otherwise.</returns>
        IItem GetItem(int id);

        /// <summary>
        /// Searches the provided source items based on the criteria.
        /// </summary>
        /// <param name="source">The source collection.</param>
        /// <param name="criteria">The search criteria.</param>
        /// <returns>Filtered collection of items.</returns>
        IEnumerable<IItem> Search(IEnumerable<IItem> source, SearchCriteria criteria);

        /// <summary>
        /// Asynchronously searches the provided source items.
        /// </summary>
        /// <param name="source">The source collection.</param>
        /// <param name="criteria">The search criteria.</param>
        /// <returns>Task containing filtered collection of items.</returns>
        Task<IEnumerable<IItem>> SearchAsync(IEnumerable<IItem> source, SearchCriteria criteria);
        Task<IEnumerable<IItem>> SearchAsync(IEnumerable<IItem> source, SearchCriteria criteria, IProgress<int> progress, System.Threading.CancellationToken ct);
    }
}
