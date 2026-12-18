using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Turtleneck_2.information
{
    /// <summary>
    /// information.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class information : Page
    {
        public information()
        {
            InitializeComponent();
        }

        private void justice_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Uri("/information/justice.xaml", UriKind.Relative));
        }

        private void cause_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Uri("/information/cause.xaml", UriKind.Relative));
        }

        private void symptom_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Uri("/information/symptom.xaml", UriKind.Relative));
        }
    }
}
