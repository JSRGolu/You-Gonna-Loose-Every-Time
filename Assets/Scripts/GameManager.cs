using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public List<Cards> deck = new List<Cards>();
    public List<Cards> playerOneHand = new List<Cards>();
    public List<Cards> playerTwoHand = new List<Cards>();
    public List<Cards> playerThreeHand = new List<Cards>();
    public List<Cards> playerFourHand = new List<Cards>();
    public int playerScore = 0;
    public int aiScore = 0;
    public GameObject cardPrefab;
    public Sprite cardSprite;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitializeDeck();
        ShuffleDeck();
        DealHands();
    }

    private void InitializeDeck()
    {
        string[] suits = { "Spade", "Club", "Heart", "Daimond" };
        foreach (string suit in suits)
        {
            for(int rank = 2; rank <=14; rank++)
            {
                Cards card = Instantiate(cardPrefab).GetComponent<Cards>();
                card.SetCard(suit, rank);
                deck.Add(card);
            }
        }
    }

    private void ShuffleDeck()
    {
        for (int i = 0; i < deck.Count; i++)
        {
            Cards temp = deck[i];
            int randomIndex = Random.Range(i, deck.Count);
            deck[i] = deck[randomIndex];
            deck[randomIndex] = temp;
        }
    }

    private void DealHands()
    {
        for(int i=0; i<deck.Count/4; i++)
        {
            playerOneHand.Add(deck[i]);
            playerTwoHand.Add(deck[i+13]);
            playerThreeHand.Add(deck[i+26]);
            playerFourHand.Add(deck[i+39]);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
