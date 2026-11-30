using UnityEngine;
using UnityEngine.EventSystems;

public class MoveInputButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public PlayerCtrl player;
    public float direction;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (player != null)
            player.SetTouchMove(direction, true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ReleaseDirection();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ReleaseDirection();
    }

    void OnDisable()
    {
        ReleaseDirection();
    }

    void ReleaseDirection()
    {
        if (player != null)
            player.SetTouchMove(direction, false);
    }
}
