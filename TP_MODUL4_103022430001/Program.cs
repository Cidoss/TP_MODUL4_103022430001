// See https://aka.ms/new-console-template for more information
using TP_MODUL4_103022430001;

class Program
{
    static void Main(string[] args){
        kodePos objKodePos = new kodePos();

        Console.Write("Masukkan nama kelurahan: ");
        string inputKelurahan = Console.ReadLine();

        string hasil = objKodePos.getKodePos(inputKelurahan);
        Console.WriteLine($"Kode Pos {inputKelurahan}: {hasil}");

        Console.WriteLine();

        DoorMachine pintu = new DoorMachine();

        Console.Write("Masukkan perintah : ");
        string input = Console.ReadLine();

        pintu.jalankanAksi(input); 

        Console.ReadLine();
          
    }
}
