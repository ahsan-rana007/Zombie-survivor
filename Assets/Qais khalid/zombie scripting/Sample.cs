using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sample : MonoBehaviour {


	private AI_For_Zombie ai;
	// Use this for initialization
	void Start () {
		ai = transform.root.GetComponent <AI_For_Zombie> ();
	}
	
	// Update is called once per frame
	void Update () {
		
	}


	public void applyDamage(float demageamount)
	{
		ai.ApplyDemange (demageamount);
	}
}
