using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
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
        private double velocity = 0;
        private double gravitacio = 0.6;
        private double lift = -9;
        private double oszlopSebesseg = 7;
        private int oszlopTavolsag = 100;
        private int oszlopIntervallum = 50;
        public MainWindow()
        {
            InitializeComponent();
            palyaklista.ItemsSource = palyak;
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(30);
            timer.Tick += Timer_Tick;

        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            velocity += gravitacio;

            double currentTop = Canvas.GetTop(Flappy);
            Canvas.SetTop(Flappy, currentTop + velocity);

            if (currentTop >= palya.ActualHeight - Flappy.ActualHeight)
            {
                Canvas.SetTop(Flappy, palya.ActualHeight - Flappy.ActualHeight);

                timer.Stop();
                Start.Visibility = Visibility.Visible;
                palyaklista.Visibility = Visibility.Visible;
                Title.Visibility = Visibility.Visible;

                palya.Visibility = Visibility.Visible;
                Flappy.Visibility = Visibility.Collapsed;
 

            }

            if (currentTop < 0)
            {
                Canvas.SetTop(Flappy, 0);
                velocity = 0;
            }

            OszlopokMozognak();
        }

 
        private void Mozog(object sender, KeyEventArgs e)
        {
            
            double ugras = 30;
            if (e.Key == Key.Space)
            {
                double mostPozicio = Canvas.GetTop(Flappy);
                double ujPozicio = mostPozicio - ugras;
                Canvas.SetTop(Flappy, ujPozicio);
                velocity = lift;
            }
        }

        private void Kivalasztott_palya(object sender, SelectionChangedEventArgs e)
        {
            if (palyaklista.SelectedItem != null)
            {
                KivalasztottPalya = palyaklista.SelectedItem.ToString();
            }
        }

        private void OszlopokMozognak()
        {
            for (int i = palya.Children.Count - 1; i >= 0; i--)
            {
                if (palya.Children[i] is Rectangle oszlopElem && oszlopElem != tavolsagOszlop) 
                {
                    double x = Canvas.GetLeft(oszlopElem);
                    Canvas.SetLeft(oszlopElem, x - oszlopSebesseg);

                    if (x < -100)
                    {
                        palya.Children.Remove(oszlopElem);
                    }
                }
            }

            oszlopTavolsag++;
            if (oszlopTavolsag >= oszlopIntervallum)
            {
                UjOszlopLetrehozasa();
                oszlopTavolsag = 0;
            }
        }


        private void UjOszlopLetrehozasa()
        {
            double resMeret = 100; 
            double teljesMagassag = palya.ActualHeight;
            double felsoMagassag = r.Next(50, (int)(teljesMagassag - resMeret - 100));

            Rectangle felsoOszlop = new Rectangle();
            felsoOszlop.Width = 40;
            felsoOszlop.Height = felsoMagassag;
            felsoOszlop.Fill = System.Windows.Media.Brushes.Green;
            Canvas.SetLeft(felsoOszlop, palya.ActualWidth);
            Canvas.SetTop(felsoOszlop, 0);
            palya.Children.Add(felsoOszlop);
            if(timer == null)
            {
            }

            Rectangle alsoOszlop = new Rectangle();
            alsoOszlop.Width = 40;
            alsoOszlop.Height = teljesMagassag - felsoMagassag - resMeret;
            alsoOszlop.Fill = System.Windows.Media.Brushes.Green;
            Canvas.SetLeft(alsoOszlop, palya.ActualWidth);
            Canvas.SetTop(alsoOszlop, felsoMagassag + resMeret);
            palya.Children.Add(alsoOszlop);
        }


        private void button() { 
        
                Start.Visibility = Visibility.Collapsed;
                palyaklista.Visibility = Visibility.Collapsed;
                Title.Visibility = Visibility.Collapsed;

                palya.Visibility = Visibility.Visible;
                Flappy.Visibility = Visibility.Visible;
        }
            private void Button_Click(object sender, RoutedEventArgs e)
            {
            button();
                Canvas.SetTop(Flappy, 150);
                Canvas.SetLeft(Flappy, 20);
                velocity = 0;
                timer.Start();
                this.Focus();
            }
    }
}
