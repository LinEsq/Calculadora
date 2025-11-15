using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication_proyecto1.desarrollo
{
    public class factorial // multiplica desde 
    {
        public static long Calcular(int n)
        {
            if (n < 0)
                throw new ArgumentException("El numero debe ser positivo");

            long resultado = 1;

            for (int i = 1; i <= n; i++)
            {
                resultado *= i;
            }

            return resultado;
        }
    }
}