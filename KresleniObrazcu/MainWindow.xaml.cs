using KresleniObrazcu.Tridy;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace KresleniObrazcu
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Obrazec> obrazce = new List<Obrazec>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Platno_MouseLeftButtonDown(
            object sender, MouseButtonEventArgs e)
        {
            // 1. Souřadnice kliknutí
            Point pozice = e.GetPosition(platno);
            double x = pozice.X;
            double y = pozice.Y;

            // 2. Tloušťka čáry
            ComboBoxItem polozkaTloustka =
                (ComboBoxItem)cmbTloustka.SelectedItem;

            double tloustka =
                double.Parse(polozkaTloustka.Content.ToString()!);

            // 3. Barva výplně + její název pro výpis
            ComboBoxItem polozkaVypln =
                (ComboBoxItem)cmbVypln.SelectedItem;

            string nazevBarvy = polozkaVypln.Content.ToString()!;

            Brush vypln;

            switch (cmbVypln.SelectedIndex)
            {
                case 0:
                    vypln = Brushes.LightBlue;
                    break;
                case 1:
                    vypln = Brushes.LightGreen;
                    break;
                case 2:
                    vypln = Brushes.Yellow;
                    break;
                case 3:
                    vypln = Brushes.LightCoral;
                    break;
                default:
                    vypln = Brushes.Transparent;
                    break;
            }

            // 4. Vytvoření obrazce – vše se nastaví v konstruktoru
            Obrazec obrazec;

            switch (cmbObrazec.SelectedIndex)
            {
                case 0:
                    obrazec = new Obdelnik(x, y, tloustka, vypln);
                    break;
                case 1:
                    obrazec = new Elipsa(x, y, tloustka, vypln);
                    break;
                case 2:
                    obrazec = new Trojuhelnik(x, y, tloustka, vypln);
                    break;
                case 3:
                    obrazec = new Kruh(x, y, tloustka, vypln);
                    break;
                default:
                    return;
            }

            // 5. Vykreslení, uložení a výpis
            obrazec.Vykresli(platno);
            obrazce.Add(obrazec);

            lstObrazce.Items.Add(
                $"{obrazec.GetType().Name} " +
                $"X: {x:F0}, Y: {y:F0}, " +
                $"čára: {obrazec.TloustkaCary}, " +
                $"výplň: {nazevBarvy}");
        }

        private void BtnSmazat_Click(
            object sender, RoutedEventArgs e)
        {
            platno.Children.Clear();
            obrazce.Clear();
            lstObrazce.Items.Clear();
        }
    }
}