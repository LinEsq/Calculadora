using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication_proyecto1.desarrollo
{
    public class dividir: Ioperaciones
    {
        public double Ejecutar(double a, double b)
        {
            if (b == 0)
                throw new DivideByZeroException("No se puede dividir entre cero");

            return a / b;
        }
    }
}