using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EPower : MonoBehaviour {


	private GameObject enemy;
	public int health;
	// Use this for initialization
	void Start () {
		health=(int)enemy.GetComponent<CharacterDamage> ().hitPoints;

		health = 100;
	}
	
	// Update is called once per frame
	void Update () {
		
	}
}
