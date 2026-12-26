using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDeath : MonoBehaviour {

	// Use this for initialization

	private Animator anim;

	void Start () {

		anim = gameObject.GetComponent<Animator> ();
		if (Random.Range (0, 1000) % 2 == 1)
			anim.Play ("Die forward");
		else
			anim.Play ("Die backwards");
	}

	private void stopanimation()
	{
		anim.enabled = false;
	}


	void Awake()
	{

	}
}
