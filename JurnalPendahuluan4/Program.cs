using JurnalPendahuluan4;
using System;

class Program
{
    static void Main(string[] args)
    {

        KodePos kp = new KodePos();

        Console.WriteLine(kp.getKodePos("Batununggal"));
        Console.WriteLine(kp.getKodePos("Kujangsari"));
        Console.WriteLine(kp.getKodePos("bekasi"));

        Console.WriteLine();

        DoorMachine pintu = new DoorMachine();

        pintu.BukaPintu();
        pintu.KunciPintu();
    }
}