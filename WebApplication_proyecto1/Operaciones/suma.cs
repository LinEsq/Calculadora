using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication_proyecto1.Operaciones
{
    public class Suma : IOperacion
    {
        public double Ejecutar(double a, double b)
        {
            return a + b;
        }
    }
}