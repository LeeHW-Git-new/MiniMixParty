using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonEcho : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData e)
    {
        Debug.Log($"[UI] Click on {name} at {e.position}");
    }
}
