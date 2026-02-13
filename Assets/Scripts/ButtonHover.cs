using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public Image targetImage;

    [Header("Colors")]
    public Color normalColor = new Color(1f, 1f, 1f, 0.9f);
    public Color hoverColor  = new Color(1f, 1f, 1f, 1f);

    [Header("Scale")]
    public Vector3 normalScale = Vector3.one;
    public Vector3 hoverScale  = new Vector3(1.04f, 1.04f, 1.04f);
    public Vector3 downScale   = new Vector3(0.98f, 0.98f, 0.98f);

    void Reset()
    {
        targetImage = GetComponent<Image>();
    }

    void Awake()
    {
        if (!targetImage) targetImage = GetComponent<Image>();
        targetImage.color = normalColor;
        transform.localScale = normalScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetImage.color = hoverColor;
        transform.localScale = hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetImage.color = normalColor;
        transform.localScale = normalScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        transform.localScale = downScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        transform.localScale = hoverScale;
    }
}