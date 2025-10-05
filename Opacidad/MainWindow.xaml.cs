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

namespace Opacidad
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

        private void Imagen_MouseEvento(object sender, MouseEventArgs e)
        {
            if (sender is Image img)
            {
                if (e.RoutedEvent == MouseEnterEvent)
                {
                    img.Opacity = 1.0;   
                }
                else if (e.RoutedEvent == MouseLeaveEvent)
                {
                    img.Opacity = 0.5;   
                }
            }
        }
    }
}