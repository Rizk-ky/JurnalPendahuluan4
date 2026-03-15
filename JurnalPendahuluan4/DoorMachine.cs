namespace JurnalPendahuluan4
{
    using System;

    class DoorMachine
    {
        bool terkunci = true;

        public void BukaPintu()
        {
            if (terkunci == true)
            {
                terkunci = false;
                Console.WriteLine("Pintu tidak terkunci");
            }
        }

        public void KunciPintu()
        {
            if (terkunci == false)
            {
                terkunci = true;
                Console.WriteLine("Pintu terkunci");
            }
        }
    }
}