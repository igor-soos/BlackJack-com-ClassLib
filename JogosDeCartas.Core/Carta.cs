using System;
using System.Collections.Generic;
using System.Text;

namespace JogosDeCartas.Core
{
    public class Carta
    {
        public string Naipe { get; set; }
        public string Valor { get; set; }

        public Carta(string naipe, string valor)
        {
            Naipe = naipe;
            Valor = valor;
        }

        public override string ToString()
        {
            return $"{Valor} de {Naipe}";
        }
    }
}
