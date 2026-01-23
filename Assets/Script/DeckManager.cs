using UnityEngine;
using System.Collections.Generic;

public class DeckManager : MonoBehaviour
{
    public GameObject cardPrefab;
    public List<Sprite> deckSprites;
    public Transform[] playerHands; // Drag your 4 Hand objects here

    // This is the function the button will call
    public void DealCardsToPlayers()
    {
        ShuffleDeck();

        int cardsPerPlayer = 13;
        int cardIndex = 0;

        for (int i = 0; i < playerHands.Length; i++)
        {
            for (int j = 0; j < cardsPerPlayer; j++)
            {
                if (cardIndex >= deckSprites.Count) break;

                // Calculate a small offset so cards don't stack perfectly on top of each other
                Vector3 offset = new Vector3(j * 0.3f, 0, 0);
                Vector3 spawnPos = playerHands[i].position + offset;

                GameObject newCard = Instantiate(cardPrefab, spawnPos, Quaternion.identity);
                newCard.GetComponent<CardDisplay>().SetCardVisual(deckSprites[cardIndex]);

                // Set the hand as the parent to keep the Hierarchy clean
                newCard.transform.SetParent(playerHands[i]);

                cardIndex++;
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
}