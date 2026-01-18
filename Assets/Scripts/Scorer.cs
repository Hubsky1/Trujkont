using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scorer : MonoBehaviour
{
int hits = 0 ;

    private void  OnCollisionEnter(Collision other)
    {   if(other.gameObject.tag!="hit")
        {
        hits++;
        Debug.Log ("You've bumped itno a thing this many times: "+hits);
        }
    }
}
