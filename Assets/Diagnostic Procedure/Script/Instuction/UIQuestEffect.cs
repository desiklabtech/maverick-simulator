using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIQuestEffect : MonoBehaviour
{
    [HideInInspector] public ProcedureHandler scProcedure;
    [HideInInspector] public Image _img;
    [SerializeField] private float fadeDuration = 0.2f;
    private Coroutine fadeCoroutine;

    // Start is called before the first frame update
    void Start()
    {
        _img = this.GetComponent<Image>();
        scProcedure = this.GetComponent<ProcedureHandler>();
    }

    public void EnterEffect()
    {
        if (!scProcedure.isProcedureCompleted)
        {
            StartFade(0.75f);
        }
    }

    public void ExitEffect()
    {
        if (!scProcedure.isProcedureCompleted)
        {
            StartFade(0.5f);
        }
    }

    void StartFade(float targetAlpha)
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeAlpha(targetAlpha));
    }

    IEnumerator FadeAlpha(float targetAlpha)
    {
        float startAlpha = _img.color.a;
        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startAlpha, targetAlpha, time / fadeDuration);

            Color c = _img.color;
            c.a = newAlpha;
            _img.color = c;

            yield return null;
        }

        // pastikan tepat di akhir
        Color finalColor = _img.color;
        finalColor.a = targetAlpha;
        _img.color = finalColor;
    }
}