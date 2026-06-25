using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum UnitClass
{
    NORMAL = 1,
    EPIC = 2,
    LEGENDARY = 3
}
public class GameManager : BYSingletonMono<GameManager>
{

    public Color color_normal;
    public Color color_legendary;
    public Color color_epic;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public Color getColor(UnitClass colorBg)
    {
        switch (colorBg)
        {
            case UnitClass.NORMAL:
                Debug.Log("normal1");
                return color_normal;
            case UnitClass.EPIC:
                Debug.Log("epic");
                return color_normal;
            case UnitClass.LEGENDARY:
                Debug.Log("legendary");
                return color_normal;
        }
        Debug.Log("normal2");
        return color_normal;
    }
}
