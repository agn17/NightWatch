using UnityEngine;
using UnityEngine.EventSystems;

// Add to every object that can change. It needs a Collider2D (and the camera needs a Physics 2D Raycaster).
public class Anomaly : MonoBehaviour, IPointerClickHandler
{
    public enum ChangeType { Hide, Move, Rotate, Resize, SwapSprite, Tint }

    public ChangeType changeType;

    [Header("Move")]
    public Vector3 moveOffset = new Vector3(0.5f, 0f, 0f);

    [Header("Rotate")]
    public float rotateDegrees = 25f;

    [Header("Resize")]
    public float sizeMultiplier = 1.3f;

    [Header("Swap Sprite")]
    public Sprite alternateSprite;

    [Header("Tint")]
    public Color tintColor = new Color(0.8f, 0.2f, 0.2f, 1f);

    SpriteRenderer sr;
    Sprite startSprite;
    Color startColor;
    Vector3 startPosition, startScale;
    Quaternion startRotation;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            startSprite = sr.sprite;
            startColor = sr.color;
        }
        startPosition = transform.localPosition;
        startRotation = transform.localRotation;
        startScale = transform.localScale;
    }

    public void Apply()
    {
        switch (changeType)
        {
            // Only the visuals are hidden, so the empty spot can still be clicked.
            case ChangeType.Hide: SetVisible(false); break;
            case ChangeType.Move: transform.localPosition = startPosition + moveOffset; break;
            case ChangeType.Rotate: transform.localRotation = startRotation * Quaternion.Euler(0f, 0f, rotateDegrees); break;
            case ChangeType.Resize: transform.localScale = startScale * sizeMultiplier; break;
            case ChangeType.SwapSprite:
                if (sr != null && alternateSprite != null) sr.sprite = alternateSprite;
                else Debug.LogWarning($"{name}: SwapSprite needs a SpriteRenderer and an Alternate Sprite.");
                break;
            case ChangeType.Tint:
                if (sr != null) sr.color = tintColor;
                break;
        }
    }

    public void Restore()
    {
        SetVisible(true);
        transform.localPosition = startPosition;
        transform.localRotation = startRotation;
        transform.localScale = startScale;
        if (sr != null)
        {
            sr.sprite = startSprite;
            sr.color = startColor;
        }
    }

    void SetVisible(bool visible)
    {
        foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = visible;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        NightWatch.Instance.Report(this);
    }
}