using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UserGuide_Symptoms : MonoBehaviour
{
    [Header("Setting - How to Play")]
    public int idPage;
    private int maxPage;
    public GameObject buttonNext;
    public GameObject buttonPrev;
    public GameObject[] pages_;

    // Start is called before the first frame update
    void Start()
    {
        //Debug.Log("bacacacaca");
        maxPage = pages_.Length - 1;
       
        idPage = -1;
        PageNavigation(true);
    }
    //page navigation with next prev
    public void PageNavigation(bool isNext)
    {
        if (isNext)
        {
            if (idPage < maxPage)
            {
                idPage += 1;
            }
        }
        else
        {
            if (idPage > 0)
            {
                idPage -= 1;
            }
        }

        //show current how-to-play page
        for (int i = 0; i < pages_.Length; i++)
        {
            if (i == idPage)
            {
                pages_[idPage].SetActive(true);
            }
            else
            {
                pages_[i].SetActive(false);
            }
        }
        //button condition
        buttonPrev.GetComponent<Button>().interactable = (idPage != 0);
        buttonPrev.transform.GetChild(1).gameObject.SetActive(idPage == 0);

        buttonNext.GetComponent<Button>().interactable = (idPage != maxPage);
        buttonNext.transform.GetChild(1).gameObject.SetActive(idPage == maxPage);
    }

    public void CloseOpenPanel(bool isOpen)
    {
        if (isOpen)
        {
            idPage = -1;
            PageNavigation(true);

            gameObject.SetActive(true);
        }
        else gameObject.SetActive(false);
    }
}
