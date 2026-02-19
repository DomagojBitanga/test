using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test
{
    public class Film
    {
        public string Naziv
        {             get; set;
        }
        public string Redatelj
        {
            get; set;
        }
        public int Godina
        {
            get; set;
        }
        public string Zanr
        {
            get; set;
        }
        public int Trajanje
        {
            get; set;
        }
        public bool Pogledano
        {
            get; set;
        }
        public override string ToString()
        {
            return $"{Naziv}|{Redatelj}|{Godina}|{Zanr}|{Trajanje}|{Pogledano}";
        }

    }
}
