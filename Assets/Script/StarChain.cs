using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarChain : MonoBehaviour
{
   public Animator nextStar;

   public void ShowNext()
    {
        if (nextStar != null)
            nextStar.SetTrigger("Show");
    }
}
