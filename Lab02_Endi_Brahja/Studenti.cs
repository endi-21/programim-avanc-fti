using System;
using System.Collections.Generic;
using System.Text;

namespace Lab02_Endi_Brahja
{
    internal class Studenti
    {
        public string Emri { get; set; } = "";
        public string Mbiemri { get; set; } = "";
        public string Email { get; set; } = "";

        public int Mosha { get; set; }
        public string Niveli { get; set; } = "";
        public List<string> Interesat { get; set; } = new();


        public override string ToString()
        {
            return $"{Emri} {Mbiemri}";
        }
    }
}
