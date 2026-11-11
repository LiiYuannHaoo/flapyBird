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
using System.Windows.Threading;

namespace flapyBird
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<string> palyak = new List<string>() { "Sima", "Esős", "Ködös", "Esős és Ködös" };
        string KivalasztottPalya;
        private DispatcherTimer timer;
        private Random r = new Random();

        public MainWindow()
        {
            InitializeComponent();
            palyaklista.ItemsSource = palyak;
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(20);
            timer.Tick += Timer_Tick;
        }
        private void Timer_Tick(object? sender, EventArgs e)
        {
        }



        private void Kivalasztott_palya(object sender, SelectionChangedEventArgs e)
        {
            string[] kivalasztott = palyaklista.SelectedItems.ToString().Split(",");
            KivalasztottPalya = kivalasztott[0];
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (sender != null)
            {
                Start.Visibility = Visibility.Collapsed;
                palyaklista.Visibility = Visibility.Collapsed;
                Title.Visibility = Visibility.Collapsed;

                palya.Visibility = Visibility.Visible;
                Flappy.Visibility = Visibility.Visible;

            }
        }
    }
}