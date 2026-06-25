using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IngameUi : MonoBehaviour
{
    public TMP_Text stamina_lb;
    public Image stamina_progress;
    public RectTransform parent_drag;
    void Start()
    {
        stamina_lb.text = "0";
        stamina_progress.fillAmount = 0;
        MissionManager.instance.OnStaminaChange.AddListener(OnstanimaChange);
    }
    private void OnstanimaChange(int stamina, int max_stamina)
    {
        float value = (float)stamina / max_stamina;
        stamina_progress.fillAmount = value;
        if (stamina >= max_stamina)
        {
            stamina_lb.text = "Max";
        }
        else
        {
            stamina_lb.text = stamina.ToString();
        }
    }
    // Update is called once per frame
    void Update()
    {

    }
}
