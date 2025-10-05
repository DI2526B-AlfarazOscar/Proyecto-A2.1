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

namespace Imagen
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

        private void Opacidad_Checked(object sender, RoutedEventArgs e)
        {
            if (rbAlta.IsChecked == true)
                imgFoto.Opacity = 1.0;    
            else if (rbMedia.IsChecked == true)
                imgFoto.Opacity = 0.6;    
            else if (rbBaja.IsChecked == true)
                imgFoto.Opacity = 0.3;    
        }

        private void Ajuste_Checked(object sender, RoutedEventArgs e)
        {
            if (rbFill.IsChecked == true)
                imgFoto.Stretch = Stretch.Fill;
            else if (rbUniform.IsChecked == true)
                imgFoto.Stretch = Stretch.Uniform;
            else if (rbUniformToFill.IsChecked == true)
                imgFoto.Stretch = Stretch.UniformToFill;
            else if (rbNone.IsChecked == true)
                imgFoto.Stretch = Stretch.None;
        }
    }
}