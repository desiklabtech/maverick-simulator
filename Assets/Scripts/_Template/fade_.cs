using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class fade_ : MonoBehaviour {
	public enum pilih {Image, TextMeshProUGUI }
	public pilih choose;
	Image img;
	TextMeshProUGUI teks;
	public float duration=0.1f;
	public bool isPlay;
	public bool kedip2;
	public float waktu;
	// Use this for initialization
	void Start () {
		img = GetComponent<Image> ();
		teks = GetComponent<TextMeshProUGUI> ();
	}
	
	// Update is called once per frame
	void Update () {
        if (kedip2)
        {
            waktu += Time.deltaTime;
        }
        if (waktu >= 0.5f)
        {
            isPlay = true;
        }
        if (waktu >= 1f)
        {
            isPlay = false;
            waktu = 0;
        }
        if(!kedip2 && waktu > 0)//tambahan buat FA
        {
            waktu = 0;
            isPlay = false;
        }

        if (isPlay) {
			if (choose == pilih.Image) {
				fadeout (0);
			} else if (choose == pilih.TextMeshProUGUI) {
				fadeout (1);
			}
		} else {
			if (choose == pilih.Image) {
				fadein (0);
			} else if (choose == pilih.TextMeshProUGUI) {
				fadein (1);
			}
		}
	}
	void fadein(int choose){
		if (choose == 0) {
			img.CrossFadeAlpha (1, duration, false);
		} else if (choose == 1) {
			teks.CrossFadeAlpha (1, duration, false);
		}
	}
	void fadeout(int choose){
		if (choose == 0) {
			img.CrossFadeAlpha (0, duration, false);
		} else if (choose == 1) {
			teks.CrossFadeAlpha (0, duration, false);
		}

	}
}
