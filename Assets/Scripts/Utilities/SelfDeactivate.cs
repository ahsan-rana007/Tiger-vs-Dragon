using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SelfDeactivate : MonoBehaviour
{
    [SerializeField] private float TimeRequired;

    private void OnEnable()
    {
        this.gameObject.GetComponent<CanvasGroup>().alpha = 1;
        StartCoroutine(FadeAnimation(this.gameObject.GetComponent<CanvasGroup>(), 1, 0, TimeRequired));
    }

    IEnumerator FadeAnimation(CanvasGroup cg, float start, float end, float duration)
    {
        yield return new WaitForSeconds(0.5f);
        float elapsed = 0f;
        while (elapsed < duration)
        {
            cg.alpha = Mathf.Lerp(start, end, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        cg.alpha = end;
        cg.interactable = false;
        cg.blocksRaycasts = false;
        this.gameObject.SetActive(false);
    }


}
