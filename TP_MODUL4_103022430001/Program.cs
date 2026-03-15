// See https://aka.ms/new-console-template for more information
using TP_MODUL4_103022430001;

class Program
{
    static void Main(string[] args){
        kodePos objKodePos = new kodePos();

        string kel = "Batununggal";
        string hasil = objKodePos.getKodePos(kel);

        Console.WriteLine($"Kelurahan: {kel}");
        Console.WriteLine($"kodePos  : {hasil}");

        Console.ReadLine();
          
    }
}
