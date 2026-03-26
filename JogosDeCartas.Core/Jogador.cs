using System;
using System.Collections.Generic;
using System.Text;

namespace JogosDeCartas.Core
{
    public class Jogador
    {
        public string Nome { get; set; }
        public Mao Mao { get; private set; } = new();

        public Jogador(string nome)
        {
            Nome = nome;
        }
    }
}
