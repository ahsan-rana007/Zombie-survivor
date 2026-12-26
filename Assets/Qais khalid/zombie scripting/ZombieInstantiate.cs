using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieInstantiate : MonoBehaviour {


	public Transform[] Point;

	public GameObject[] Zombie;
	public GameObject Target;
	public float timeinstantiate=3.0f;
	int temp=0;
	// Use this for initialization
	void Start () {
		temp = 0;
		InvokeRepeating ("inszombie",0.1f,timeinstantiate);
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	private void inszombie()
	{
		temp++;
		if (temp >= Point.Length)
			temp = 0;
		
			

		GameObject zombie =Instantiate (Zombie[Random.Range (0,Zombie.Length)],Point[temp].transform.position,Point[temp].transform.rotation);

		//GameObject zombie=Instantiate (Zombie[Random.Range (0,Zombie.Length)]);
		//zombie.transform.position = Point [temp].transform.position;
		zombie.GetComponent <AI_For_Zombie> ().Target = Target;
		zombie.name = "Enemy";
	}


}
