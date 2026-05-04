using System;
using System.Collections.Generic;
using System.Linq;

namespace CardGame.Core
{
    public class Player
    {
        public string Name { get; set; }
        public List<Card> Hand { get; set; } = new List<Card>();

    }
}