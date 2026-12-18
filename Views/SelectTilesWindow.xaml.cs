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
    /// Interaction logic for SelectTilesWindow.xaml
    /// </summary>
    public partial class SelectTilesWindow : Window
    {
        private string _tileNameProvider;
        public SelectTilesWindow()
        {
            InitializeComponent();
            Loaded += SelectTilesWindow_Loaded;
        }

        private void SelectTilesWindow_Loaded(object sender, RoutedEventArgs e)
        {
            string tileName = ((MappingWindow)Owner).MapTileProvider;
            foreach (Control c in panelButtons.Children)
            {
                RadioButton rb = (RadioButton)c;
                if (rb.Content.ToString() == tileName)
                {
                    rb.IsChecked = true;
                    break;
                }
            }
        }

        private void OnButtonClick(object sender, RoutedEventArgs e)
        {
            switch (((Button)sender).Name)
            {
                case "buttonOk":
                    ((MappingWindow)Owner).SetTile(_tileNameProvider);
                    DialogResult = true;
                    break;
                case "buttonCancel":
                    DialogResult = false;
                    break;
            }
        }

        private void onRadioButtonCheck(object sender, RoutedEventArgs e)
        {
            RadioButton rb = (RadioButton)sender;
            _tileNameProvider = rb.Content.ToString();

        }
    }
}
