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

namespace FormatoTexto
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
     public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            cmbColor.SelectedIndex = 0; 
            ActualizarVistaPrevia();
            txtEntrada.TextChanged += TxtEntrada_TextChanged;
        }

        private void TxtEntrada_TextChanged(object sender, TextChangedEventArgs e)
        {
            ActualizarVistaPrevia();
        }

        private void Formato_Checked(object sender, RoutedEventArgs e)
        {
            ActualizarVistaPrevia();
        }

        private void cmbColor_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ActualizarVistaPrevia();
        }

        private void ActualizarVistaPrevia()
        {
            if (lblVistaPrevia == null) return;

            lblVistaPrevia.Text = txtEntrada.Text;

            lblVistaPrevia.FontWeight = chkNegrita.IsChecked == true ? FontWeights.Bold : FontWeights.Normal;
            lblVistaPrevia.FontStyle = chkCursiva.IsChecked == true ? FontStyles.Italic : FontStyles.Normal;

            if (cmbColor.SelectedItem is ComboBoxItem item)
            {
                switch (item.Content.ToString())
                {
                    case "Azul":
                        lblVistaPrevia.Foreground = Brushes.Blue;
                        break;
                    case "Rojo":
                        lblVistaPrevia.Foreground = Brushes.Red;
                        break;
                    case "Verde":
                        lblVistaPrevia.Foreground = Brushes.Green;
                        break;
                }
            }
        }
    }
}