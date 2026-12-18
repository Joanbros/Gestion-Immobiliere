using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Gestion_Immobilière.Controller;
using Gestion_Immobilière.View.Forms;

namespace Gestion_Immobilière.View.SubViews
{
    /// <summary>
    /// Logique d'interaction pour BienView.xaml
    /// </summary>
    public partial class BienView : Page
    {
        public BienView()
        {
            InitializeComponent();
            ListBienView listBienView = new ListBienView();
            this.LeftFrame.Navigate(listBienView);

            GererBienForm gererBienForm = new GererBienForm(listBienView);
            this.RightFrame.Navigate(gererBienForm);
        }

        private void Frame_Navigated(object sender, NavigationEventArgs e)
        {

        }

        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.RightFrame.Navigate(new ListBienView());
        }
    }
}
