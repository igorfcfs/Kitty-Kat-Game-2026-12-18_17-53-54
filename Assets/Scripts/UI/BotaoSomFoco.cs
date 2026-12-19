using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Sliders e caixinhas: mouse por cima seleciona e toca o "plim" de menu.</summary>
public class BotaoSomFoco : MonoBehaviour, IPointerEnterHandler, ISelectHandler
{
    public void OnPointerEnter(PointerEventData e)
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(gameObject);
    }

    public void OnSelect(BaseEventData e) => Som.Tocar("menu");
}
