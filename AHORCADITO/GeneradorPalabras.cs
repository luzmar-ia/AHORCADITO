using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ahorcadito
{
    public class GeneradorPalabras
    {
        private List<string> palabras = new List<string>()
        {
            "computadora", "chocolate", "ahorcado", "juego", "paleta", "pelota", "hola"
        };

        private Random random = new Random();

        public string SiguientePalabra
        {
            get
            {
                int index = random.Next(palabras.Count);
                return palabras[index];
            }
        }
    }
}
