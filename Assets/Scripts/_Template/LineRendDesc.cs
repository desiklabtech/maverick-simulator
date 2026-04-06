using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineRendDesc : MonoBehaviour {

	LineRenderer LR;
	public GameObject LinerendTujuan;
	// Use this for initialization
	void Start () {
		LR = gameObject.GetComponent<LineRenderer> ();
	}
	
	// Update is called once per frame
	void Update () {
		LR.SetPosition (0, gameObject.transform.position);
		LR.SetPosition (1, LinerendTujuan.transform.position);
	}
}
