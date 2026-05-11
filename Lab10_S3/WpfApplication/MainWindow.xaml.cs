using System.Windows;

namespace WpfApplication {
        public partial class MainWindow : Window {
                public MainWindow(PiesViewModel vm) {
                        InitializeComponent();
                        this.DataContext = vm;
                }
        private async void Button_Funkcja1_Click(object sender, RoutedEventArgs e)
        {
            // Rzutujemy DataContext na Twój ViewModel, aby dobraæ siê do metod
            if (this.DataContext is PiesViewModel vm)
            {
                await vm.ObslugaFunkcja1();
            }
        }

        private async void Button_Funkcja2_Click(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is PiesViewModel vm)
            {
                await vm.ObslugaFunkcja2();
            }
        }
    }
}
