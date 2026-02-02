using System.Runtime.CompilerServices;

namespace Static
{

    internal class Program
    {
        public sealed class Jegybank
        {
            private static Jegybank _instance = null;

            public double AlapKamat { get; set; }

            private Jegybank()
            {
                Console.WriteLine("--> A Jegybank létrejött (csak egyszer fut le!) <--");
                AlapKamat = 13.0;
            }

            public static Jegybank Instance
            {
                get
                {
                    if (_instance == null)
                    {
                        _instance = new Jegybank();
                    }
                    return _instance;
                }
            }

            public void KamatEmeles(double mertek)
            {
                AlapKamat += mertek;
                Console.WriteLine($"Jegybank: A kamatot megemeltük. Új kamat: {AlapKamat}%");
            }
        }

        public class Ember 
        {
            public static int nepesseg = 0;
            string nev;
            
            public Ember(string nev)
            {
                this.nev = nev;
                nepesseg++;
            }
        }
        public static class Matek
        {
            public static int Osszead( int a, int b)
            {
                return a + b;
            }
            public static int Szoroz(int a, int b)
            {
                return a * b;
            }
        }
        static void Main(string[] args)
        {
           /* Console.WriteLine(Math.PI);
           Ember e1 = new Ember("Gabor");
           Ember e2 = new Ember("Anna");
           Console.WriteLine(Ember.nepesseg);
           int osszeg = Matek.Osszead(5, 10);
            Console.WriteLine(osszeg);*/

            Jegybank bank = Jegybank.Instance;
            bank.KamatEmeles(0.5);
            Console.WriteLine($"Bank 1 kamata:{bank.AlapKamat}");


            Jegybank bank2 = Jegybank.Instance;
            Console.WriteLine($"Bank 2 kamata:{bank2.AlapKamat}");
        }
    }
}
