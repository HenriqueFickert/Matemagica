using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using FMODUnity;

public class ElementContainer : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerUpHandler
{

    public ShelfElement element;
    public Image elementSprite;
    public Image assistSprite;
    public TextMeshProUGUI amountText;
    public bool interactable = true;

    private Vector2 offset;
    private CauldronControllerNew cc;
    private Canvas canvas;

    private Vector3 originalPos;

    private ControladorCrianca controladorCrianca;

    public Animator selectedObject;

	public Tween t;


    private StudioEventEmitter pegarObjetoPrateleiraSom;


    void Awake()
    {
        pegarObjetoPrateleiraSom = GetComponent<StudioEventEmitter>();
        elementSprite = transform.Find("ElementSprite").gameObject.GetComponent<Image>();
        assistSprite = transform.Find("AssistSprite").gameObject.GetComponent<Image>();
        amountText = transform.Find("AmountText").gameObject.GetComponent<TextMeshProUGUI>();
        cc = FindObjectOfType<CauldronControllerNew>().GetComponent<CauldronControllerNew>();
        canvas = FindObjectOfType<Canvas>().GetComponent<Canvas>();
    }

    void Start()
    {
        controladorCrianca = FindObjectOfType<ControladorCrianca>();
        originalPos = transform.position;
    }

    public void UpdateSelf()
    {
        if (element.isGrams)
        {
            elementSprite.sprite = cc.elements.Find(x => x.color == element.color).powderSprite;
        }
        else
        {
            elementSprite.sprite = cc.elements.Find(x => x.color == element.color).potionSprite;
        }

        assistSprite.gameObject.SetActive(CauldronControllerNew.displayAssists);
        assistSprite.sprite = cc.elements.Find(x => x.color == element.color).assist;

        string tmp = "";

        if (element.isDecimal)
        {
            tmp += (element.amount / 1000f).ToString();
            if (element.isGrams)
            {
                tmp += "Kg";
            }
            else
            {
                tmp += "L";
            }
        }
        else
        {
            tmp += element.amount.ToString();
            if (element.isGrams)
            {
                tmp += "g";
            }
            else
            {
                tmp += "ml";
            }
        }

        amountText.text = tmp;

    }

    //sets the element in the container to the specified element
    public void Set(ShelfElement e)
    {
        element = e;
        originalPos = transform.position;
        UpdateSelf();
    }

    public void SetAsTarget(ShelfElement e)
    {
        element = e;

        if (element.isGrams)
        {
            elementSprite.sprite = cc.elements.Find(x => x.color == element.color).highPowderSprite;
        }
        else
        {
            elementSprite.sprite = cc.elements.Find(x => x.color == element.color).highPotionSprite;
        }

        assistSprite.gameObject.SetActive(CauldronControllerNew.displayAssists);
        assistSprite.sprite = cc.elements.Find(x => x.color == element.color).assist;
        amountText.text = element.amount.ToString();
    }

    #region Mouse Interactions

    public void OnPointerDown(PointerEventData eventData)
    {
        if (interactable && !MenuController.estaPausado)
        {
            offset = eventData.position - (Vector2)transform.position;
            controladorCrianca.estaMagia = true;
            selectedObject.SetBool("EstaAtiva", true);
            pegarObjetoPrateleiraSom.Play();
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (interactable && !MenuController.estaPausado)
        {
            controladorCrianca.estaMagia = true;

            canvas.sortingOrder = 1;
            transform.position = eventData.position - offset;
            cc.selected = element;
            GetComponent<CanvasGroup>().blocksRaycasts = false;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (interactable && !MenuController.estaPausado)
        {
            this.transform.position = eventData.position - offset;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (interactable)
        {
            GetComponent<CanvasGroup>().blocksRaycasts = true;
        }

        if (!MenuController.estaPausado)
        {
            if (!CauldronControllerNew.overCauldron)
            {
                transform.DOMove(originalPos, 1, false);
            }
            else
            {
                //gameObject.SetActive(false);
                Destroy(gameObject, 1.2f);
				t = transform.DOMove(cc.potionTurn.position, 0.98f, false).OnComplete(() => cc.potionTurnAnimator.SetTrigger(element.color.ToString()));
				cc.t = t;
            }
            controladorCrianca.estaMagia = false;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!MenuController.estaPausado)
        {
            controladorCrianca.estaMagia = false;
            selectedObject.SetBool("EstaAtiva", false);
        }

    }


    #endregion

}
