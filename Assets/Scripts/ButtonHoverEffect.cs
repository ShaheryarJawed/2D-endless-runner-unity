using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Scale Effect")]
    [SerializeField] private float hoverScale = 1.1f;
    [SerializeField] private float scaleSpeed = 10f;

    [Header("Glow Effect")]
    [SerializeField] private bool enableGlow = true;
    [SerializeField] private GameObject glowObject;

    private Vector3 originalScale;
    private Vector3 targetScale;
    private RectTransform rectTransform;
    private bool isHovering = false;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        originalScale = rectTransform.localScale;
        targetScale = originalScale;

        if (glowObject != null)
        {
            glowObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (rectTransform != null)
        {
            rectTransform.localScale = Vector3.Lerp(
                rectTransform.localScale,
                targetScale,
                Time.deltaTime * scaleSpeed
            );
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
        targetScale = originalScale * hoverScale;
        
        if (glowObject != null && enableGlow)
        {
            glowObject.SetActive(true);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
        targetScale = originalScale;
        
        if (glowObject != null)
        {
            glowObject.SetActive(false);
        }
    }
}
