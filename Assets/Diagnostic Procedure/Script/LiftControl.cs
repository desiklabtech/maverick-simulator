using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LiftControl : MonoBehaviour, IInteractable
{
    public bool isUp;
    public AnimationControllerDiagnostic scAnim;
    public PlayerController scPlayer;

    [Header("Notification")]
    public float speed;
    public float maxTime = 2;
    public GameObject panelNotif;
    
    public void Start()
    {
        maxTime = 2;
    }
    IEnumerator DelayNotification()
    {
        panelNotif.SetActive(true);
        yield return new WaitForSeconds(maxTime);
        panelNotif.SetActive(false);
    }

    public void LiftFunction(bool _isUp)
    {
        isUp = _isUp;
        Interact();
    }

    public void Interact()
    {
    }

    public void LiftControlling(bool isHold, bool isUp)
    {
        if (isHold)
        {
            scAnim.onHold = true;

            if (!scPlayer.onLiftArea)
            {
                if (isUp)
                {
                    if (scAnim.norm_time < 1)
                    {
                        scAnim.norm_time += Time.deltaTime * speed;
                        //Debug.Log("12. hold naik");
                    }
                    else
                    {
                        scAnim.norm_time = 1;
                    }
                }
                else
                {
                    if (scAnim.norm_time > 0)
                    {
                        scAnim.norm_time -= Time.deltaTime * speed;
                        //Debug.Log("12. hold turun");
                    }
                    else
                    {
                        scAnim.norm_time = 0;
                    }
                }
            }
            else
            {
                StartCoroutine(DelayNotification());
            }
        }
    }



    public void DropItem()
    {
        throw new System.NotImplementedException();
    }
}
