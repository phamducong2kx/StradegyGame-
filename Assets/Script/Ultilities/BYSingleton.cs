using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BYSingleton<T> where T : class, new()
{
    // Start is called before the first frame update
    public static readonly T singleton = new T();
    public static T instance
    {
        get
        {
            return singleton;
        }
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}

public class BYSingletonMono<T> : MonoBehaviour where T : MonoBehaviour
{
    //du lieu thuc su
    private static T instance_;

    // du lieu chua qua xu li
    public static T instance
    {
        get
        {
            if (instance_ == null)
            {
                instance_ = FindAnyObjectByType<T>();
                if (instance_ == null)
                {
                    // tao 1 gameobject
                    GameObject x = new GameObject();
                    x.name = "[@" + typeof(T).Name + "]";
                    instance_ = x.AddComponent<T>();

                }
            }
            return instance_;
        }

    }

}