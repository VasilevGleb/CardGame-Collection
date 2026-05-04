using System;
using System.Collections.Generic;
using System.Linq;

namespace CardGame.Core
{

    public class Card
    {
        public string Rank { get; set; }
        public string Suit { get; set; }
        public override string ToString()
        {
            return $"{Suit}{Rank}";
        }
    }
}


