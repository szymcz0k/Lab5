using System;

namespace Lab5
{
    public class Program
    {
        public static void Main()
        {
            // Etap A
            Console.WriteLine("=== Etap A ===");
            Robot r1 = new Robot("Alfa", 50);
            Robot r2 = new Robot("Beta", 50);
            r1.Doladuj(30);
            r1.WyswietlStan();
            r2.WyswietlStan();
            Run.Sprawdz("energia drugiego robota sie nie zmienila", r2.Energia == 50);
            Console.WriteLine();

            // Etap B
            Console.WriteLine("=== Etap B ===");
            Robot r3 = new Robot("Gamma", 10);
            r3.WykonajAkcje();
            r3.WykonajAkcje();
            r3.WyswietlStan();
            Run.Sprawdz("druga akcja nie zmienila stanu", r3.Energia == 0 && r3.LiczbaAkcji == 1);
            Console.WriteLine();

            // Etap E
            Console.WriteLine("=== Etap E ===");
            Robot[] zespol =
            {
                new Robot("Patrol", 30),
                new RobotGasniczy("Strazak", 50, 20),
                new RobotPoszukiwawczy("Szukacz", 40, 100)
            };

            Run.WyswietlZespol(zespol);
            for (int i = 1; i <= 3; i++)
            {
                Run.UruchomRunde(zespol, i);
                Run.WyswietlZespol(zespol);
            }
            Console.WriteLine();

            // Etap F
            Run.SprawdzWalidacje();
            Run.SprawdzPrzypadkiBrzegowe();

            // Rozszerzenie
            Console.WriteLine("=== Rozszerzenie ===");
            Robot[] zespol2 =
            {
                new Robot("Patrol", 30),
                new RobotGasniczy("Strazak", 50, 20),
                new RobotPoszukiwawczy("Szukacz", 40, 100),
                new RobotTransportowy("Tragarz", 60, 250)
            };

            Run.WyswietlZespol(zespol2);
            for (int i = 1; i <= 3; i++)
            {
                Run.UruchomRunde(zespol2, i);
                Run.WyswietlZespol(zespol2);
            }
        }
    }
}