using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UserGuide_ : MonoBehaviour
{
    public int idPage;
    public GameObject[] navButton;
    public GameObject[] pagesMain;

    [Space]
    [Header("Setting - How to Play")]
    public int idPageHTP;
    private int maxPagHTP;
    public GameObject buttonNext;
    public GameObject buttonPrev;
    public GameObject[] parentMain;
    public GameObject[] pagesHowtoPlay;

    [Space]
    [Header("With Device Type")]
    public bool isDiffDeviceType;
    public int idDevice;
    public GameObject buttonNext_desktop;
    public GameObject buttonPrev_desktop;
    public GameObject buttonNext_mobile;
    public GameObject buttonPrev_mobile;
    public GameObject[] navButton_type;
    public GameObject[] navButton_Devicetype;
    public GameObject[] pagesMain_type;
    public GameObject[] pagesHowtoPlay_type_desktop;
    public GameObject[] pagesHowtoPlay_type_mobile;

    // Start is called before the first frame update
    void Start()
    {
        maxPagHTP = pagesHowtoPlay.Length-1;
        idPage = -1;
        idPageHTP = -1;

        PageNavigationToggle(true);
        PageNavigation(true);

        parentMain[0].SetActive(!isDiffDeviceType);
        parentMain[1].SetActive(isDiffDeviceType);//ada tipe
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PageNavigationToggle(bool isControlsPanel)
    {
        idPage = isControlsPanel ? 0 : 1;

        //show current main page
        for (int i = 0; i < pagesMain.Length; i++)
        {
            if (i == idPage)
            {
                pagesMain[idPage].SetActive(true);
                pagesMain_type[idPage].SetActive(true);
                navButton[idPage].transform.GetChild(1).gameObject.SetActive(true);
                navButton_type[idPage].transform.GetChild(1).gameObject.SetActive(true);
            }
            else
            {
                pagesMain[i].SetActive(false);
                pagesMain_type[i].SetActive(false);
                navButton[i].transform.GetChild(1).gameObject.SetActive(false);
                navButton_type[i].transform.GetChild(1).gameObject.SetActive(false);
            }
        }
    }

    //page navigation with next prev
    public void PageNavigation(bool isNext)
    {
        if (isNext)
        {
            if (idPageHTP < maxPagHTP)
            {
                idPageHTP += 1;
            }
        }
        else
        {
            if (idPageHTP > 0)
            {
                idPageHTP -= 1;
            }
        }

        //show current how-to-play page
        for (int i = 0; i < pagesHowtoPlay.Length; i++)
        {
            if (i == idPageHTP)
            {
                pagesHowtoPlay[idPageHTP].SetActive(true);
                pagesHowtoPlay_type_desktop[idPageHTP].SetActive(true);
                pagesHowtoPlay_type_mobile[idPageHTP].SetActive(true);
            }
            else
            {
                pagesHowtoPlay[i].SetActive(false);
                pagesHowtoPlay_type_desktop[i].SetActive(false);
                pagesHowtoPlay_type_mobile[i].SetActive(false);
            }
        }

        //button condition
        buttonPrev.GetComponent<Button>().interactable = (idPageHTP != 0);
        buttonPrev.transform.GetChild(1).gameObject.SetActive(idPageHTP == 0);

        buttonPrev_desktop.GetComponent<Button>().interactable = (idPageHTP != 0);
        buttonPrev_desktop.transform.GetChild(1).gameObject.SetActive(idPageHTP == 0);
        buttonPrev_mobile.GetComponent<Button>().interactable = (idPageHTP != 0);
        buttonPrev_mobile.transform.GetChild(1).gameObject.SetActive(idPageHTP == 0);

        buttonNext.GetComponent<Button>().interactable = (idPageHTP != maxPagHTP);
        buttonNext.transform.GetChild(1).gameObject.SetActive(idPageHTP == maxPagHTP);

        buttonNext_desktop.GetComponent<Button>().interactable = (idPageHTP != maxPagHTP);
        buttonNext_desktop.transform.GetChild(1).gameObject.SetActive(idPageHTP == maxPagHTP); 
        buttonNext_mobile.GetComponent<Button>().interactable = (idPageHTP != maxPagHTP);
        buttonNext_mobile.transform.GetChild(1).gameObject.SetActive(idPageHTP == maxPagHTP);
    }

    public void CloseOpenPanel(bool isOpen)
    {
        if (isOpen)
        {
            idPage = -1;
            idPageHTP = -1;

            PageNavigationToggle(true);
            PageNavigation(true);

            gameObject.SetActive(true);
            PlayerController.panelActive = true;
        }
        else
        {
            gameObject.SetActive(false);
            PlayerController.panelActive = false;
        }
    }

    public void DeviceTypeChanger(bool isDesktop)
    {
        if (isDesktop) idDevice = 0;
        else idDevice = 1;

        for (int j = 0; j < pagesMain_type.Length; j++)
        {
            for (int i = 0; i < pagesMain_type[idPage].transform.childCount; i++)
            {
                if (i == idDevice)
                {
                    pagesMain_type[j].transform.GetChild(idDevice).gameObject.SetActive(true);
                    navButton_Devicetype[idDevice].transform.GetChild(1).gameObject.SetActive(true);
                }
                else
                {
                    pagesMain_type[j].transform.GetChild(i).gameObject.SetActive(false);
                    navButton_Devicetype[i].transform.GetChild(1).gameObject.SetActive(false);
                }
            }
        }
    }
}
