using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xceed.Wpf.Toolkit.PropertyGrid.Attributes;

namespace EarthRangerDatabase.Entities.ItemsSources
{
    class FishingGroundItemsSource:IItemsSource
    {
        public ItemCollection GetValues()
        {
            ItemCollection fgs = new ItemCollection();
            foreach (var item in Database.Globals.FishingGroundViewModel.FishingGroundCollection)
            {
                fgs.Add(item.FishingGroundID, item.FishingGroundName);
            }

            return fgs;
        }
    }
}
