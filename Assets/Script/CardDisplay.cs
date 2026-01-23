using UnityEngine;

public class CardDisplay : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;

    // This function allows us to change the card's look
    public void SetCardVisual(Sprite newSprite)
    {
        spriteRenderer.sprite = newSprite;
    }
}
