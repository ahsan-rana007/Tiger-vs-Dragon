using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.UI;

public class CardsShuffle : MonoBehaviour
{
    public GameObject TigerCardRef;
    public GameObject DragonCardRef;
    public Sprite[] Aces = new Sprite[4];
    public Sprite[] Twos = new Sprite[4];
    public Sprite[] Threes = new Sprite[4];
    public Sprite[] Fours = new Sprite[4];
    public Sprite[] Fives = new Sprite[4];
    public Sprite[] Sixes = new Sprite[4];
    public Sprite[] Sevens = new Sprite[4];
    public Sprite[] Eights = new Sprite[4];
    public Sprite[] Nines = new Sprite[4];
    public Sprite[] Tens = new Sprite[4];
    public Sprite[] Joules = new Sprite[4];
    public Sprite[] Queens = new Sprite[4];
    public Sprite[] Kings = new Sprite[4];
    public Sprite DragonOrg;
    public Sprite TigerOrg;

    // for getting manipulated results as done in casino
    public void ManipulatedCardShuffle()
    {

    }

    public int[] FairCardShuffle()
    {
        //random number within range of 14 for both tiger and dragon 
        int dragonCardNo = Random.Range(1, 14);
        int TigerCardNo = Random.Range(1, 14);

        //find random elements of these string named arrays
        //switch these Sprites thus made with the above Sprites
        int[] tempStore = { dragonCardNo, TigerCardNo };
        return tempStore;
        //DragonCardRef.GetComponent<Image>().sprite = searchSpriteWithName(dragonCardNo)[Random.Range(0, 4)];
        //TigerCardRef.GetComponent<Image>().sprite = searchSpriteWithName(TigerCardNo)[Random.Range(0, 4)];
    }

    public void ResetCardFront()
    {
        TigerCardRef.GetComponent<Image>().sprite = TigerOrg;
        DragonCardRef.GetComponent<Image>().sprite = DragonOrg;
    }

    public void ShowFairCardShuffle(int[] Cards, int[] colourType)
    {
        DragonCardRef.GetComponent<Image>().sprite = searchSpriteWithName(Cards[0])[colourType[0]];
        TigerCardRef.GetComponent<Image>().sprite = searchSpriteWithName(Cards[1])[colourType[1]];
    }

    public Sprite[] searchSpriteWithName(int count)
    {
        switch (count) 
        {
            case 1:
                return Aces;
            case 2:
                return Twos;
            case 3:
                return Threes;
            case 4:
                return Fours;
            case 5:
                return Fives;
            case 6:
                return Sixes;
            case 7:
                return Sevens;
            case 8:
                return Eights;
            case 9:
                return Nines;
            case 10:
                return Tens;
            case 11:
                return Joules;
            case 12:
                return Queens;
            case 13:
                return Kings;
        }
        return null;

    }

}
