using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Simulering_af_en_skole
{
    internal abstract class Person
    {
        public string Navn { get; set; }
        public int Alder { get; set; }
        public DateTime Fødselsdato { get; set; }

        public int BeregnAlder()
        {
            DateTime IDag = DateTime.Today;
            Alder = IDag.Year - Fødselsdato.Year;
            
            if (Fødselsdato.Date > IDag.AddYears(-Alder))
            {
                Alder--;
            }

            return Alder;
        }

        public virtual void VisInfo()
        {
            Console.Write($"Navn: {Navn}");
            Console.SetCursorPosition(40, Console.CursorTop);
            Console.Write($"Fødselsdato: {Fødselsdato:dd-MM-yyyy}");
            Console.SetCursorPosition(80, Console.CursorTop);
            Console.Write($"Alder: {Alder}\n\n");

        }

        public virtual void TilføjPerson()
        {
            Console.WriteLine("Indtast informationer på den person du vil oprette");
            Console.Write("Navn: ");
            Navn = Console.ReadLine();
            Console.Write("Fødselsdato (yyyy-mm-dd): ");
            Fødselsdato = DateTime.Parse(Console.ReadLine());
            Alder = BeregnAlder();
        }
    }
}
