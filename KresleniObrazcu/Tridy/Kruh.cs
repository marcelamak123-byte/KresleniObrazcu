using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace KresleniObrazcu.Tridy
{
    public class Kruh : Obrazec
    {
        public Kruh(double x, double y, double tloustkaCary, Brush vypln)
            : base(x, y, tloustkaCary, vypln)
        {
        }

        public override void Vykresli(Canvas platno)
        {
            Ellipse kruh = new Ellipse();

            // Kruh = elipsa se stejnou šířkou a výškou
            kruh.Width = 80;
            kruh.Height = 80;

            kruh.Stroke = Brushes.Black;
            kruh.StrokeThickness = TloustkaCary;
            kruh.Fill = Vypln;

            Canvas.SetLeft(kruh, X);
            Canvas.SetTop(kruh, Y);

            platno.Children.Add(kruh);
        }
    }
}