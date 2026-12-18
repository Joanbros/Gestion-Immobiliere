using Gestion_Immobilière.Data.DAL;
using Gestion_Immobilière.Data.Models;
using Gestion_Immobilière.Migrations;
using Gestion_Immobilière.View.Utils;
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

namespace Gestion_Immobilière.View.SubViews
{
    /// <summary>
    /// Logique d'interaction pour ListBienView.xaml
    /// </summary>
    public partial class ListBienView : Page, IObserver
    {
        public ListBienView()
        {
            InitializeComponent();
            AddBiens();
        }

        private void lstBiens_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        public void AddBiens()
        {
            Context ctx = Context.getInstance();

            foreach (Bien b in ctx.Biens)
            {
                this.lstBiens.Items.Add(b);
            }
        }

        private void refreshList()
        {
            Context ctx = Context.getInstance();

            this.lstBiens.Items.Clear();

            foreach (Bien b in ctx.Biens)
            {
                this.lstBiens.Items.Add(b.Nom);
            }
        }

        public void update()
        {
            this.refreshList();
        }
    }
}
