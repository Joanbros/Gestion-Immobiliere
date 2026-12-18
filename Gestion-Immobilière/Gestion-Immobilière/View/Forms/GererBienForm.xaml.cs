using System.Windows.Controls;
using Gestion_Immobilière.View.SubViews.AffichageBien;
using Gestion_Immobilière.View.Utils;

namespace Gestion_Immobilière.View.Forms
{
    /// <summary>
    /// Permet de choisir le type de bien puis d'afficher son formulaire.
    /// </summary>
    public partial class GererBienForm : Page
    {
        private IObserver? obs;
        public GererBienForm(IObserver obs)
        {
            InitializeComponent();

            frmBien.Navigate(new GererBoxView());

            this.obs = obs;
        }

        private void CboTypesBien_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.obs == null)
                return;

            IObservable gererForm;
            gererForm = new GererBoxForm();

            if (cboTypesBien.SelectedIndex == 0 && frmBien != null)
            {
               gererForm = new GererBoxForm();
            }
            else if (cboTypesBien.SelectedIndex == 1 && frmBien != null)
            {
                frmBien.Navigate(new GererAppartementForm());
            }
            else if (cboTypesBien.SelectedIndex == 2 && frmBien != null)
            {
                frmBien.Navigate(new GererMaisonForm());
            }
        }
    }
}
