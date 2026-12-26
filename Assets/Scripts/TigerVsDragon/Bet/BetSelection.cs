using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BetSelection : MonoBehaviour
{
    [SerializeField] private GameObject _coinPrefab;
    [SerializeField] private Transform _dragonButtonPos;
    [SerializeField] private Transform _tigerButtonPos;
    [SerializeField] private Transform _equalButtonPos;
    [SerializeField] private Transform _coinStartPositionTemp;
    [SerializeField] private Transform reusableTransform;

    [Range(0f, 0.5f)]
    [SerializeField] private float paddingPercent = 0.2f; // 20% padding from all sides


    private GameObject currentInstCoin;
    public void DragonBet()
    {
        //instantiate coin
        createCoin();
        //give direction to the coin
        currentInstCoin.GetComponent<ChipsMovement>()._coinDirection = GetRandomWorldPositionInsideButton(_dragonButtonPos.gameObject.GetComponent<Button>())/*_dragonButtonPos*/;
        //select in the state that dragon has been selected

    }

    public void TigerBet()
    {
        //instantiate coin
        createCoin();
        //give direction to the coin
        currentInstCoin.GetComponent<ChipsMovement>()._coinDirection = GetRandomWorldPositionInsideButton(_tigerButtonPos.gameObject.GetComponent<Button>());
        //select in the state that tiger has been selected

    }

    public void EqualBet()
    {
        //instantiate coin
        createCoin();
        //give direction to the coin

        currentInstCoin.GetComponent<ChipsMovement>()._coinDirection = GetRandomWorldPositionInsideButton(_equalButtonPos.gameObject.GetComponent<Button>());
        //select in the state that equal has been selected

    }

    private void createCoin()
    {
        // here we can change the reference to the coin that is being instantiated
        // here we will change the starting position of the coin to be instantiated as well
        currentInstCoin = Instantiate(_coinPrefab, _coinStartPositionTemp);

    }


    public Transform GetRandomWorldPositionInsideButton(Button uiButton)
    {
        RectTransform rect = uiButton.GetComponent<RectTransform>();
        Vector3[] worldCorners = new Vector3[4];
        rect.GetWorldCorners(worldCorners);

        Vector3 bottomLeft = worldCorners[0];
        Vector3 topRight = worldCorners[2];

        float width = topRight.x - bottomLeft.x;
        float height = topRight.y - bottomLeft.y;

        float padX = width * paddingPercent;
        float padY = height * paddingPercent;

        float minX = bottomLeft.x + padX;
        float maxX = topRight.x - padX;
        float minY = bottomLeft.y + padY;
        float maxY = topRight.y - padY;

        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);

        Vector3 randomWorldPos = new Vector3(randomX, randomY, bottomLeft.z); // Keep Z same

        reusableTransform.position = randomWorldPos;
        return reusableTransform;
    }
}



