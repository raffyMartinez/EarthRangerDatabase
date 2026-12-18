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
using MapWinGIS;
using EarthRangerDatabase.Database;
using EarthRangerDatabase.Mapping;
namespace EarthRangerDatabase.Views
{
    /// <summary>
    /// Interaction logic for NamedExtentsWindow.xaml
    /// </summary>
    public partial class NamedExtentsWindow : Window
    {
        Mapping.NamedExtentsMapManager _nem;

        public NamedExtentsWindow()
        {
            InitializeComponent();

            Loaded += NamedExtentsWindow_Loaded;
            Closed += NamedExtentsWindow_Closed;
            Closing += NamedExtentsWindow_Closing;


        }



        public MapInterActionHandler MapInterActionHandler { get; private set; }




        private void NamedExtentsWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            this.SavePlacement();
        }

        private void NamedExtentsWindow_Closed(object sender, EventArgs e)
        {

            Owner.Focus();
        }
        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            this.ApplyPlacement();
        }
        private void NamedExtentsWindow_Loaded(object sender, RoutedEventArgs e)
        {

            foreach (var item in Database.Globals.NamedExtentViewModel.NamedExtentsCollection)
            {
                ListBoxItem li = new ListBoxItem();
                li.Content = item.ExtentName;
                li.Tag = item;
                listBoxExtents.Items.Add(li);
            }
            MapInterActionHandler = ((MappingWindow)Owner).MapInterActionHandler;


        }

        private void onButtonClick(object sender, RoutedEventArgs e)
        {
            switch (((Button)sender).Name)
            {
                case "buttonAdd":
                    //ProvideNameDialogWindow pndw = new ProvideNameDialogWindow();
                    //pndw.DialogTitle = "Provide name of new extent";
                    //if ((bool)pndw.ShowDialog() )
                    //{
                    //    if (!string.IsNullOrEmpty(pndw.NameProvided))
                    //    {

                    ((MappingWindow)Owner).MapControl.MapCursor = tkCursor.crsrCross;
                    ((MappingWindow)Owner).MapControl.CursorMode = tkCursorMode.cmSelection;

                    _nem = new NamedExtentsMapManager();
                    _nem.ExtentCreated += OnExtentCreated;
                    _nem.Owner = this;
                    //_nem.ExtentName = pndw.NameProvided;
                    _nem.MapInterActionHandler = MapInterActionHandler;
                    _nem.EditMode = Mapping.EditMode.AddNew;
                    //    }
                    //}

                    break;
                case "buttonShowSelected":
                    if (listBoxExtents.SelectedItems.Count == 1)
                    {
                        Entities.NamedExtent ex = (Entities.NamedExtent)((ListBoxItem)listBoxExtents.SelectedItem).Tag;
                        ((MappingWindow)Owner).NamedExtent = ex;
                    }
                    break;
            }
            Close();
        }

        private void OnExtentCreated(LayerEventArg e)
        {
            _nem.CleanUp();
            _nem = null;
        }

        private void onListBoxDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }
    }
}
