using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulering_af_en_skole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Klasse Diagram
                         Person
                 ┌─────────┼──────────┐
                 │         │          │
            Studerende  Underviser  AdminPersonale
            */
            
            List<Person> personer = new List<Person>();
            int input;
            bool programKøre = true;
            while (programKøre)
            {
                input = 0;
                Console.Clear();
                Console.Write("1: Tilføj Studerende\n2: Tilføj Underviser\n3: Tilføj Admin Personale\n4: Vis Alle Personer\n5: Afslut\n\n> ");
                int.TryParse(Console.ReadLine(), out input );
                Console.Clear();

                switch (input)
                {
                    case 1:
                        Studerende stud = new Studerende();
                        stud.TilføjPerson();
                        personer.Add(stud);
                        break;

                    case 2:
                        Underviser underviser = new Underviser();
                        underviser.TilføjPerson();
                        personer.Add(underviser);
                        break;

                    case 3:
                        AdminPersonale adminPersonale = new AdminPersonale();
                        adminPersonale.TilføjPerson();
                        personer.Add(adminPersonale);
                        break;

                    case 4:
                        foreach (var person in personer)
                        {
                            person.VisInfo();
                        }
                        Console.ReadKey();
                        break;

                    case 5:
                        programKøre = false;
                        break;

                    default:
                        Console.Write("Input ikke forstået, prøv igen");
                        Console.ReadKey();
                        break;
                }




            }
        }
    }
}
