using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xceed.Wpf.Toolkit.PropertyGrid.Attributes;

namespace EarthRangerDatabase.Entities.ItemsSources
{
    class StateItemsSource:IItemsSource
    {
        public ItemCollection GetValues()
        {
            ItemCollection states = new ItemCollection();
            states.Add("active");
            states.Add("send to review");
            states.Add("resolved");
            return states;
        }
    }
}
