using UnityEngine;
using System.Collections;

public class UIElementAnimator : MonoBehaviour
{
    [Header("Animation Settings")]
    public AnimationType animationType = AnimationType.ScaleBounce;
    public float animationDelay = 0f;
    public float animationDuration = 0.6f;
    public bool playOnEnable = true;
    public bool loop = false;
    public float loopDelay = 2f;

    [Header("Scale Settings")]
    public Vector3 startScale = Vector3.zero;
    public Vector3 targetScale = Vector3.one;
    public AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Fade Settings")]
    public float startAlpha = 0f;
    public float targetAlpha = 1f;

    [Header("Position Settings")]
    public Vector2 startOffset = new Vector2(0, -100);
    public AnimationCurve moveCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Rotation Settings")]
    public float rotationAmount = 360f;

    [Header("Continuous Animation")]
    public bool continuousFloat = false;
    public float floatAmount = 10f;
    public float floatSpeed = 2f;

    public bool continuousRotate = false;
    public float rotateSpeed = 30f;

    public bool continuousPulse = false;
    public float pulseScale = 1.1f;
    public float pulseSpeed = 1f;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Vector2 originalPosition;
    private Vector3 originalScale;
    private float floatTime;
    private float pulseTime;

    public enum AnimationType
    {
        ScaleBounce,
        FadeIn,
        SlideFromBottom,
        SlideFromTop,
        SlideFromLeft,
        SlideFromRight,
        RotateIn,
        ScaleAndFade,
        ElasticPop
    }

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        
        if (canvasGroup == null && (animationType == AnimationType.FadeIn || animationType == AnimationType.ScaleAndFade))
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        originalPosition = rectTransform.anchoredPosition;
        originalScale = rectTransform.localScale;
    }

    private void OnEnable()
    {
        if (playOnEnable)
        {
            PlayAnimation();
        }
    }

    private void Update()
    {
        if (continuousFloat)
        {
            floatTime += Time.unscaledDeltaTime * floatSpeed;
            Vector2 floatOffset = Vector2.up * Mathf.Sin(floatTime) * floatAmount;
            rectTransform.anchoredPosition = originalPosition + floatOffset;
        }

        if (continuousRotate)
        {
            rectTransform.Rotate(Vector3.forward, rotateSpeed * Time.unscaledDeltaTime);
        }

        if (continuousPulse)
        {
            pulseTime += Time.unscaledDeltaTime * pulseSpeed;
            float scale = 1f + (Mathf.Sin(pulseTime) * 0.5f + 0.5f) * (pulseScale - 1f);
            rectTransform.localScale = originalScale * scale;
        }
    }

    public void PlayAnimation()
    {
        StopAllCoroutines();
        StartCoroutine(AnimateCoroutine());
    }

    private IEnumerator AnimateCoroutine()
    {
        if (animationDelay > 0)
        {
            yield return new WaitForSecondsRealtime(animationDelay);
        }

        do
        {
            switch (animationType)
            {
                case AnimationType.ScaleBounce:
                    yield return ScaleBounceAnimation();
                    break;
                case AnimationType.FadeIn:
                    yield return FadeInAnimation();
                    break;
                case AnimationType.SlideFromBottom:
                    yield return SlideAnimation(new Vector2(0, -100));
                    break;
                case AnimationType.SlideFromTop:
                    yield return SlideAnimation(new Vector2(0, 100));
                    break;
                case AnimationType.SlideFromLeft:
                    yield return SlideAnimation(new Vector2(-100, 0));
                    break;
                case AnimationType.SlideFromRight:
                    yield return SlideAnimation(new Vector2(100, 0));
                    break;
                case AnimationType.RotateIn:
                    yield return RotateInAnimation();
                    break;
                case AnimationType.ScaleAndFade:
                    yield return ScaleAndFadeAnimation();
                    break;
                case AnimationType.ElasticPop:
                    yield return ElasticPopAnimation();
                    break;
            }

            if (loop && loopDelay > 0)
            {
                yield return new WaitForSecondsRealtime(loopDelay);
            }
        } while (loop);
    }

    private IEnumerator ScaleBounceAnimation()
    {
        rectTransform.localScale = startScale;
        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / animationDuration;
            float curveValue = scaleCurve.Evaluate(t);
            rectTransform.localScale = Vector3.Lerp(startScale, targetScale, curveValue);
            yield return null;
        }

        rectTransform.localScale = targetScale;
    }

    private IEnumerator FadeInAnimation()
    {
        if (canvasGroup == null) yield break;

        canvasGroup.alpha = startAlpha;
        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / animationDuration;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
    }

    private IEnumerator SlideAnimation(Vector2 offset)
    {
        Vector2 startPos = originalPosition + offset;
        rectTransform.anchoredPosition = startPos;
        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / animationDuration;
            float curveValue = moveCurve.Evaluate(t);
            rectTransform.anchoredPosition = Vector2.Lerp(startPos, originalPosition, curveValue);
            yield return null;
        }

        rectTransform.anchoredPosition = originalPosition;
    }

    private IEnumerator RotateInAnimation()
    {
        rectTransform.localScale = startScale;
        rectTransform.localEulerAngles = new Vector3(0, 0, rotationAmount);
        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / animationDuration;
            float curveValue = scaleCurve.Evaluate(t);
            
            rectTransform.localScale = Vector3.Lerp(startScale, targetScale, curveValue);
            rectTransform.localEulerAngles = Vector3.Lerp(new Vector3(0, 0, rotationAmount), Vector3.zero, curveValue);
            yield return null;
        }

        rectTransform.localScale = targetScale;
        rectTransform.localEulerAngles = Vector3.zero;
    }

    private IEnumerator ScaleAndFadeAnimation()
    {
        if (canvasGroup == null) yield break;

        rectTransform.localScale = startScale;
        canvasGroup.alpha = startAlpha;
        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / animationDuration;
            float curveValue = scaleCurve.Evaluate(t);
            
            rectTransform.localScale = Vector3.Lerp(startScale, targetScale, curveValue);
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);
            yield return null;
        }

        rectTransform.localScale = targetScale;
        canvasGroup.alpha = targetAlpha;
    }

    private IEnumerator ElasticPopAnimation()
    {
        rectTransform.localScale = startScale;
        float elapsed = 0f;
        AnimationCurve elasticCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        elasticCurve.AddKey(new Keyframe(0.5f, 1.2f));

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / animationDuration;
            float curveValue = elasticCurve.Evaluate(t);
            rectTransform.localScale = Vector3.Lerp(startScale, targetScale, curveValue);
            yield return null;
        }

        rectTransform.localScale = targetScale;
    }
}
