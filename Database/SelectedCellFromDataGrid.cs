using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
namespace EarthRangerDatabase.Database
{
    public class SelectedCellFromDataGrid
    {
        public DataGrid DataGrid { get; set; }
        public string ColumnHeader { get; set; }
        public DateTime? SelectedMonth { get; set; }
        public string RowHeader { get; set; }
        public string CellContent { get; set; }
        public string Context { get; set; }
        public DateTime? SelectedDate { get; set; }
        public Entities.ER_monitoring_event MonitoringEvent { get; set; }

        
    }
}
