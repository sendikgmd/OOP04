using System;

namespace OOP04
{
    public class Card
    {
        public int Number { get; private set; }
        public string Suit { get; private set; }

        public Card(int number, string suit)
        {
            Number = number;
            Suit = suit;
        }
    }

}