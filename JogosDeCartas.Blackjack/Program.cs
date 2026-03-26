using System;
using System.Collections.Generic;
using System.Text;
using JogosDeCartas.Core;

namespace JogosDeCartas.Blackjack
{
    class Program
    {
        static void Main()
        {
            bool jogarNovamente = true;

            while (jogarNovamente)
            {
                Console.Clear();

                var baralho = new Baralho();
                baralho.Embaralhar();

                var jogador = new Jogador("Você");
                var dealer = new Jogador("Dealer");

                // Cartas iniciais
                jogador.Mao.AdicionarCarta(baralho.Comprar());
                jogador.Mao.AdicionarCarta(baralho.Comprar());

                dealer.Mao.AdicionarCarta(baralho.Comprar());
                dealer.Mao.AdicionarCarta(baralho.Comprar());

                Console.WriteLine($"Sua mão: {jogador.Mao} (Total: {jogador.Mao.CalcularPontuacao()})");
                Console.WriteLine($"Dealer mostra: {dealer.Mao.Cartas[0]}");

                // Turno do jogador
                while (jogador.Mao.CalcularPontuacao() < 21)
                {
                    Console.Write("Comprar carta? (s/n): ");
                    var input = Console.ReadLine()?.ToLower();

                    if (input != "s")
                        break;

                    jogador.Mao.AdicionarCarta(baralho.Comprar());

                    Console.WriteLine($"Sua mão: {jogador.Mao} (Total: {jogador.Mao.CalcularPontuacao()})");
                }

                // Turno do dealer
                while (dealer.Mao.CalcularPontuacao() < 17)
                {
                    dealer.Mao.AdicionarCarta(baralho.Comprar());
                }

                Console.WriteLine($"\nMão do Dealer: {dealer.Mao} (Total: {dealer.Mao.CalcularPontuacao()})");

                int jogadorTotal = jogador.Mao.CalcularPontuacao();
                int dealerTotal = dealer.Mao.CalcularPontuacao();

                // Resultado
                if (jogadorTotal > 21)
                    Console.WriteLine("Você perdeu!");
                else if (dealerTotal > 21 || jogadorTotal > dealerTotal)
                    Console.WriteLine("Você ganhou!");
                else if (jogadorTotal == dealerTotal)
                    Console.WriteLine("Empate!");
                else
                    Console.WriteLine("Dealer venceu!");

                // Perguntar se quer jogar novamente
                Console.Write("\nJogar novamente? (s/n): ");
                var resposta = Console.ReadLine()?.ToLower();

                jogarNovamente = resposta == "s";
            }

            Console.WriteLine("\nObrigado por jogar!");
        }
    }
}