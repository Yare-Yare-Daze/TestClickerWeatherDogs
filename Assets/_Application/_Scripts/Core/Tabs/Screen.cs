using UnityEngine;

public abstract class Screen : MonoBehaviour
{
    public CanvasGroup CanvasGroup;
    public virtual void OnScreenShown() { }
    public virtual void OnScreenHidden() { }
}

