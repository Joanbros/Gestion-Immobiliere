using System;
using System.Windows;
using System.Windows.Controls;
using Gestion_Immobilière.Data.DAL;
using Gestion_Immobilière.Data.Models;
using Gestion_Immobilière.View.Utils;
using Gestion_Immobilière.View.SubViews;

namespace Gestion_Immobilière.View.Forms
{
    public partial class GererBoxForm : Page, IObservable
    {
        public List<IObserver> Observers { get; set; }
        public GererBoxForm()
        {
            InitializeComponent();
            this.Observers = new List<IObserver>();
        }

        private void BtnAjouter_Click(object sender, RoutedEventArgs e)
        {
            string nom = this.txtNom.Text;
            int valeur = int.Parse(this.txtValeur.Text);
            string adresse = this.txtAdresse.Text;
            int surface = int.Parse(this.txtSurface.Text);

            Context context = Context.getInstance();
            Box nouvelleBox = new Box(nom, valeur, adresse, surface);

            context.Biens.Add(nouvelleBox);
            context.SaveChanges();

            System.Windows.MessageBox.Show("La Box a ete ajoutee avec succes.", "Confirmation", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            txtNom.Clear();
            txtValeur.Clear();
            txtAdresse.Clear();
            txtSurface.Clear();

            this.notifyObservers();
        }

        void notifyObservers()
        {
            foreach (IObserver obs in Observers)
            {
                obs.update();
            }
        }
    }
}
