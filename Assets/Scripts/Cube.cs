using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cube : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Debug.DrawLine(new Vector2(0, -3), new Vector2(0, -1));
        Debug.DrawLine(new Vector2(0, -1), new Vector2(2, -1));
        Debug.DrawLine(new Vector2(2, -1), new Vector2(2, -3));
        Debug.DrawLine(new Vector2(2, -3), new Vector2(0, -3));
    }
}
