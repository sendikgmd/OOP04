using System;
using List;
namespace OOP04
{
    public class Player
    {
        private List<Card> _cardPlayer = new List<Card>();
        public Player(Deck deck) 
        {
            addCardsForPlayer(deck._cards);
        }

        public void addCardsForPlayer(List  <Card> _deck)
        {

            Console.WriteLine("какое количество карт тебе нужно");
            int userInput = Convert.ToInt32(Console.ReadLine());

            if (userInput > 37)
            {
                Console.WriteLine("в колоде всего 36 карт поэтому я покажу всю колоду:");
            }

            for (int i = 0; i < userInput; i++)
            {
                if (_deck.Count > 0)
                {
                    _cardPlayer.Add(_deck[0]);
                    _deck.RemoveAt(0);

                    foreach (Card card in _cardPlayer) 
                    {

                        if (card.Number == 11)
                        {
                            Console.WriteLine($"у тебя валет с мастью карты: {card.Suit}");
                        }
                        else if (card.Number == 12)
                        {
                            Console.WriteLine($"у тебя дама с мастью карты: {card.Suit}");
                        }
                        else if (card.Number == 13)
                        {
                            Console.WriteLine($"у тебя король с мастью карты: {card.Suit}");
                        }
                        else if (card.Number == 14)
                        {
                            Console.WriteLine($"у тебя туз с мастью карты: {card.Suit}");
                        }
                        else
                        {
                            Console.WriteLine($"номер карты {card.Number} её масть {card.Suit}");
                        }
                    }

                }
            }
        }
    }
}