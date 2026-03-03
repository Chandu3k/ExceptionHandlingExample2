using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionHandlingExample2
{
    internal class Temperature : Exception
    {
        int temperature = 0;

        public void ShowTemp()
        {
            if (temperature == 0)
            {
                throw (new NullReferenceException("Zero temperature found"));
            }
            else
            {
                Console.WriteLine("Temperature is " + temperature);
            }
        }
    }
}
