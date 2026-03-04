using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso_5_6439059
{
    public class Credito : Venta
    {
        public static int x;
        public Credito()
        {
            x++;
        }

        public int getX()
        {
            return x;
        }

        //Atributos de la clase Crédito
        public int letras { get; set; }

        //Metodos de la clase Crédito
        public double calculaMontoInteres()
        {
            switch (letras)
            {
                case 3: return 5.0 / 100 * calcularSubtotal();
                case 6: return 10.0 / 100 * calcularSubtotal();
                case 9: return 15.0 / 100 * calcularSubtotal();
                case 12: return 25.0 / 100 * calcularSubtotal();
            }
            return 0;
        }

        public double calculaMontoMensual()
        {
            return (calcularSubtotal() + calculaMontoInteres()) / letras;
        }
    }
}

