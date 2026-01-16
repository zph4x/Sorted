using System;

namespace Sorted.Application.Models
{
    public enum SearchType
    {
        ById = 0,
        ByName = 1,
        ByCharacter = 3,
        ByNeedBlessing = 4,
        CountItems = 5,
        PeriodItems = 6,
        NotShow = 7
    }

    public class SearchCriteria
    {
        public SearchType Type { get; set; }
        public string SearchTerm { get; set; }
        public int CharacterFilter { get; set; }
        public bool ExactMatch { get; set; }
    }
}
