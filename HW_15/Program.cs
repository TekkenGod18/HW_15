using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GeomProgression geomProgression = new GeomProgression();
            geomProgression.SetStart(2);
            geomProgression.SetStep(2);
            Console.WriteLine(geomProgression.GetNext());
            Console.WriteLine(geomProgression.GetNext());
            Console.WriteLine(geomProgression.GetNext());

            ArithProgression arithProgression = new ArithProgression();
            arithProgression.SetStart(3);
            arithProgression.SetStep(2);
            Console.WriteLine(arithProgression.GetNext());
            Console.WriteLine(arithProgression.GetNext());
            Console.WriteLine(arithProgression.GetNext());
            Console.ReadKey();
        }
    }
}
