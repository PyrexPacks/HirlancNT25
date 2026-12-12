// Bemenet
// 11
// 3 1 2 3 2 5 6 5 10 11 10
// itt pl elso ember adja 3 nak, masodik az 1 nek harmadik a 2 nek stb     index adja a leirt szamnak
// 
// kimenet
// 7 6
// kikeressuk azokat a szamokat akik adnak de nem kapnak, es azokon for loop stack fabejaras es ez alapjan novelunk egy szamlalot ami 1 rol indul
// mert mar az eredeti ember tudja az o uzenetet


using System;
using System.Collections.Generic;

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
        
        int[] inditottHiresztelok = new int[bemenetElsoSor+1];
        int[] kikAdnakDeNemKapnak = new int[bemenetElsoSor+1];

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
        
        // mostmar tudjuk hogy ki ad es nem kap
        // minta eseten, 4, 7, 8, 9
        
        // stackel megkeressuk melyik ad legtobb embernek adatot

        int maxHir = 0;
        int maxTanulo = 0;
        
        bool[] voltMarItt = new bool[bemenetElsoSor+1];

        for (int l = 1; l <= bemenetElsoSor; l++)
        {
            if (kikAdnakDeNemKapnak[l] == 1)
            {
                Stack<int> stack = new Stack<int>();
                
                Array.Clear(voltMarItt, 0,  voltMarItt.Length);
                
                stack.Push(l);
                int szamlalo = 0;

                while (stack.Count > 0)
                {
                    int aktualis = stack.Pop();
                    if (voltMarItt[aktualis]) continue;
                    
                    voltMarItt[aktualis] = true;
                    
                    szamlalo++;
                    int kovetkezo = parsedBemenetMasodikSor[aktualis-1];
                    stack.Push(kovetkezo);
                }

                if (szamlalo > maxHir)
                {
                    maxHir = szamlalo;
                    maxTanulo = l;
                }
            }
        }
        Console.WriteLine($"{maxTanulo} {maxHir}");



    }
}}