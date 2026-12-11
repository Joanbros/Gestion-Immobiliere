using System.Windows.Controls;
using Gestion_Immobilière.View.SubViews.AffichageBien;

namespace Gestion_Immobilière.View.Forms
{
    /// <summary>
    /// Permet de choisir le type de bien puis d'afficher son formulaire.
    /// </summary>
    public partial class GererBienForm : Page
    {
        public GererBienForm()
        {
            InitializeComponent();

            frmBien.Navigate(new GererBoxView());
        }

        private void CboTypesBien_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cboTypesBien.SelectedIndex == 0 && frmBien != null)
            {
                frmBien.Navigate(new GererBoxView());
            }
            else if (cboTypesBien.SelectedIndex == 1 && frmBien != null)
            {
                frmBien.Navigate(new GererAppartementView());
            }
            else if (cboTypesBien.SelectedIndex == 2 && frmBien != null)
            {
                frmBien.Navigate(new GererMaisonView());
            }
        }
    }
}
