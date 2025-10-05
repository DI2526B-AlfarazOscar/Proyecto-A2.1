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

namespace CuadrosTexto
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool ayudaNombreVisible = false;
        private bool ayudaApellidoVisible = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void txtNombre_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F1)
            {
                ayudaNombreVisible = !ayudaNombreVisible;
                lblAyudaNombre.Text = ayudaNombreVisible ? "Ingrese su nombre" : "";
            }
        }

        private void txtApellido_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F1)
            {
                ayudaApellidoVisible = !ayudaApellidoVisible;
                lblAyudaApellido.Text = ayudaApellidoVisible ? "Ingrese su apellido" : "";
            }
        }

        private void txtEdad_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F2)
            {
                lblErrorEdad.Text = ""; 
                if (!int.TryParse(txtEdad.Text, out int edad))
                {
                    lblErrorEdad.Text = "Debe ser un número entero";
                }
            }
        }
    }
}