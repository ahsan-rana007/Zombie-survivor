using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyObject : MonoBehaviour {


	public float time=20;
	public GameObject cityizon;
	// Use this for initialization
	void Start () {
		Destroy (gameObject,time);

		if (cityizon)
			cityizon.SetActive (true);
	}
	

}
