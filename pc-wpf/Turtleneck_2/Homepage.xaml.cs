using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Turtleneck_2
{
    /// <summary>
    /// Homepage.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class Homepage : Page
    {
        public Homepage()
        {
            InitializeComponent();
        }

        private void Start_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Uri("/information/information.xaml", UriKind.Relative));
        }

        private void method_Click(object sender, RoutedEventArgs e)
        {
             NavigationService.Navigate(new Uri("/method/method.xaml", UriKind.Relative));
        }
        private void data_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Uri("/data/monthly.xaml", UriKind.Relative));
        }
    }
}
