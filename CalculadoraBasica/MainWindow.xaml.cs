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

namespace CalculadoraBasica
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void txtOperador_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            string op = txtOperador.Text.Trim();
            btnCalcular.IsEnabled = (op == "+" || op == "-" || op == "*" || op == "/");
        }

        private void btnCalcular_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double num1 = double.Parse(txtNumero1.Text);
                double num2 = double.Parse(txtNumero2.Text);
                string op = txtOperador.Text.Trim();
                double resultado = 0;

                switch (op)
                {
                    case "+": resultado = num1 + num2; break;
                    case "-": resultado = num1 - num2; break;
                    case "*": resultado = num1 * num2; break;
                    case "/":
                        if (num2 == 0)
                            throw new DivideByZeroException();
                        resultado = num1 / num2;
                        break;
                    default:
                        throw new InvalidOperationException("Operador no válido.");
                }

                txtResultado.Text = resultado.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Introduce números válidos.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("No se puede dividir entre cero.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Se ha producido un error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            txtNumero1.Text = "";
            txtNumero2.Text = "";
            txtOperador.Text = "";
            txtResultado.Text = "";
            btnCalcular.IsEnabled = false;
            txtNumero1.Focus();
        }
    }
}