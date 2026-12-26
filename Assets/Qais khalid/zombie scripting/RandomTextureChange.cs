using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomTextureChange : MonoBehaviour {


	public Material[] Matr;
	// Use this for initialization
	void Start () {

		gameObject.GetComponent <Renderer>().material=Matr[Random.Range (0,Matr.Length)];

	}
	
	// Update is called once per frame
	void Update () {
		
	}
}
