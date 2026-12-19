using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Jeitinho de botão do roteiro (10.4): cresce e ganha orelhinhas de gato quando está em foco.
/// Mouse por cima seleciona o botão, então mouse, teclado e controle andam juntos.
/// </summary>
[RequireComponent(typeof(Button))]
public class BotaoKat : MonoBehaviour, IPointerEnterHandler, ISelectHandler, IDeselectHandler
{
    [Tooltip("Orelhinhas (filhos) que aparecem no foco.")]
    public GameObject orelhas;
    public float escalaFoco = 1.08f;
    public bool somAoFocar = true;

    Button botao;
    bool foco;
    static float podeTocarEm;

    void Awake()
    {
        botao = GetComponent<Button>();
        botao.onClick.AddListener(() => Som.Tocar("confirma"));
    }

    void OnEnable()
    {
        foco = EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject;
        transform.localScale = Vector3.one;
        // não faz barulho no primeiro foco de um painel recém-aberto
        podeTocarEm = Time.unscaledTime + 0.1f;
    }

    public void OnPointerEnter(PointerEventData e)
    {
        if (botao.IsInteractable() && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(gameObject);
    }

    public void OnSelect(BaseEventData e)
    {
        foco = true;
        if (somAoFocar && Time.unscaledTime >= podeTocarEm) Som.Tocar("menu");
    }

    public void OnDeselect(BaseEventData e) => foco = false;

    void Update()
    {
        float alvo = foco && botao.IsInteractable() ? escalaFoco : 1f;
        transform.localScale = Vector3.one * Mathf.MoveTowards(transform.localScale.x, alvo, Time.unscaledDeltaTime * 1.5f);
        if (orelhas != null && orelhas.activeSelf != (foco && botao.IsInteractable())) orelhas.SetActive(foco && botao.IsInteractable());
    }
}
