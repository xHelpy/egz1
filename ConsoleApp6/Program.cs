using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    // *****
    // klasa: tablica
    // opis: klasa przechowujaca tablice liczb calkowitych
    // pole: rozmiar - przechowuje rozmiar tablicy (int), liczby - tablica liczb całkowitych (int[])
    // autor: xxxxxxx
    class tablica
    {
        public int rozmiar;
        public int[] liczby;

        public tablica(int rozmiar)
        {
            this.rozmiar = rozmiar;
            this.liczby = new int[rozmiar];
        }

        public void wypelnij()
        {
            Random rand = new Random();
            for (int i = 0; i < rozmiar; i++)
            {
                liczby[i] = rand.Next(1, 100);
            }
        }

        public void wypisz()
        {
            for (int i = 0; i < liczby.Length; i++)
            {
                Console.Write(liczby[i] + " ");
            }
        }

        public void czyNajwieksza()
        {
            int najwieksza = 0;

            for (int i=0; i<liczby.Length; i++)
            {
                if (liczby[i] > najwieksza)
                {
                    najwieksza = liczby[i];
                }
            }
            Console.WriteLine("\n najwieksza: "+najwieksza);
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            tablica t = new tablica(50);
            t.wypelnij();
            t.wypisz();
            t.czyNajwieksza();
            Console.ReadKey();
        }
    }
}
