using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xceed.Wpf.Toolkit.PropertyGrid.Attributes;

namespace EarthRangerDatabase.Entities.ItemsSources
{
    class PriorityLevelsItemsSource : IItemsSource
    {
        public ItemCollection GetValues()
        {
            ItemCollection priorityLevels = new ItemCollection();
            priorityLevels.Add("Gray");
            priorityLevels.Add("Red");
            priorityLevels.Add("Amber");
            priorityLevels.Add("Green");
            return priorityLevels;
        }
    }
}
