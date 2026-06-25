using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


public class UnitIngameData
{
    public int stamina;
}
public class MissionManager : BYSingletonMono<MissionManager>
{
    private int stamina_;
    public int Stamina
    {
        private set
        {
            stamina_ = value;
            if (stamina_ > max_Stamina)
            {
                stamina_ = max_Stamina;
            }
            OnStaminaChange?.Invoke(stamina_, max_Stamina);
        }
        get
        {
            return stamina_;
        }
    }
    public UnityEvent<int, int> OnStaminaChange;
    private const int max_Stamina = 20;
    public GameObject drag_area;

    // Start is called before the first frame update
    IEnumerator Start()
    {
        WaitForSeconds wait_1_second = new WaitForSeconds(1);
        while (true)
        {
            yield return wait_1_second;
            Stamina++;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void DropUnit(UnitIngameData unitIngameData)
    {
        Stamina -= unitIngameData.stamina;
    }
}
