using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace JogosDeCartas.Core
{
    public class Mao
    {
        public List<Carta> Cartas { get; private set; } = new();

        public void AdicionarCarta(Carta carta)
        {
            Cartas.Add(carta);
        }

        public int CalcularPontuacao()
        {
            int total = 0;
            int ases = 0;

            foreach (var carta in Cartas)
            {
                if (int.TryParse(carta.Valor, out int valor))
                    total += valor;
                else if (carta.Valor == "A")
                {
                    total += 11;
                    ases++;
                }
                else
                    total += 10;
            }

            while (total > 21 && ases > 0)
            {
                total -= 10;
                ases--;
            }

            return total;
        }

        public override string ToString()
        {
            return string.Join(", ", Cartas);
        }
    }
}