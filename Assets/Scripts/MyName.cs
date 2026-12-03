using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyName : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //N
        Debug.DrawLine(new Vector2(0, 0), new Vector2 (0, 3));
        Debug.DrawLine(new Vector2(0, 3), new Vector2(2, 0));
        Debug.DrawLine(new Vector2(2, 0), new Vector2(2, 3));

        //E
        Debug.DrawLine(new Vector2(3, 0), new Vector2(3, 3));
        Debug.DrawLine(new Vector2(3, 3), new Vector2(5, 3));
        Debug.DrawLine(new Vector2(3, 1.5f), new Vector2(4, 1.5f));
        Debug.DrawLine(new Vector2(3, 0), new Vector2(5, 0));

        //R
        Debug.DrawLine(new Vector2(6, 0), new Vector2(6, 3));
        Debug.DrawLine(new Vector2(6, 3), new Vector2(8, 3));
        Debug.DrawLine(new Vector2(8, 3), new Vector2(8, 1));
        Debug.DrawLine(new Vector2(8, 1), new Vector2(6, 1));
        Debug.DrawLine(new Vector2(6, 1), new Vector2(8, 0));

        //E
        Debug.DrawLine(new Vector2(9, 0), new Vector2(9, 3));
        Debug.DrawLine(new Vector2(9, 3), new Vector2(11, 3));
        Debug.DrawLine(new Vector2(9, 1.5f), new Vector2(10, 1.5f));
        Debug.DrawLine(new Vector2(9, 0), new Vector2(11, 0));

        //A
        Debug.DrawLine(new Vector2(12, 0), new Vector2(13, 3));
        Debug.DrawLine(new Vector2(13, 3), new Vector2(14, 0));
        Debug.DrawLine(new Vector2(12.33f, 1), new Vector2(13.67f, 1));
    }
}
