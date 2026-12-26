using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartAnimaton : MonoBehaviour {


	private Animator anim;
	public string AnimationNamme;
	// Use this for initialization
	void Start () {
		anim = gameObject.GetComponent<Animator>();
		anim.Play (AnimationNamme);
	}
}
