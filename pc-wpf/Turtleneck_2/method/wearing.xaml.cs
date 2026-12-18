using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Turtleneck_2.method
{
    /// <summary>
    /// wearing.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class wearing : Page
    {
        public wearing()
        {
            InitializeComponent();
            
        }

        private void neck7_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Uri("/method/neck7.xaml", UriKind.Relative));
        }
    }
}
