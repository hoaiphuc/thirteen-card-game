using UnityEngine;

public class CardDisplay : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;

    // Values for sorting
    public int rank; // 1 (Ace) to 13 (King)
    public int suit; // 0: Spade, 1: Club, 2: Diamond, 3: Heart

    public void SetCardVisual(Sprite newSprite, int r, int s)
    {
        spriteRenderer.sprite = newSprite;
        rank = r;
        suit = s;
    }

    // This calculates the "Thirteen" power level
    public int GetThirteenSortValue()
    {
        // Adjust rank for Thirteen: 3 becomes lowest (0), 2 becomes highest (12)
        // Order: 3,4,5,6,7,8,9,10,J(11),Q(12),K(13),A(1),2(2)
        int thirteenRank = rank;
        if (rank == 1) thirteenRank = 14; // Ace is high
        if (rank == 2) thirteenRank = 15; // 2 is highest

        // Multiply rank by 4 and add suit to get a unique weight
        return (thirteenRank * 4) + suit;
    }
}