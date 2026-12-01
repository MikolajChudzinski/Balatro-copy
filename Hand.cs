using System;
using System.Collections.Generic;
using System.Linq;

namespace balatro_copy
{
    public class Hand
    {
        private readonly List<BasicCard> cards = new();
        private readonly List<BasicCard> selectedCards = new();

        public IReadOnlyList<BasicCard> Cards => cards;
        public IReadOnlyList<BasicCard> SelectedCards => selectedCards;

        public void AddCard(BasicCard card)
        {
            ArgumentNullException.ThrowIfNull(card);
            cards.Add(card);
        }

        public void SelectCard(BasicCard card)
        {
            if (!cards.Contains(card))
            {
                throw new InvalidOperationException("The card is not in this hand.");
            }

            if (!selectedCards.Contains(card))
            {
                selectedCards.Add(card);
            }
        }

        public void DeselectCard(BasicCard card)
        {
            selectedCards.Remove(card);
        }

        public IReadOnlyList<BasicCard> RemoveSelectedCards()
        {
            var removedCards = selectedCards.ToList();

            foreach (var card in removedCards)
            {
                cards.Remove(card);
            }

            selectedCards.Clear();
            return removedCards;
        }
    }
}
