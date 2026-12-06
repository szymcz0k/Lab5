using System;
using System.Collections.Generic;

namespace Lab5
{
    public class Program
    {
        public static void Main()
        {
            // Etap A
            Console.WriteLine("=== Etap A ===");
            RobotPatrolowy r1 = new RobotPatrolowy("Alfa", 50);
            RobotPatrolowy r2 = new RobotPatrolowy("Beta", 50);
            r1.Doladuj(30);
            r1.WyswietlStan();
            r2.WyswietlStan();
            Run.Sprawdz("energia drugiego robota sie nie zmienila", r2.Energia == 50);

            RobotPatrolowy r3 = new RobotPatrolowy("Gamma", 10);
            r3.WykonajAkcje();
            r3.WykonajAkcje();
            Run.Sprawdz("druga akcja nie zmienila stanu", r3.Energia == 0 && r3.LiczbaAkcji == 1);

            // Robot r = new Robot("Test", 50); // blad kompilacji - klasa abstrakcyjna
            Console.WriteLine();

            // Etap B
            Console.WriteLine("=== Etap B ===");
            RobotPatrolowy patrol = new RobotPatrolowy("Patrol", 30);
            RobotGasniczy strazak = new RobotGasniczy("Strazak", 50, 20);
            RobotPoszukiwawczy szukacz = new RobotPoszukiwawczy("Szukacz", 40, 100);

            List<Robot> zespol = new List<Robot>();
            zespol.Add(patrol);
            zespol.Add(strazak);
            zespol.Add(szukacz);

            Run.WyswietlZespol(zespol);
            for (int i = 1; i <= 3; i++)
            {
                Run.UruchomRunde(zespol, i);
                Run.WyswietlZespol(zespol);
            }

            Run.Sprawdz("Patrol po 3 rundach: energia 0, akcje 3", patrol.Energia == 0 && patrol.LiczbaAkcji == 3);
            Run.Sprawdz("Strazak po 3 rundach: energia 10, woda 0, akcje 2",
                strazak.Energia == 10 && strazak.ZapasWody == 0 && strazak.LiczbaAkcji == 2);
            Run.Sprawdz("Szukacz po 3 rundach: energia 10, akcje 2", szukacz.Energia == 10 && szukacz.LiczbaAkcji == 2);

            RobotPatrolowy rezerwa = new RobotPatrolowy("Rezerwa", 10);
            zespol.Add(rezerwa);
            Run.UruchomRunde(zespol, 4);
            Run.WyswietlZespol(zespol);
            Run.Sprawdz("Rezerwa po 4 rundzie: energia 0, akcje 1", rezerwa.Energia == 0 && rezerwa.LiczbaAkcji == 1);
            Console.WriteLine();

            // Etap C
            Console.WriteLine("=== Etap C ===");
            ZbiornikWody zbiornik = new ZbiornikWody(20);

            List<IUzupelnialnyWoda> stacja = new List<IUzupelnialnyWoda>();
            stacja.Add(strazak);
            stacja.Add(zbiornik);
            // stacja.Add(patrol); // blad kompilacji - RobotPatrolowy nie implementuje IUzupelnialnyWoda

            foreach (IUzupelnialnyWoda element in stacja)
            {
                element.UzupelnijWode(5);
            }

            Console.WriteLine("Strazak woda: " + strazak.ZapasWody + " l");
            Console.WriteLine("Zbiornik woda: " + zbiornik.ZapasWody + " l");
            Console.WriteLine();

            // Etap D
            Console.WriteLine("=== Etap D ===");
            Run.Sprawdz("Strazak ma 5 l, zbiornik ma 25 l", strazak.ZapasWody == 5 && zbiornik.ZapasWody == 25);

            try
            {
                strazak.UzupelnijWode(0);
                Run.Sprawdz("Strazak UzupelnijWode(0)", false);
            }
            catch (ArgumentOutOfRangeException)
            {
                Run.Sprawdz("Strazak UzupelnijWode(0)", strazak.ZapasWody == 5);
            }

            try
            {
                strazak.UzupelnijWode(21);
                Run.Sprawdz("Strazak UzupelnijWode(21)", false);
            }
            catch (ArgumentOutOfRangeException)
            {
                Run.Sprawdz("Strazak UzupelnijWode(21)", strazak.ZapasWody == 5);
            }

            try
            {
                zbiornik.UzupelnijWode(0);
                Run.Sprawdz("Zbiornik UzupelnijWode(0)", false);
            }
            catch (ArgumentOutOfRangeException)
            {
                Run.Sprawdz("Zbiornik UzupelnijWode(0)", zbiornik.ZapasWody == 25);
            }

            try
            {
                zbiornik.UzupelnijWode(21);
                Run.Sprawdz("Zbiornik UzupelnijWode(21)", false);
            }
            catch (ArgumentOutOfRangeException)
            {
                Run.Sprawdz("Zbiornik UzupelnijWode(21)", zbiornik.ZapasWody == 25);
            }

            try
            {
                ZbiornikWody zly = new ZbiornikWody(-1);
                Run.Sprawdz("Zbiornik z zapasem -1", false);
            }
            catch (ArgumentOutOfRangeException)
            {
                Run.Sprawdz("Zbiornik z zapasem -1", true);
            }
            Console.WriteLine();

            // Sprawdzenia z poprzedniego laboratorium
            Run.SprawdzWalidacje();
            Run.SprawdzPrzypadkiBrzegowe();
        }
    }
}
