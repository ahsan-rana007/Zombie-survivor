using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartAnimaiotn : MonoBehaviour {

	private Animator anim;
	public string anim_name;
	public GameObject Gun=null;
	// Use this for initialization
	void Start () {

		anim = gameObject.GetComponent<Animator>();
		anim.Play (anim_name);

		if (Gun!=null) {
			Gun.SetActive (false);
			Invoke ("gunshow",32);
		}
	}


	void gunshow()
	{
		Gun.SetActive (true);
	}
}
