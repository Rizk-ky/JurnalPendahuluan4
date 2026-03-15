namespace JurnalPendahuluan4
{
    using System;

    class KodePos
    {
        string[] kelurahan = {
        "Batununggal",
        "Kujangsari",
        "Mengger",
        "Wates",
        "Cijaura",
        "Jatisari",
        "Margasari",
        "Sekejati",
        "Kebonwaru",
        "Maleer",
        "Samoja"
    };

        string[] kodepos = {
        "40266",
        "40287",
        "40267",
        "40256",
        "40287",
        "40286",
        "40286",
        "40286",
        "40272",
        "40274",
        "40273"
    };

        public string getKodePos(string inputKelurahan)
        {
            for (int i = 0; i < kelurahan.Length; i++)
            {
                if (kelurahan[i] == inputKelurahan)
                {
                    return kodepos[i];
                }
            }

            return "Kode pos tidak ditemukan";
        }
    }
}