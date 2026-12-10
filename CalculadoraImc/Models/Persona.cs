using System;
using System.Collections.Generic;
using System.Text;

namespace CalculadoraImc.Models
{
    public class Persona
    {
        public double Peso { get; set; }
        public double Altura { get; set; }

        public double CalcularIMC()
        {
            return Peso / (Altura * Altura);
        }

        public string ObtenerCategoria()
        {
            double imc = CalcularIMC();
            if (imc < 18.5)
                return "Bajo peso";
            else if (imc < 25)
                return "Normal";
            else if (imc< 30)
                return "Sobrepeso";
            else
                return "Obesidad";
        }
    }
}
