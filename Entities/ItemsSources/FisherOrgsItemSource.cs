using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xceed.Wpf.Toolkit.PropertyGrid.Attributes;

namespace EarthRangerDatabase.Entities.ItemsSources
{
    class FisherOrgsItemSource:IItemsSource
    {
        public ItemCollection GetValues()
        {
            ItemCollection orgNames = new ItemCollection();
            foreach (var item in Database.Globals.FisherOrgViewModel.FisherOrgCollection)
            {
                orgNames.Add(item.FisherOrgID, item.FisherOrgName);
            }

            return orgNames;
        }
    }
}
