using System;
using System.Collections.Generic;
using System.Linq;

namespace CardGame.Core
{
    public class Deck
    {
        public List<Card> Cards { get; private set; } = new List<Card>();
        private Random rng = new Random();

        public Deck()
        {
            CreateDeck();
        }

        private void CreateDeck()
        {
            Cards.Clear();

            string[] suits = { "♠", "♥", "♦", "♣" };
            string[] ranks = { "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A" };

            foreach (var suit in suits)
            {
                foreach (var rank in ranks)
                {
                    Cards.Add(new Card { Rank = rank, Suit = suit });
                }
            }
        }

        public void Shuffle()
        {
            Cards = Cards.OrderBy(x => rng.Next()).ToList();
        }

        public Card Draw()
        {
            if (Cards.Count == 0)
            {
                throw new InvalidOperationException("Deck is empty");
            }
            var card = Cards[0];
            Cards.RemoveAt(0);
            return card;
        }
    }
}