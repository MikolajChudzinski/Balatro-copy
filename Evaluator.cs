using System;
using System.Collections.Generic;

namespace balatro_copy
{
    public class Evaluator
    {
        public int CalculateScore(IEnumerable<BasicCard> playedCards)
        {
            ArgumentNullException.ThrowIfNull(playedCards);

            var totalScore = 0;

            foreach (var card in playedCards)
            {
                totalScore += (int)card.Value;
            }

            return totalScore;
        }
    }
}
