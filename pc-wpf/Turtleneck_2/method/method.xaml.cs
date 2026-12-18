using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Turtleneck_2.method
{
    /// <summary>
    /// method.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class method : Page
    {
        public method()
        {
            InitializeComponent();
        }

        private void wearing_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Uri("/method/wearing.xaml", UriKind.Relative));
        }

        private void measurement_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Uri("/method/measurement.xaml", UriKind.Relative));
        }
    }
}
