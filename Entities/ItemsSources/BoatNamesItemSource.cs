using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xceed.Wpf.Toolkit.PropertyGrid.Attributes;
namespace EarthRangerDatabase.Entities.ItemsSources
{
    public class BoatNamesItemSource : IItemsSource
    {
        public ItemCollection GetValues()
        {
            ItemCollection boatNames = new ItemCollection();
            var boatsInOrg = Database.Globals.BoatsViewModel.BoatsCollection.Where(t => t.FisherOrg.FisherOrgID == Entities.ER_monitoring_event.CurrentOrgID);
            boatNames.Add(-999, "OTHER");
            foreach (var item in boatsInOrg)
            {
                boatNames.Add(item.BoatID, item.BoatName);
            }
            return boatNames;
        }
    }
}
