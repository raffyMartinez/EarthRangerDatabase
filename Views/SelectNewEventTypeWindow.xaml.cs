using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace EarthRangerDatabase.Views
{
    /// <summary>
    /// Interaction logic for SelectNewEventTypeWindow.xaml
    /// </summary>
    public partial class SelectNewEventTypeWindow : Window
    {
        private string _eventTypeSelected;
        public SelectNewEventTypeWindow()
        {
            InitializeComponent();
        }

        private void onRadioButtonChecked(object sender, RoutedEventArgs e)
        {
            _eventTypeSelected = ((RadioButton)sender).Tag.ToString();
         }
        public string NewEventType
        {
            get;
            private set;
        }
        private void OnButtonClick(object sender, RoutedEventArgs e)
        {
            switch(((Button)sender).Name)
            {
                case "buttonOk":
                    if (string.IsNullOrEmpty(_eventTypeSelected))
                    {
                        MessageBox.Show(
                            "Select an event type",
                            Database.Globals.MessageBoxCaption,
                            MessageBoxButton.OK,
                            MessageBoxImage.Information
                            );
                    }
                    else
                    {
                        NewEventType = _eventTypeSelected;
                        DialogResult = true;
                    }
                    break;
                case "buttonCancel":
                    
                    DialogResult = false;
                    
                    break;
            }
        }
    }
}
