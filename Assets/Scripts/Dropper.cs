using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dropper : MonoBehaviour
{
        MeshRenderer renderer;
       [SerializeField]float timeToWait = 3f;
        Rigidbody body;


    // Start is called before the first frame update
    void Start()
    {
    renderer = GetComponent<MeshRenderer>();
    renderer.enabled= false;
    body = GetComponent<Rigidbody>();
    body.useGravity=false;
       
    }

    // Update is called once per frame
    void Update()
    {
  
      if(Time.time>timeToWait)
      {body.useGravity=true;
      renderer.enabled= true;

        Debug.Log("More than 3 sec passed");
      }
    }
}
