using System;
using System.Collections.Generic;
using System.Security;

namespace HirlancNT25
{
    class Program
    {
        static void Main(string[] args)
        {
            int bemenetElsoSor = Convert.ToInt32(Console.ReadLine());
            string[] bemenetMasodikSor = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            int[] parsedBemenetMasodikSor = new int[bemenetElsoSor];

            for (int i = 0; i < bemenetMasodikSor.Length; i++)
            {
                parsedBemenetMasodikSor[i] = Convert.ToInt32(bemenetMasodikSor[i]);
            }

            // pretty sure erre lenne egy jobb megoldas is de most nem ezzel kene foglalkoznom

            int[] inditottHiresztelok = new int[bemenetElsoSor + 1];
            int[] kikAdnakDeNemKapnak = new int[bemenetElsoSor + 1];

            for (int k = 0; k < bemenetElsoSor; k++)
            {
                int cel = parsedBemenetMasodikSor[k];

                inditottHiresztelok[cel]++;
            }

            for (int j = 1; j <= bemenetElsoSor; j++)
            {
                if (inditottHiresztelok[j] == 0)
                {
                    kikAdnakDeNemKapnak[j]++;
                }
            }

            int[] allapot = new int[bemenetElsoSor + 1]; // 0 = nem voltunk itt, 1 = most vagyunk rajta, 2 = kesz
            int[] hely = new int[bemenetElsoSor + 1];
            int[] hanyEmbertErEl = new int[bemenetElsoSor + 1];
            List<int> ut = new List<int>();

            int maxHir = 0;
            int maxTanulo = 0;

            for (int l = 1; l <= bemenetElsoSor; l++)
            {
                if (allapot[l] != 0) continue;
                
                ut.Clear();
                int aktualis = l;

                while (allapot[aktualis] == 0)
                {
                    allapot[aktualis] = 1;
                    hely[aktualis] = ut.Count;
                    ut.Add(aktualis);
                    aktualis = parsedBemenetMasodikSor[aktualis-1];
                }
                
                int vege = ut.Count;

                if (allapot[aktualis] == 1)
                {
                    int korHossz = ut.Count - hely[aktualis];
                    for (int i = hely[aktualis]; i < ut.Count; i++)
                    {
                        hanyEmbertErEl[ut[i]] = korHossz;
                        allapot[ut[i]] = 2;
                    }
                    vege = hely[aktualis];
                }

                for (int i = vege - 1; i >= 0; i--)
                {
                    int a = ut[i];
                    hanyEmbertErEl[a] = hanyEmbertErEl[parsedBemenetMasodikSor[a - 1]] + 1;
                    allapot[a] = 2;
                }
            }
            for (int l = 1; l <= bemenetElsoSor; l++)
            {
                if (hanyEmbertErEl[l] > maxHir)
                {
                    maxHir = hanyEmbertErEl[l];
                    maxTanulo = l;
                }
            }
            
            Console.WriteLine(maxTanulo + " " + maxHir);
        }
    }
}