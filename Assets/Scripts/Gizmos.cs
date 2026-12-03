using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class Gizmos : MonoBehaviour
{
    //Public attributes
    public Vector2 point1;
    public Vector2 point2;


    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        //Draw Line
        Debug.DrawLine(point1, point2, Color.red);
        //Draw X
        //Debug.DrawLine(new Vector2(2, 0), new Vector2(0, 2));
        //Debug.DrawLine(new Vector2(0, 0), new Vector2(2, 2));
        
        //Draw Ray
        //Local Axis of an
        Debug.DrawRay(transform.position, transform.up, Color.green);
        Debug.DrawRay(transform.position, transform.right, Color.red);
        Debug.DrawRay(transform.position, transform.forward, Color.blue);
    }
}
