using UnityEngine;

public class CardDisplay : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;

    // Values for sorting
    public int rank; // 1 (Ace) to 13 (King)
    public int suit; // 0: Spade, 1: Club, 2: Diamond, 3: Heart
    private bool isSelected = false;
    private Vector3 originalPosition;
    private float selectionOffset = 0.5f; // How much it moves up

    public void SetCardVisual(Sprite newSprite, int r, int s)
    {
        spriteRenderer.sprite = newSprite;
        rank = r;
        suit = s;
        originalPosition = transform.localPosition;

        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col != null)
        {
            col.size = spriteRenderer.bounds.size;
        }
    }

    // Called when the card is clicked/touched
    private void OnMouseDown()
    {
        ToggleSelection();
    }

    public void ToggleSelection()
    {
        isSelected = !isSelected;

        // We must keep the current Z position so the right-over-left physics stays active
        float currentZ = transform.localPosition.z;

        if (isSelected)
        {
            // Move up, but keep the Z value assigned during sorting
            transform.localPosition = new Vector3(transform.localPosition.x, selectionOffset, currentZ);
        }
        else
        {
            // Move back down, keeping the same Z value
            transform.localPosition = new Vector3(transform.localPosition.x, 0, currentZ);
        }

        FindObjectOfType<DeckManager>().CheckSelectedCards();
    }

    public bool IsSelected() => isSelected;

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

    public void ResetSelectionState()
    {
        isSelected = false;
        // Ensure it is not floating up
        transform.localPosition = new Vector3(transform.localPosition.x, 0, transform.localPosition.z);
    }
}