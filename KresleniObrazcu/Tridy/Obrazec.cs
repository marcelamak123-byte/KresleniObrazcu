using System.Windows.Controls;
using System.Windows.Media;

namespace KresleniObrazcu.Tridy
{
    public abstract class Obrazec
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double TloustkaCary { get; set; }
        public Brush Vypln { get; set; }

        // Konstruktor – nastaví všechny společné vlastnosti
        public Obrazec(double x, double y, double tloustkaCary, Brush vypln)
        {
            X = x;
            Y = y;
            TloustkaCary = tloustkaCary;
            Vypln = vypln;
        }

        public abstract void Vykresli(Canvas platno);
    }
}