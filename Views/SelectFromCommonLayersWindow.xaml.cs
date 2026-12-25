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
    /// Interaction logic for SelectFromCommonLayersWindow.xaml
    /// </summary>
    public partial class SelectFromCommonLayersWindow : Window
    {
        public SelectFromCommonLayersWindow()
        {
            InitializeComponent();
            Loaded += SelectFromCommonLayersWindow_Loaded;
        }

        private void SelectFromCommonLayersWindow_Loaded(object sender, RoutedEventArgs e)
        {

            foreach (var item in tabcontrolChecks.Items)
            {
                TabItem tab = item as TabItem;
                if (tab != null)
                {
                    StackPanel panel = tab.Content as StackPanel;
                    if (panel != null)
                    {
                        foreach (UIElement child in panel.Children)
                        {
                            CheckBox chk = child as CheckBox;
                            var ml = ((MappingWindow)Owner).MapLayersHandler.get_MapLayerByKey(chk.Tag.ToString());
                            if (ml != null)
                            {
                                chk.IsChecked = true;
                                chk.IsEnabled = false;
                            }
                        }
                    }
                }
            }
            //if (control is CheckBox)
            //{
            //    CheckBox chk = (CheckBox)control;
            //    var ml = ((MappingWindow)Owner).MapLayersHandler.get_MapLayerByKey(chk.Tag.ToString());

            //    if (ml != null)
            //    {
            //        chk.IsChecked = true;
            //        chk.IsEnabled = false;
            //    }
            //}


        }

        private void OnButtonClick(object sender, RoutedEventArgs e)
        {
            switch (((Button)sender).Name)
            {
                case "buttonOk":
                    int n = 0;
                    foreach (var item in tabcontrolChecks.Items)
                    {
                        TabItem tab = item as TabItem;
                        if (tab != null)
                        {
                            StackPanel panel = tab.Content as StackPanel;
                            if (panel != null)
                            {
                                foreach (UIElement child in panel.Children)
                                {
                                    CheckBox chk = child as CheckBox;
                                    if (chk != null && chk.IsChecked == true && chk.IsEnabled)
                                    {
                                        ((MappingWindow)Owner).AddCommonlyUsedLayer(chk.Tag.ToString());
                                        n++;
                                    }
                                }
                            }
                        }

                    }
                    if (n > 0)
                    {
                        Close();
                    }
                    break;
                case "buttonOk1":
                    n = 0;
                    foreach (var control in panelLayers.Children)
                    {
                        if (control is CheckBox)
                        {
                            CheckBox chk = (CheckBox)control;
                            if ((bool)(chk.IsChecked) && chk.IsEnabled)
                            {
                                ((MappingWindow)Owner).AddCommonlyUsedLayer(chk.Tag.ToString());
                                n++;
                            }

                        }
                    }
                    if (n > 0)
                    {
                        Close();
                    }
                    break;
                case "buttonCancel":
                    Close();
                    break;
            }
        }
    }
}
