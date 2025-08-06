using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using PackOfCards;

namespace TwoDecks
{
    class Card : IComparable<Card>
    {
        public Suits Suit { get; private set; }
        public Values Value { get; private set; }

        public Card (int suit, int value)
        {
            Suit = (Suits)suit;
            Value = (Values)value;
        }

        public Card(Suits suit, Values value)
        {
            Suit = suit;
            Value = value;
        }

        public override string ToString()
        {
            return $"{Value} of {Suit}";
        }

        public int CompareTo(Card other)
        {
            if (Suit > other.Suit) return -1 ;
            else if (Suit < other.Suit) return 1 ;
            else 
                if (Value > other.Value) return -1;
                else if (Value < other.Value)return 1 ;
                else return 0 ;
        }
    }

    class Deck : ObservableCollection<Card>
    {
        private static Random random = new Random();

        public Deck()
        {
            Reset();
        }

        public Deck(string arquivo)
        {
            if (!string.IsNullOrEmpty(arquivo))
            {
                StreamReader sr = new StreamReader(arquivo);

                while (!sr.EndOfStream)
                {
                    var nextCard = sr.ReadLine();
                    String.Split: var cardParts = nextCard.Split(new char[] { ' ' });

                    var suit = cardParts[2] switch
                    {
                        "Diamonds" => Suits.Diamonds,
                        "Spades" => Suits.Spades,
                        "Hearts" => Suits.Hearts,
                        "Clubs" => Suits.Clubs,
                        _ => throw new InvalidDataException(),
                    };

                    var value = cardParts[0] switch
                    {
                        "Two" => Values.Two,
                        "Three" => Values.Three,
                        "Four" => Values.Four,
                        "Five" => Values.Five,
                        "Six" => Values.Six,
                        "Seven" => Values.Seven,
                        "Eight" => Values.Eight,
                        "Nine" => Values.Nine,
                        "Ten" => Values.Ten,
                        "Jack" => Values.Jack,
                        "Queen" => Values.Queen,
                        "King" => Values.King,
                        "Ace" => Values.Ace,
                        _ => throw new InvalidDataException(),
                    };

                    var card = new Card(suit, value);
                    this.Add(card);
                }
                //sr.ReadToEnd();

                sr.Close();
            } 
        }

        public void Reset()
        {
            Clear();

            for (int suit = 0; suit <= 3; suit++)
            {
                for (int value = 2; value <= 14; value++)
                {
                    Add(new Card(suit, value));
                }
            }
        }

        public Card Deal(int index)
        {
            var cardToDeal = base[index];
            RemoveAt(index);
            return cardToDeal;
        }

        public void Shuffle()
        {
            var copy = new List<Card>(this);
            Clear();
            while (copy.Count > 0)
            {
                var index = random.Next(copy.Count);
                Add(copy[index]);
                copy.RemoveAt(index);
            }
        }

        public void Sort()
        {
            List<Card> sortedCards = new List<Card>(this);
            sortedCards.Sort(new DeckComparer());

            Clear();
            foreach (var card in sortedCards) 
                Add(card);
        }

        public void WriteCards(string arquivo)
        {
            StreamWriter sw = new StreamWriter(arquivo);
            foreach (var card in this) { sw.WriteLine(card.ToString()); }
            sw.Close();
        }
    }

    class DeckComparer : IComparer<Card>
    {
        public int Compare(Card x, Card y)
        {
            if (x.Value > y.Value) return 1;
            else if (x.Value < y.Value) return -1;
            else 
                if (x.Suit > y.Suit) return 1;
                else if (x.Suit < y.Suit) return -1;
            return 0;
        }
    }
}
