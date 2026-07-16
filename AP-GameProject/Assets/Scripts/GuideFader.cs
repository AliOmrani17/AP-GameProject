using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

[RequireComponent(typeof(CanvasGroup))]
public class GuideFader : MonoBehaviour, IPointerClickHandler
{
    [Header("Settings")]
    public float fadeDuration = 0.5f;

    private CanvasGroup canvasGroup;
    private bool isFading = false;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {


        if (CutsceneManager.Instance != null && CutsceneManager.Instance.isPlaying)
        {
            return;
        }

        if (!isFading)
        {
            StartCoroutine(FadeOutRoutine());
        }
    }

    private IEnumerator FadeOutRoutine()
    {
        isFading = true;

        canvasGroup.blocksRaycasts = false;

        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        gameObject.SetActive(false);
    }
}