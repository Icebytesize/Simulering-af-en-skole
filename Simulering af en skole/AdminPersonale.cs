using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulering_af_en_skole
{
    internal class AdminPersonale : Person
    {
        public override void VisInfo()
        {
            Console.WriteLine("Admin Personale");
            base.VisInfo();
        }

        public override void TilføjPerson()
        {
            base.TilføjPerson();
        }
    }
}
