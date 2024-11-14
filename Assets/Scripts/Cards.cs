using UnityEngine;
using UnityEngine.UI;

public class Cards : MonoBehaviour
{
    public string suit;
    public int rank;
    public Sprite cardSprite;

    public void SetCard(string suit, int rank)
    {
        this.suit = suit;
        this.rank = rank;
        /**
        this.cardSprite = sprite;
        GetComponent<Image>().sprite = sprite; **/
    }
}
