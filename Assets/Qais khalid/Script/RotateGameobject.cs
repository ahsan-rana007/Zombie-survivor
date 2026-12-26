using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateGameobject : MonoBehaviour {


	public int speed=10;
	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {


		transform.Rotate (0,Time.deltaTime*speed,0,Space.World);
	}
}
