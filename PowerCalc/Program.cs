using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerCalc
{
    public class PowerCalculator
    {


        public double CalculatePower(int alap, int hatvany)
        {
            double number = alap;

            if (alap == 0 && hatvany == 0)
            {
                return 1;
            }
            if (hatvany == 0)
            {
                return 1;
            }

            if (alap == 0)
            {
                return 0;
            }

            if (alap == 1)
            {
                return 1;
            }

            if (alap <0 && hatvany % 2 == 1)
            {
                return number;
            }

            if (hatvany < 0)
            {
                double HATVANY = hatvany * -1;
                double eredmeny = Math.Pow(alap, HATVANY);
                return eredmeny;
            }




            for (int i = 0; i < hatvany; i++)
            {
                number += alap;
            }
            return number;
        }
        static void Main(string[] args)
        {
            PowerCalculator powerCalculator = new PowerCalculator();
            Console.WriteLine(powerCalculator.CalculatePower(-3,4));

            Console.ReadKey();
        }
    }
}
