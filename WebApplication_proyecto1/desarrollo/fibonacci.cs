using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication_proyecto1.desarrollo
{
    public class fibonacci
    {
        public static long Calcular(int n)
        {
            if (n < 0)
                throw new ArgumentException("El numero debe ser positivo.");

            if (n == 0) return 0;
            if (n == 1) return 1;

            long a = 0, b = 1, temp; // suma temporal

            for (int i = 2; i <= n; i++)
            {
                temp = a + b;
                a = b;
                b = temp; // suma temporal
            }

            return b;
        }
    }
}