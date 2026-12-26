using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieController : MonoBehaviour {

	public string animationName;
	private Animator anim;
	// Use this for initialization
	void Start () {
		anim = gameObject.GetComponent <Animator> ();
		anim.Play (animationName);
	}
	
	// Update is called once per frame
	void Update () {
		
	}
}
