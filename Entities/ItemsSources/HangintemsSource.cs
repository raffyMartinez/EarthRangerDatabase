using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xceed.Wpf.Toolkit.PropertyGrid.Attributes;

namespace EarthRangerDatabase.Entities.ItemsSources
{
    class HangintemsSource:IItemsSource
    {
        public ItemCollection GetValues()
        {
            ItemCollection states = new ItemCollection();
            states.Add(0,"kalma 0 to 0.50 m waves");
            states.Add(1,"kaunting alon 0.5 to 1.25 m waves");
            states.Add(2,"katamtamang alon 1.25 to 2.5 m waves");
            states.Add(3,"malaking alon 2.5 to 4 m waves");
            states.Add(4,"sobrang malaking alon >4 m waves");
            return states;
        }
    }
}
