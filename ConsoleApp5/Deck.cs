using System;
using List;
namespace OOP04
{
    public class Deck
    {
        public List<Card> _cards = new List<Card> ();
        public Deck()
        {
            Insialize();
            Shuffle();
        }

        private void Shuffle()
        {
            Random random = new Random();

            for (int i = _cards.Count - 1; i > 0; i--)
            {
                int randomindex = random.Next(i + 1);

                Card temp = _cards[i];
                _cards[i] = _cards[randomindex];
                _cards[randomindex] = temp;
            }
        }

        private void Insialize()
        {
            for (int i = 6; i <= 41; i++)
            {
                if (i <= 14)
                {
                    Card newCard = new Card(i, "черви");
                    _cards.Add(newCard);
                }
                else if (i > 14 && i <= 23)
                {
                    Card newCard = new Card(i - 14, "бубны");
                    _cards.Add(newCard);
                }
                else if (i > 23 && i <= 32)
                {
                    Card newCard = new Card(i - 23, "трефы");
                    _cards.Add(newCard);
                }
                else if (i > 32 && i == 41)
                {
                    Card newCard = new Card(i - 32, "пики");
                    _cards.Add(newCard);
                }
            }
        }
    }
}