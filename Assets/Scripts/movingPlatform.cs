using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movingPlatform : MonoBehaviour
{
    
    public float speed = 2f;
    public Transform[] points;
    private int i;

    void Start()
    {
        transform.position = points[0].position;
    }
    
    
    void Update()
    {
        if (Vector3.Distance(transform.position, points[i].position) < 0.1f)
        {
            i++;
            if (i == points.Length)
            {
                i = 0;
            }
        }
        transform.position = Vector2.MoveTowards(transform.position, points[i].position, speed * Time.deltaTime);
    }

    
}
