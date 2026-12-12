using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace liste_2026_andrej
{
    internal class graf
    {
        public string[] Cvor;
        public List<grana>[] grane;
        public graf() { }

        public void Unos()
        {
            Console.WriteLine("Unesite broj cvorova");
            int n = Convert.ToInt32(Console.ReadLine());
            Cvor = new string[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Unesite ime cvora");
                Cvor[i] = Console.ReadLine();
            }
            grane = new List<grana>[n];
            for (int i = 0; i < n; i++)
            {
                grane[i] = new List<grana>();
                Console.WriteLine($"Sused cvora {i}");
                int sused = Convert.ToInt32(Console.ReadLine());
                while (sused != -1)
                {
                    grana Nova = new grana();
                    Nova.cvor = sused;
                    Console.WriteLine("Unesite tezinu");
                    int tezina = Convert.ToInt32(Console.ReadLine());
                    Nova.tezina = tezina;
                    grane[i].Add(Nova);
                    Console.WriteLine($"Sused cvora {i}");
                    sused = Convert.ToInt32(Console.ReadLine());
                }
            }
        }
        public void Ispis()
        {
            for (int i = 0; i < Cvor.Length; i++)
            {
                Console.WriteLine($"Cvor {i} {Cvor[i]}");
                foreach (grana g in grane[i])
                {
                    Console.WriteLine($"Sused {g.cvor} Tezina {g.tezina}");
                }
            }
        }
        public void Snimi()
        {
            System.IO.StreamWriter sw = new System.IO.StreamWriter("graf.txt");
            sw.WriteLine(Cvor.Length);
            for (int i = 0; i < Cvor.Length; i++)
            {
                sw.WriteLine(Cvor[i]);
            }
            for (int i = 0; i < Cvor.Length; i++)
            {
                foreach (grana g in grane[i])
                {
                    sw.WriteLine($"{g.cvor}");
                    sw.WriteLine($"{g.tezina}");
                }
                sw.WriteLine("-1");
            }
            sw.Close();
        }
        public void Ucitaj()
        {
            System.IO.StreamReader sr = new System.IO.StreamReader("graf.txt");
            int n = Convert.ToInt32(sr.ReadLine());
            Cvor = new string[n];
            for (int i = 0; i < n; i++)
            {
                Cvor[i] = sr.ReadLine();
            }
            grane = new List<grana>[n];
            for (int i = 0; i < n; i++)
            {
                grane[i] = new List<grana>();
                int sused = Convert.ToInt32(sr.ReadLine());
                while (sused != -1)
                {
                    grana Nova = new grana();
                    Nova.cvor = sused;
                    Nova.tezina = Convert.ToInt32(sr.ReadLine());
                    grane[i].Add(Nova);
                    sused = Convert.ToInt32(sr.ReadLine());
                }
            }
            sr.Close();
        }
        public int povezan()
        {
            int KP = 0;
            Queue<int> Red = new Queue<int>();
            int[] P = new int[Cvor.Length];
            for (int i = 0; i < Cvor.Length; i++)
            {
                P[i] = 0;
            }
            for (int i = 0; i < Cvor.Length; i++)
            {
                if (P[i] == 0)
                {
                    KP++;
                    Red.Enqueue(i);
                    while (Red.Count > 0)
                    {
                        int sled = Red.Dequeue();
                        foreach (grana g in grane[sled])
                        {
                            if (P[g.cvor] == 0)
                            {
                                Red.Enqueue(g.cvor);
                            }
                            P[g.cvor] = KP;
                        }
                    }
                }
            }
            return KP;
        }
        public string BF(int poc)
        {
            string rez = "";
            int[] T = new int[Cvor.Length];
            for (int i = 0; i < Cvor.Length; i++)
            {
                T[i] = 99;
            }
            T[poc] = 0;
            List<grana_t> grane_t = new List<grana_t>();
            for (int i = 0; i < Cvor.Length; i++)
            {
                foreach (grana g in grane[i])
                {
                    grana_t Nova = new grana_t();
                    Nova.from = i;
                    Nova.to = g.cvor;
                    Nova.w = g.tezina;
                    grane_t.Add(Nova);
                }
            }
            int iter = 0;
            while (iter < Cvor.Length)
            {
                int bilo = 0;
                for (int i = 0; i < grane_t.Count; i++)
                {
                    if (T[grane_t[i].from] + grane_t[i].w < T[grane_t[i].to])
                    {
                        T[grane_t[i].to] = T[grane_t[i].from] + grane_t[i].w;
                        bilo = 1;
                    }
                }
                if (bilo == 0) break;
                iter++;
            }
            if (iter == Cvor.Length)
            {
                rez = "Postoji negativan ciklus";
            }
            else
            {
                for (int i = 0; i < Cvor.Length; i++)
                {
                    rez += $"Cvor {i} {Cvor[i]} Tezina {T[i]}\n";
                }
            }
            return rez;
        }

        public void Kruskal()
        {
            List<grana_t> svi = new List<grana_t>();

            for (int i = 0; i < Cvor.Length; i++)
            {
                foreach (grana g in grane[i])
                {
                    grana_t Nova = new grana_t();
                    Nova.from = i;
                    Nova.to = g.cvor;
                    Nova.w = g.tezina;
                    svi.Add(Nova);
                    Console.WriteLine(svi.Count);
                }
            }
            Console.WriteLine(svi.Count);
            int br_oblasti = 0;
            int[] Oblast = new int[Cvor.Length];
            for (int i = 0; i < Cvor.Length; i++)
            {
                Oblast[i] = 0;
            }
            List<grana_t> resenje = new List<grana_t>();
            while (resenje.Count < Cvor.Length - 1)
            {
                int min = svi[0].w;
                int min_index = 0;
                for (int i = 1; i < svi.Count; i++)
                {
                    if (svi[i].w < min)
                    {
                        min = svi[i].w;
                        min_index = i;
                    }
                }
                if ((Oblast[svi[min_index].from] == 0) && (Oblast[svi[min_index].to] == 0))
                {
                    br_oblasti++;
                    Oblast[svi[min_index].from] = br_oblasti;
                    Oblast[svi[min_index].to] = br_oblasti;
                    resenje.Add(svi[min_index]);
                }
                if ((Oblast[svi[min_index].from] == 0) && (Oblast[svi[min_index].to] != 0))
                {
                    Oblast[svi[min_index].from] = Oblast[svi[min_index].to];
                    resenje.Add(svi[min_index]);
                }
                if ((Oblast[svi[min_index].from] != 0) && (Oblast[svi[min_index].to] == 0))
                {
                    Oblast[svi[min_index].to] = Oblast[svi[min_index].from];
                    resenje.Add(svi[min_index]);
                }
                if (Oblast[svi[min_index].from] != (Oblast[svi[min_index].to]))
                {
                    if ((Oblast[svi[min_index].from] != 0) && (Oblast[svi[min_index].to] != 0))
                    {
                        int stara = Oblast[svi[min_index].to];          // sacuvati PRE petlje!
                        int nova = Oblast[svi[min_index].from];
                        for (int i = 0; i < Cvor.Length; i++)
                        {
                            if (Oblast[i] == stara)
                            {
                                Oblast[i] = nova;
                            }
                        }
                    }
                    resenje.Add(svi[min_index]);
                }
                svi.RemoveAt(min_index);
            }
            Console.WriteLine("Resenje");
            int ukupnaTezina = 0;
            foreach (grana_t g in resenje)
            {
                Console.WriteLine($"Grana " + Cvor[g.from] + " - " + Cvor[g.to] + " Tezina: " + g.w.ToString());
                ukupnaTezina += g.w;
            }
            Console.WriteLine($"Ukupna tezina stabla: {ukupnaTezina}");
        }

        public string Dijkstra(int poc)
        {
            string rez = "";
            int[] T = new int[Cvor.Length];
            int[] P = new int[Cvor.Length];
            for (int i = 0; i < Cvor.Length; i++)
            {
                T[i] = 99;
                P[i] = 0;
            }
            T[poc] = 0;
            while (true)
            {
                int i = -1;
                int min = 99;
                for (int j = 0; j < Cvor.Length; j++)
                {
                    if (P[j] == 0 && T[j] < min)
                    {
                        min = T[j];
                        i = j;
                    }
                }
                if (i == -1 || T[i] == 99) break;
                P[i] = 1;
                foreach (grana k in grane[i])
                {
                    if (P[k.cvor] == 0)
                    {
                        if (k.tezina + T[i] < T[k.cvor])
                        {
                            T[k.cvor] = k.tezina + T[i];
                        }
                    }
                }
            }
            for (int i = 0; i < Cvor.Length; i++)
            {
                rez += $"Cvor {i} {Cvor[i]} Tezina {T[i]}\n";
            }
            return rez;
        }

        public void Prim()
        {
            if (Cvor == null || Cvor.Length == 0) return;
            bool[] posecen = new bool[Cvor.Length];
            List<grana_t> resenje = new List<grana_t>();
            posecen[0] = true;
            while (resenje.Count < Cvor.Length - 1)
            {
                int min = int.MaxValue;
                grana_t minGrana = null;
                for (int i = 0; i < Cvor.Length; i++)
                {
                    if (posecen[i])
                    {
                        foreach (grana g in grane[i])
                        {
                            if (!posecen[g.cvor] && g.tezina < min)
                            {
                                min = g.tezina;
                                minGrana = new grana_t();
                                minGrana.from = i;
                                minGrana.to = g.cvor;
                                minGrana.w = g.tezina;
                            }
                        }
                    }
                }
                if (minGrana == null) break;
                resenje.Add(minGrana);
                posecen[minGrana.to] = true;
            }
            Console.WriteLine("Resenje: ");
            int ukupnaTezina = 0;
            foreach (grana_t g in resenje)
            {
                Console.WriteLine($"Grana " + Cvor[g.from] + " - " + Cvor[g.to] + " Tezina: " + g.w.ToString());
                ukupnaTezina += g.w;
            }
            Console.WriteLine($"Ukupna tezina stabla: {ukupnaTezina}");
        }
    }
}
