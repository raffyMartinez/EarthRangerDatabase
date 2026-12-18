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
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            Loaded += LoginWindow_Loaded;
        }

        private async void LoginWindow_Loaded(object sender, RoutedEventArgs e)
        {
            //if (Database.Globals.HasInternetConnection())
            if(await Database.Globals.IsConnectedToInternetAsync())
            {
                txtUserName.Focus();
            }
            else
            {
                DialogResult = false;
            }
        }

        public string UserName { get; private set; }
        public string PassWord { get; private set; }
        private void OnButtonClick(object sender, RoutedEventArgs e)
        {
            switch (((Button)sender).Name)
            {
                case "buttonOk":
                    UserName = txtUserName.Text;
                    PassWord = txtPassword.Password;
                    DialogResult = true;
                    break;
                case "buttonCancel":
                    DialogResult = false;
                    break;
            }
        }
    }
}
