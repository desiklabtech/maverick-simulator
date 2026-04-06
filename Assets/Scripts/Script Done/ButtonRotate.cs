using UnityEngine;
using System.Collections;
using UnityEngine.UI;

[RequireComponent(typeof(Animator))]
public class ButtonRotate : MonoBehaviour {
	Animator butRot;
	// Use this for initialization
	void Start () {
		#region load anim Controller
		gameObject.GetComponent<Animator> ().runtimeAnimatorController = 
		Resources.Load("butRot") as RuntimeAnimatorController;
		#endregion
		butRot = gameObject.GetComponent<Animator> ();
		butRot.enabled = false;
	}
	public void butRotPlayHover(bool help){
		if (!help) {
			help = true;
			butRot.enabled = true;
			butRot.SetFloat ("speed", -2);
			butRot.Play ("butRot_controller", 0, 1);
		} else {
			help = false;
			butRot.SetFloat ("speed", 2f);
			butRot.Play ("butRot_controller", 0, 0);
		}
	}
}
