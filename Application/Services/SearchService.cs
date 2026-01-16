using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Sorted.Application.Interfaces;
using Sorted.Application.Models;
using Sorted.Core.Interfaces;
using Sorted.Core.Enums;

namespace Sorted.Application.Services
{
    public class SearchService : ISearchService
    {
        private Dictionary<int, IItem> _idIndex;

        public SearchService()
        {
            _idIndex = new Dictionary<int, IItem>();
        }

        public void IndexItems(IEnumerable<IItem> items)
        {
            if (items == null) return;
            // GroupBy to handle potential duplicates safely by taking the first one
            _idIndex = items.GroupBy(x => x.dwGoodsID).ToDictionary(g => g.Key, g => g.First());
        }

        public IItem GetItem(int id)
        {
            return _idIndex.ContainsKey(id) ? _idIndex[id] : null;
        }

        public IEnumerable<IItem> Search(IEnumerable<IItem> source, SearchCriteria criteria)
        {
            if (source == null) return Enumerable.Empty<IItem>();

            var query = source;

            // 1. Apply Character Filter if set (assuming 0 is 'All' or 'None', ignoring if 0 or -1 depending on usage)
            // If the UI passes a specific bitmask, we filter by it.
            // Typically 'All' might be -1 or a specific large mask. 
            // We assume strict bitmask matching: (Item.Mask & Filter) != 0 means 'compatible'.
            if (criteria.CharacterFilter > 0)
            {
                query = query.Where(x => (x.dwCharType & criteria.CharacterFilter) != 0);
            }

            // 2. Apply Type-specific logic
            switch (criteria.Type)
            {
                case SearchType.ById:
                    if (int.TryParse(criteria.SearchTerm, out int id))
                    {
                        query = query.Where(x => x.dwGoodsID == id);
                    }
                    else if (!string.IsNullOrEmpty(criteria.SearchTerm))
                    {
                        // Term provided but not an ID - return empty to be strict
                        return Enumerable.Empty<IItem>();
                    }
                    break;

                case SearchType.ByName:
                    if (!string.IsNullOrEmpty(criteria.SearchTerm))
                    {
                        query = query.Where(x => x.szItemName != null && 
                                                 x.szItemName.IndexOf(criteria.SearchTerm, StringComparison.OrdinalIgnoreCase) >= 0);
                    }
                    break;

                case SearchType.ByCharacter:
                    // Usually redundant if filter is already applied, but implies Name search context if term exists
                    if (!string.IsNullOrEmpty(criteria.SearchTerm))
                    {
                        query = query.Where(x => x.szItemName != null && 
                                                 x.szItemName.IndexOf(criteria.SearchTerm, StringComparison.OrdinalIgnoreCase) >= 0);
                    }
                    break;

                case SearchType.ByNeedBlessing:
                    // Items that require blessing
                    query = query.Where(x => x.iNeedBlessing > 0);
                    break;

                case SearchType.CountItems:
                    query = query.Where(x => x.eItemType == GCITEM_TYPE.GCIT_COUNT);
                    break;

                case SearchType.PeriodItems:
                    query = query.Where(x => x.eItemType == GCITEM_TYPE.GCIT_PERIOD);
                    break;

                case SearchType.NotShow:
                    // Items hidden from shop
                    query = query.Where(x => x.bNotBuyItem == 1);
                    break;
            }

            return query;
        }

        public Task<IEnumerable<IItem>> SearchAsync(IEnumerable<IItem> source, SearchCriteria criteria)
        {
            return SearchAsync(source, criteria, null, System.Threading.CancellationToken.None);
        }

        public Task<IEnumerable<IItem>> SearchAsync(IEnumerable<IItem> source, SearchCriteria criteria, IProgress<int> progress, System.Threading.CancellationToken ct)
        {
            return Task.Run(() => 
            {
                if (source == null) return Enumerable.Empty<IItem>();

                var results = new List<IItem>();
                int total = source.Count();
                int current = 0;

                // Pre-calculate mask if needed
                int charMask = criteria.CharacterFilter > 0 ? criteria.CharacterFilter : 0;
                bool checkChar = charMask > 0;

                foreach (var item in source)
                {
                    // Cancellation check
                    if (current % 1000 == 0) 
                    {
                        ct.ThrowIfCancellationRequested();
                        progress?.Report((int)((float)current / total * 100));
                    }
                    current++;

                    // 1. Character Filter
                    if (checkChar && (item.dwCharType & charMask) == 0)
                    {
                        continue;
                    }

                    // 2. Type-specific logic
                    bool match = false;
                    switch (criteria.Type)
                    {
                        case SearchType.ById:
                            if (int.TryParse(criteria.SearchTerm, out int id))
                            {
                                if (item.dwGoodsID == id) match = true;
                            }
                            break;

                        case SearchType.ByName:
                        case SearchType.ByCharacter: // Treated same as ByName if term exists
                            if (!string.IsNullOrEmpty(criteria.SearchTerm))
                            {
                                if (item.szItemName != null && item.szItemName.IndexOf(criteria.SearchTerm, StringComparison.OrdinalIgnoreCase) >= 0)
                                {
                                    match = true;
                                }
                            }
                            else
                            {
                                // If ByName/ByChar and no term, return all (if char filter passed)
                                match = true;
                            }
                            break;

                        case SearchType.ByNeedBlessing:
                            if (item.iNeedBlessing > 0) match = true;
                            break;

                        case SearchType.CountItems:
                            if (item.eItemType == GCITEM_TYPE.GCIT_COUNT) match = true;
                            break;

                        case SearchType.PeriodItems:
                            if (item.eItemType == GCITEM_TYPE.GCIT_PERIOD) match = true;
                            break;

                        case SearchType.NotShow:
                            if (item.bNotBuyItem == 1) match = true;
                            break;
                            
                        default:
                            match = true;
                            break;
                    }

                    if (match)
                    {
                        results.Add(item);
                    }
                }

                progress?.Report(100);
                return (IEnumerable<IItem>)results;
            }, ct);
        }
    }
}
