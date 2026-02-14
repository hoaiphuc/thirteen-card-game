using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class DeckManager : MonoBehaviour
{
    public GameObject cardPrefab;
    public List<Sprite> deckSprites;
    public Transform[] playerHands;

    [Header("Hand Layout Settings")]
    public float cardSpacing = 0.5f; // Adjust this to control how much cards overlap
    public int sortingOrderBase = 10; // Starting sorting order for the first card

    [Header("Discard Settings")]
    public Transform discardPile; // Create an empty GameObject in Scene and assign here
    public float discardSpacing = 0.5f;
    public GameObject hitButton;


    private int currentTurn = 0; // 0 = Player, 1-3 = AI
    private List<CardDisplay> lastPlayedCards = new List<CardDisplay>();
    private HandLogic.HandType lastHandType = HandLogic.HandType.Invalid;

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

        foreach (Transform child in discardPile)
        {
            Destroy(child.gameObject);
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
        List<CardDisplay> selected = new List<CardDisplay>();
        foreach (Transform child in playerHands[0])
        {
            if (child.GetComponent<CardDisplay>().IsSelected())
                selected.Add(child.GetComponent<CardDisplay>());
        }

        HandLogic.HandType currentType = HandLogic.GetHandType(selected);

        // Only show button if it's a valid hand and beats the last play
        bool isLegal = (currentType != HandLogic.HandType.Invalid);
        if (hitButton != null) hitButton.SetActive(isLegal && currentTurn == 0);
    }

    public void OnHitButtonPressed()
    {
        List<CardDisplay> selectedCards = new List<CardDisplay>();

        // 1. Collect the selected cards
        foreach (Transform child in playerHands[0])
        {
            CardDisplay card = child.GetComponent<CardDisplay>();
            if (card.IsSelected())
            {
                selectedCards.Add(card);
            }
        }

        hitButton.SetActive(false);

        ExecuteMove(selectedCards);
        EndTurn();
    }

    public void EndTurn()
    {
        currentTurn = (currentTurn + 1) % 4; // Move to next player

        if (currentTurn != 0) // If it's AI's turn
        {
            StartCoroutine(AIPlayRoutine(currentTurn));
        }
    }

    private System.Collections.IEnumerator AIPlayRoutine(int aiIndex)
    {
        yield return new WaitForSeconds(2.5f); // Delay so player can see what's happening

        // Get AI's hand
        List<CardDisplay> aiHand = new List<CardDisplay>();
        foreach (Transform t in playerHands[aiIndex]) aiHand.Add(t.GetComponent<CardDisplay>());

        // AI Basic Strategy: Find the lowest single card that beat the last play
        var validCard = aiHand.OrderBy(c => c.GetThirteenSortValue())
                              .FirstOrDefault(c => lastPlayedCards.Count == 0 || c.GetThirteenSortValue() > lastPlayedCards.Max(l => l.GetThirteenSortValue()));

        if (validCard != null)
        {
            List<CardDisplay> move = new List<CardDisplay> { validCard };
            ExecuteMove(move);
        }
        else
        {
            Debug.Log("AI " + aiIndex + " Passes");
        }

        EndTurn();
    }

    private void ExecuteMove(List<CardDisplay> cardsToMove)
    {
        // Clear old cards from the discard pile
        foreach (Transform child in discardPile) Destroy(child.gameObject);

        float totalWidth = (cardsToMove.Count - 1) * discardSpacing;
        float startX = -totalWidth / 2f;

        for (int i = 0; i < cardsToMove.Count; i++)
        {
            cardsToMove[i].transform.SetParent(discardPile);
            cardsToMove[i].transform.localPosition = new Vector3(startX + (i * discardSpacing), 0, i * -0.01f);
            cardsToMove[i].GetComponent<SpriteRenderer>().sortingOrder = 100 + i;
            cardsToMove[i].GetComponent<BoxCollider2D>().enabled = false;
            cardsToMove[i].ResetSelectionState();
        }

        lastPlayedCards = cardsToMove;
        lastHandType = HandLogic.GetHandType(cardsToMove);
        SortPlayer1Hand();
    }
}