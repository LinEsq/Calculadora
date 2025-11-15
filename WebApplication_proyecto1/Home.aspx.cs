using System;
using System.Web.Services.Description;
using WebApplication_proyecto1.desarrollo;

namespace WebApplication_proyecto1
{
    public partial class Home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                double valor1 = string.IsNullOrEmpty(tvalor1.Text) ? 0 : Convert.ToDouble(tvalor1.Text);
                double valor2 = string.IsNullOrEmpty(tvalor2.Text) ? 0 : Convert.ToDouble(tvalor2.Text);
                string operacion = ddlOperacion.SelectedValue;

                Ioperaciones op = null;
                double resultado = 0;

                switch (operacion)
                {
                    case "suma":
                        op = new suma();
                        break;

                    case "resta":
                        op = new restar();
                        break;

                    case "multiplicacion":
                        op = new multiplicacion();
                        break;

                    case "division":
                        op = new dividir();
                        break;

                    case "potencia2":
                        lbResultado.Text = "Resultado: " + potencia2.Calcular(valor1);
                        return;

                    case "potencia3":
                        lbResultado.Text = "Resultado: " + potencia3.Calcular(valor1);
                        return;

                    case "raiz":
                        lbResultado.Text = "Resultado: " + raiz.Calcular(valor1);
                        return;

                    case "factorial":
                        lbResultado.Text = "Resultado: " + factorial.Calcular((int)valor1);
                        return;

                    case "fibonacci":
                        lbResultado.Text = "Resultado: " + fibonacci.Calcular((int)valor1);
                        return;
                }

                if (op != null)
                {
                    resultado = op.Ejecutar(valor1, valor2);
                    lbResultado.Text = "Resultado: " + resultado;
                }
            }
            catch (Exception ex)
            {
                lbResultado.Text = "Error: " + ex.Message;
            }
        }
    }
}
