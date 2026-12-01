using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace balatro_copy
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            var deck = new Deck();

            Console.WriteLine($"Deck contains {deck.Cards.Count} cards:");

            foreach (var card in deck.Cards)
            {
                Console.WriteLine($"{card.Value} of {card.Suit}");
            }
        }
    }
}

