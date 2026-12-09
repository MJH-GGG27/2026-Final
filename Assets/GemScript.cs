using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GemScript : MonoBehaviour
{
    //The player calls this function on the gem whenever they bump into it
    //You can change its contents if you want something different to happen on collection
    //For example, what if the gem teleported to a new location instead of being destroyed?
    public void GetBumped()
    {
        //This destroys the gem
        Destroy(gameObject);
    }
}


