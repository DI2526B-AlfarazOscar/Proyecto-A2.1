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

namespace CaracteresLimitados
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const int LIMITE = 140;

        public MainWindow()
        {
            InitializeComponent();
            ActualizarContador();
        }

        private void txtMensaje_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtMensaje.Text.Length > LIMITE)
            {
                txtMensaje.Text = txtMensaje.Text.Substring(0, LIMITE);
                txtMensaje.CaretIndex = txtMensaje.Text.Length;
            }

            ActualizarContador();
        }

        private void ActualizarContador()
        {
            int usados = txtMensaje.Text.Length;
            lblContador.Text = $"{usados} / {LIMITE} caracteres";

            if (usados >= LIMITE)
                lblContador.Foreground = Brushes.Red;
            else if (usados >= LIMITE - 20)
                lblContador.Foreground = Brushes.Orange;
            else
                lblContador.Foreground = Brushes.Black;
        }
    }
}