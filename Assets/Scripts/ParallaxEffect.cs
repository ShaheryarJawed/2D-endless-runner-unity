using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    [Header("Parallax Settings")]
    [SerializeField] private float parallaxSpeed = 0.5f;
    [SerializeField] private bool useMouseParallax = true;
    [SerializeField] private float mouseParallaxStrength = 20f;
    
    private RectTransform rectTransform;
    private Vector3 initialPosition;
    private Vector2 screenCenter;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            initialPosition = rectTransform.anchoredPosition;
        }
        screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
    }

    private void Update()
    {
        if (rectTransform != null && useMouseParallax)
        {
            Vector2 mousePosition = Input.mousePosition;
            Vector2 offset = (mousePosition - screenCenter) / screenCenter;
            
            offset *= mouseParallaxStrength;
            
            Vector2 targetPosition = new Vector2(
                initialPosition.x + offset.x,
                initialPosition.y + offset.y
            );
            
            rectTransform.anchoredPosition = Vector2.Lerp(
                rectTransform.anchoredPosition,
                targetPosition,
                Time.deltaTime * parallaxSpeed
            );
        }
    }
}
