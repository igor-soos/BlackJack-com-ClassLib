using System;
using System.Collections.Generic;
using System.Text;

namespace JogosDeCartas.Core
{
    using System;
    using System.Collections.Generic;

    public class Baralho
    {
        private List<Carta> cartas = new List<Carta>();
        private Random random = new Random();

        public Baralho()
        {
            string[] naipes = { "Copas", "Ouros", "Espadas", "Paus" };
            string[] valores = { "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A" };

            foreach (var naipe in naipes)
            {
                foreach (var valor in valores)
                {
                    cartas.Add(new Carta(naipe, valor));
                }
            }
        }

        public void Embaralhar()
        {
            for (int i = 0; i < cartas.Count; i++)
            {
                int j = random.Next(cartas.Count);
                (cartas[i], cartas[j]) = (cartas[j], cartas[i]);
            }
        }

        public Carta Comprar()
        {
            var carta = cartas[0];
            cartas.RemoveAt(0);
            return carta;
        }
    }
}
