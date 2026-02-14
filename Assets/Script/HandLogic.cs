using System.Collections.Generic;
using System.Linq;

public static class HandLogic
{
    public enum HandType { Invalid, Single, Pair, Triple, Straight }

    public static HandType GetHandType(List<CardDisplay> cards)
    {
        int count = cards.Count;
        if (count == 0) return HandType.Invalid;

        // Sort selected cards by their "Thirteen" value for easy checking
        var sorted = cards.OrderBy(c => c.GetThirteenSortValue()).ToList();

        if (count == 1) return HandType.Single;

        // Check for Pair
        if (count == 2 && sorted[0].rank == sorted[1].rank) return HandType.Pair;

        // Check for Triple
        if (count == 3 && sorted[0].rank == sorted[1].rank && sorted[1].rank == sorted[2].rank) return HandType.Triple;

        // Check for Straight (3+ cards, no 2s allowed in Thirteen straights)
        if (count >= 3 && IsStraight(sorted)) return HandType.Straight;

        return HandType.Invalid;
    }

    private static bool IsStraight(List<CardDisplay> cards)
    {
        for (int i = 0; i < cards.Count - 1; i++)
        {
            if (cards[i].rank == 2 || cards[i + 1].rank == 2) return false;
            // The ranks must be consecutive
            if (cards[i + 1].rank != cards[i].rank + 1 && !(cards[i].rank == 13 && cards[i + 1].rank == 1))
                return false;
        }
        return true;
    }
}