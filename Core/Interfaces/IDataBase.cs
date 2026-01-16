using System;
using Sorted.Core.Interfaces;

namespace Sorted.Core.Interfaces
{
    public interface IDataBase
    {
        void LoadSettings();
        bool Connect();
        void SaveItem(IItem item);
        bool CheckExists(IItem item);
        void UpdatePriceAndVisibility(IItem item);
        void UpdateItemCashPrice(IItem item);
        void UpdateVisibility(IItem item);
    }
}
