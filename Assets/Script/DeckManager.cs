using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class DeckManager : MonoBehaviour
{
    public GameObject cardPrefab;
    public List<Sprite> deckSprites;
    public Transform[] playerHands;

    [Header("Hand Layout Settings")]
    public float cardSpacing = 0.5f; // Adjust this to control how much cards overlap
    public int sortingOrderBase = 10; // Starting sorting order for the first card

    public GameObject hitButton;

    private void Start()
    {
        if (hitButton != null) hitButton.SetActive(false);
    }

    public void DealCardsToPlayers()
    {
        ClearOldCards();
        ShuffleDeck();

        int cardsPerPlayer = 13;
        int cardIndex = 0;

        for (int i = 0; i < playerHands.Length; i++)
        {
            // Calculate the starting X position so the hand is perfectly centered
            // Total width of the hand is (number of cards - 1) * spacing
            float totalWidth = (cardsPerPlayer - 1) * cardSpacing;
            float startX = -totalWidth / 2f;

            for (int j = 0; j < cardsPerPlayer; j++)
            {
                if (cardIndex >= deckSprites.Count) break;

                // 1. Create the card as a child of the player hand
                GameObject newCard = Instantiate(cardPrefab, playerHands[i]);

                // 2. Set the Local Position (relative to the player hand)
                // Cards move only on the X axis to create the horizontal line
                float zOffset = j * -0.01f; // Right cards are closer to the camera
                newCard.transform.localPosition = new Vector3(startX + (j * cardSpacing), 0, zOffset);
                newCard.transform.localRotation = Quaternion.identity; // Keep them straight

                // 3. Set Visuals and Name
                CardDisplay display = newCard.GetComponent<CardDisplay>();
                AssignCardData(newCard, deckSprites[cardIndex]);
                newCard.name = "Card_" + deckSprites[cardIndex].name;

                // 4. FIX SORTING: Set the sorting order so each card is on top of the last one
                // The SpriteRenderer needs a higher order to appear in front
                SpriteRenderer sr = newCard.GetComponent<SpriteRenderer>();
                sr.sortingOrder = sortingOrderBase + j;

                cardIndex++;
            }
        }
    }

    void ClearOldCards()
    {
        foreach (Transform hand in playerHands)
        {
            foreach (Transform child in hand)
            {
                Destroy(child.gameObject);
            }
        }
    }

    void ShuffleDeck()
    {
        for (int i = 0; i < deckSprites.Count; i++)
        {
            Sprite temp = deckSprites[i];
            int randomIndex = Random.Range(i, deckSprites.Count);
            deckSprites[i] = deckSprites[randomIndex];
            deckSprites[randomIndex] = temp;
        }
    }

    public void SortPlayer1Hand()
    {
        Transform hand = playerHands[0]; // Player 1
        List<CardDisplay> cardsInHand = new List<CardDisplay>();

        // 1. Collect all cards currently in hand
        foreach (Transform child in hand)
        {
            cardsInHand.Add(child.GetComponent<CardDisplay>());
        }

        // 2. Sort the list using the Thirteen logic
        cardsInHand = cardsInHand.OrderBy(c => c.GetThirteenSortValue()).ToList();

        // 3. Re-position them horizontally
        float totalWidth = (cardsInHand.Count - 1) * cardSpacing;
        float startX = -totalWidth / 2f;

        for (int i = 0; i < cardsInHand.Count; i++)
        {
            float zOffset = i * -0.01f;

            cardsInHand[i].transform.localPosition = new Vector3(startX + (i * cardSpacing), 0, zOffset);

            cardsInHand[i].GetComponent<SpriteRenderer>().sortingOrder = sortingOrderBase + i;
            cardsInHand[i].transform.SetSiblingIndex(i);
        }
    }
    // Helper to read the sprite name and get rank/suit
    void AssignCardData(GameObject cardObj, Sprite sprite)
    {
        string n = sprite.name.ToLower();
        int rank = 0;
        int suit = 0;

        // Get Rank (e.g., "1_club" -> 1)
        string[] parts = n.Split('_');
        int.TryParse(parts[0], out rank);

        // Get Suit
        if (n.Contains("spade")) suit = 0;
        else if (n.Contains("club")) suit = 1;
        else if (n.Contains("diamond")) suit = 2;
        else if (n.Contains("heart")) suit = 3;

        cardObj.GetComponent<CardDisplay>().SetCardVisual(sprite, rank, suit);
    }

    //Choose card function
    // Check if any cards are popped up
    public void CheckSelectedCards()
    {
        bool anySelected = false;

        // Look through Player 1's hand
        foreach (Transform child in playerHands[0])
        {
            if (child.GetComponent<CardDisplay>().IsSelected())
            {
                anySelected = true;
                break;
            }
        }

        // Show button if at least one card is up
        if (hitButton != null) hitButton.SetActive(anySelected);
    }

    public void OnHitButtonPressed()
    {
        Debug.Log("Playing selected cards!");
        // Add your logic here to remove cards from hand or move to center
    }
}