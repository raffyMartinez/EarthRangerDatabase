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
    /// Interaction logic for ProvideNameDialogWindow.xaml
    /// </summary>
    public partial class ProvideNameDialogWindow : Window
    {
        public ProvideNameDialogWindow()
        {
            InitializeComponent();
            Loaded += ProvideNameDialogWindow_Loaded;
        }

        private void ProvideNameDialogWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Title = DialogTitle;
            txtBoxName.Focus();
        }

        public string DialogTitle { get; set; }
        public string NameProvided { get; private set; }
        private void OnButtonClick(object sender, RoutedEventArgs e)
        {
            switch(((Button)sender).Name)
            {
                case "buttonOK":
                    NameProvided = txtBoxName.Text;
                    DialogResult = true;
                    break;
                case "buttonCancel":
                    DialogResult = false;
                    break;
            }
        }
    }
}
