using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;



public class CardIngameItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public TMP_Text stamina_lb;
    public Image icon;
    public TMP_Text lv;
    public Image cool_down_progress;

    public Image bg_class;
    public Image bg_flag;

    public Image lock_ob;

    public int stamina;
    public float coolDown;
    public float coolDown_max;
    public UnitClass colorBackground;
    private bool isActive_;
    public int stamina_mission;
    public LayerMask layer_drop;




    public Image draggIcon;
    public GameObject draggObject;
    private RectTransform m_DraggingPlane;
    private RectTransform rt;

    void Start()
    {
        rt = draggObject.GetComponent<RectTransform>();
        draggObject.SetActive(false);
        // cachs de hinh anhr nhan vat ciocn nho hon bằng code mà ko dùng insoector:
        draggIcon.overrideSprite = icon.sprite;
        m_DraggingPlane = gameObject.GetComponentInParent<IngameUi>().parent_drag;
        stamina_lb.text = stamina.ToString();
        isActive_ = false;
        coolDown = 0;
        SetUp();
        MissionManager.instance.OnStaminaChange.AddListener(OnStaminaChange);
        StartCoroutine("LoopCoolDown");

    }

    private void OnStaminaChange(int stamina_, int max)
    {
        stamina_mission = stamina_;
    }


    IEnumerator LoopCoolDown()
    {
        WaitForSeconds wait = new WaitForSeconds(1);
        while (true)
        {
            yield return wait;
            coolDown++;

        }
    }

    public void SetUp()
    {
        bg_class.color = GameManager.instance.getColor(colorBackground);
        Debug.Log(bg_class.color.ToString());
    }
    // Update is called once per frame
    void Update()
    {
        CoolDownCheck();
    }

    private void CoolDownCheck()
    {
        float value = coolDown / coolDown_max;
        cool_down_progress.fillAmount = value;
        isActive_ = coolDown >= coolDown_max;

        if (!isActive_ || stamina > stamina_mission)
        {
            lock_ob.gameObject.SetActive(true);
        }
        else
        {
            lock_ob.gameObject.SetActive(false);
        }

    }

    public void OnActionDrop()
    {
        //if (!isActive_ || stamina > stamina_mission) return;

        coolDown = 0;
        MissionManager.instance.DropUnit(new UnitIngameData { stamina = this.stamina });
    }

    public void OnBeginDrag(PointerEventData eventData)
    {

        if (!isActive_ || stamina > stamina_mission) return;
        draggObject.SetActive(true);

        draggObject.transform.SetParent(m_DraggingPlane.transform, false);
        draggObject.transform.SetAsLastSibling();

        m_DraggingPlane = transform as RectTransform;

        SetDraggedPosition(eventData);
    }

    public void OnDrag(PointerEventData data)
    {
        if (!isActive_ || stamina > stamina_mission) return;
        if (draggObject != null)
            SetDraggedPosition(data);
    }

    private void SetDraggedPosition(PointerEventData data)
    {
        if (data.pointerEnter != null && data.pointerEnter.transform as RectTransform != null)
            m_DraggingPlane = data.pointerEnter.transform as RectTransform;


        Vector3 globalMousePos;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(m_DraggingPlane, data.position, data.pressEventCamera, out globalMousePos))
        {
            rt.position = globalMousePos;
            rt.rotation = m_DraggingPlane.rotation;
            Ray ray = Camera.main.ScreenPointToRay(globalMousePos);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, 100, layer_drop))
            {
                MissionManager.instance.drag_area.SetActive(true);
            }
            else
            {
                MissionManager.instance.drag_area.SetActive(false);
            }
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isActive_ || stamina > stamina_mission) return;
        if (draggObject != null)
        {
            if (MissionManager.instance.drag_area.activeSelf)
            {
                OnActionDrop();
            }

            draggObject.SetActive(false);
            MissionManager.instance.drag_area.SetActive(false);
            draggObject.transform.SetParent(transform, false);
        }

    }
}
