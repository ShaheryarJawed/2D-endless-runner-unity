using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonAnimator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Hover Settings")]
    public float hoverScale = 1.08f;
    public float hoverDuration = 0.15f;
    public Color hoverColor = Color.white;
    public bool changeColorOnHover = false;

    [Header("Press Settings")]
    public float pressScale = 0.95f;
    public float pressDuration = 0.1f;

    [Header("Animation Settings")]
    public AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private RectTransform rectTransform;
    private Image image;
    private Vector3 originalScale;
    private Color originalColor;
    private Vector3 targetScale;
    private float scaleVelocity;
    private bool isHovering;
    private bool isPressed;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        image = GetComponent<Image>();
        originalScale = rectTransform.localScale;
        targetScale = originalScale;
        
        if (image != null)
        {
            originalColor = image.color;
        }
    }

    private void Update()
    {
        if (rectTransform.localScale != targetScale)
        {
            rectTransform.localScale = Vector3.Lerp(rectTransform.localScale, targetScale, Time.unscaledDeltaTime / hoverDuration);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
        if (!isPressed)
        {
            targetScale = originalScale * hoverScale;
            
            if (changeColorOnHover && image != null)
            {
                image.color = hoverColor;
            }
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
        if (!isPressed)
        {
            targetScale = originalScale;
            
            if (changeColorOnHover && image != null)
            {
                image.color = originalColor;
            }
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
        targetScale = originalScale * pressScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
        targetScale = isHovering ? originalScale * hoverScale : originalScale;
    }

    private void OnDisable()
    {
        if (rectTransform != null)
        {
            rectTransform.localScale = originalScale;
        }
        
        if (image != null && changeColorOnHover)
        {
            image.color = originalColor;
        }
    }
}
