using System;
using System.Collections.Generic;
using System.Text;

namespace TP_MODUL4_103022430001
{
    public class DoorMachine
    {
        public enum State { Terkunci, Terbuka };
        public State currentState;

        public DoorMachine()
        {
            currentState = State.Terkunci;
            Console.WriteLine("Status awal: Pintu terkunci");
        }

        public void jalankanAksi(string perintah)
        {
            if (perintah == "Terbuka")
            {
                currentState = State.Terbuka;
                Console.WriteLine("Pintu tidak terkunci");
            }
            else if (perintah == "Terkunci")
            {
                currentState = State.Terkunci;
                Console.WriteLine("Pintu terkunci");
            }
            else
            {
                Console.WriteLine("Perintah salah!");
            }
        }
    }
}
