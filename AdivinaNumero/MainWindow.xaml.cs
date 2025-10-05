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

namespace AdivinaNumero
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int numeroSecreto;
        private Random random;

        public MainWindow()
        {
            InitializeComponent();
            random = new Random();
            ReiniciarJuego();
        }

        private void ReiniciarJuego()
        {
            numeroSecreto = random.Next(0, 101);
            lblResultado.Text = "Introduce un número y pulsa Comprobar.";
            txtNumero.Text = "";
        }

        private void btnComprobar(object sender, RoutedEventArgs e)
        {
            int numeroUsuario;

            if (int.TryParse(txtNumero.Text, out numeroUsuario))
            {
                if (numeroUsuario < 0 || numeroUsuario > 100)
                {
                    lblResultado.Text = "El número debe estar entre 0 y 100.";
                }
                else if (numeroUsuario == numeroSecreto)
                {
                    lblResultado.Text = "¡Correcto! Has adivinado el número 🎉";
                }
                else if (numeroUsuario < numeroSecreto)
                {
                    lblResultado.Text = "Te has quedado corto, prueba con un número mayor.";
                }
                else
                {
                    lblResultado.Text = "Te has pasado, prueba con un número menor.";
                }
            }
            else
            {
                lblResultado.Text = "Por favor introduce un número válido.";
            }
        }

        private void btnReiniciar(object sender, RoutedEventArgs e)
        {
            ReiniciarJuego();
        }
    }
}

