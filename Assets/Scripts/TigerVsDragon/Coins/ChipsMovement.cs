using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using Unity.Netcode;
using UnityEngine;

public class ChipsMovement : MonoBehaviour
{
    public Transform _coinDirection;
    public Transform OriginPosition;

    [SerializeField] private float _timeToReach;
    [SerializeField] private float _timeToBack;
    [SerializeField] private float _scaleTime;
    [SerializeField] private Ease moveEase;
    [SerializeField] private Ease BackAnimation;
    [SerializeField] public float AnimationDelay;
    public int ChipType;
    public int BetType;

    public event Action<int, int> OnCoinSpawned;


    public void AnimateChip()
    {
        OnCoinSpawned?.Invoke(BetType, ChipType);
        this.gameObject.transform.DOMove(_coinDirection.position, _timeToReach).SetEase(moveEase);
        this.gameObject.transform.DOScale(1f, 0.15f);        
    }

    public async void AnimateChipBack(float delay)
    {
        var moveTween =transform.DOMove(this.gameObject.transform.parent.transform.position, _timeToBack).SetEase(BackAnimation).SetDelay(delay);

        // Wait for both tweens to complete
        await System.Threading.Tasks.Task.WhenAll(moveTween.AsyncWaitForCompletion()/*, scaleTween.AsyncWaitForCompletion()*/);

        // Then disable the object
        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        OnCoinSpawned = null;
        DOTween.Kill(transform);
    }
}
