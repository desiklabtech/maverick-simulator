using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class script_bantu_cla2 : MonoBehaviour
{
    // Start is called before the first frame update
    public void DisableRotate()
    {
        if (Component_Location_Assessment2.total_quest_remaining == 0)
        {
            gameObject.SetActive(false);
        }
    }

}
