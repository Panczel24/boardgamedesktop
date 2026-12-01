using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Collections.Generic;
using System.Text;

namespace boardgamedesktop
{
    internal class Statisztika
    {
        private static List<BoardGame> boardgames = new List<BoardGame>();
        public static void Run()
        {
            try{
                boardgames = Database.GetBoardGames();

                //feladatok függvényei meghívása
                TarsasJatekokSzama();
                LegtobbJatekos();
                LegalabbNegyJatekos();
                KeresesKategoriaAlapjan();
            }
            catch (Exception e)
            {
                Console.WriteLine("Nem sikerült a kapcsolódás az adatbázishoz");
                Console.WriteLine(e.Message);
                Environment.Exit(1);
            }
        }

        private static void TarsasJatekokSzama()
        {
            int db = boardgames.Count();
            Console.WriteLine($"Társasjátékok száma:{db}");
        }

        private static void LegtobbJatekos()
        {
            int max = boardgames.Max(b => b.Players);
            BoardGame jatek = boardgames.First(b => b.Players == max);
            Console.WriteLine($"Legtöbb játékos:{max}, játék neve: {jatek.Name}, kategóriája:{jatek.Category}");


        }

        private static void LegalabbNegyJatekos()
        {
            int db = boardgames.Count(b => b.Players >= 4);
            Console.WriteLine($"Legalább 4 játékossal játszahtó társasok száma:{db}");

        }

        private static void KeresesKategoriaAlapjan()
        {
            Console.Write("add meg a keresett kategóriát: ");
            string kategoria = Console.ReadLine();

            var talalatok = boardgames.Where(b => b.Category == kategoria).ToList();
            if(talalatok.Count == 0)
            {
                Console.WriteLine("nincs ilyen kategóriájú játék");
            }
            else
            {
                foreach(var jatek in talalatok)
                {
                    Console.WriteLine($"{jatek.Name} - {jatek.Players}");
                }
            }
        }
    }
}
