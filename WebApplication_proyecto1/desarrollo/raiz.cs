using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication_proyecto1.desarrollo
{
    public class raiz
    {
        public static double Calcular(double n)
        {
            if (n < 0)
                throw new ArgumentException("No se puede obtener la raiz de un numero negativo ");

            return Math.Sqrt(n);
        }
    }
}