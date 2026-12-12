using UnityEngine;
using UnityEngine.EventSystems;

public class Anomaly : MonoBehaviour, IPointerClickHandler
{
    public enum ChangeType { Hide, Move, Rotate, Resize }

    public ChangeType changeType;
    public Vector3 moveOffset = new Vector3(0.5f, 0f, 0f);
    public float rotateDegrees = 25f;
    public float sizeMultiplier = 1.3f;

    Vector3 startPosition, startScale;
    Quaternion startRotation;

    void Awake()
    {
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
            case ChangeType.Rotate: transform.Rotate(0f, 0f, rotateDegrees); break;
            case ChangeType.Resize: transform.localScale = startScale * sizeMultiplier; break;
        }
    }

    public void Restore()
    {
        SetVisible(true);
        transform.localPosition = startPosition;
        transform.localRotation = startRotation;
        transform.localScale = startScale;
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