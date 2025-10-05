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

namespace TamañoTexto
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

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && txtEjemplo != null)
            {
                switch (rb.Tag.ToString())
                {
                    case "Pequeño":
                        txtEjemplo.FontSize = 20;
                        break;
                    case "Mediano":
                        txtEjemplo.FontSize = 36;
                        break;
                    case "Grande":
                        txtEjemplo.FontSize = 50;
                        break;
                }
            }
        }
    }
}