using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class CarMovement : MonoBehaviour {


	public Transform P1;
	public Transform P2;
	private NavMeshAgent agr;

	public GameObject Fire;

	public GameObject[] Zombie; 
	public AudioSource sound_CarCrash;
	public AudioSource sound_engine;
	public AudioSource sound_Monster;








	float TargetDistance;

	// Use this for initialization
	void Start () {


//		sound_CarCrash=GameObject.Find ("CarCrash").GetComponent <AudioSource>();
//		sound_engine=GameObject.Find ("engineesound").GetComponent <AudioSource>();
//		sound_Monster=GameObject.Find ("GiantMonster").GetComponent <AudioSource>();

		agr = gameObject.GetComponent <NavMeshAgent> ();
	
		agr.destination = P1.position;
		for (int i = 0; i < Zombie.Length; i++) {

			Zombie [i].transform.Find ("Zombie").gameObject.GetComponent<Animator> ().Play ("carattack");

		}

		behavior="FirstTarget";

		Invoke ("Delaysound",0.5f);





		if (PlayerPrefs.GetInt ("sound") == 0) {
			gameObject.GetComponent <AudioSource>().volume=1;
		}
	}

	private string   behavior="default";
	private bool IsReachAtTarget = false;
	// Update is called once per frame

	public void Delaysound()
	{
		sound_engine.Play ();
		//sound_Monster.Play ();
		sound_Monster.volume=0.5f;
		sound_engine.volume = 0.5f;
	}

	void Update () {
		//








		switch(behavior)
		{
		case "default":
			break;
		case "FirstTarget":

			TargetDistance = Vector3.Distance(P1.transform.position, transform.position);


		
			if (TargetDistance <= 0.5f) {
				agr.destination = P2.position;
				behavior = "SecondTarget";
				sound_CarCrash.Play ();
				sound_engine.Stop ();
				sound_Monster.Stop ();

			}

		

			break;
		case "SecondTarget":




			TargetDistance = Vector3.Distance(P2.transform.position, transform.position);



			if(IsReachAtTarget==false)
			if (TargetDistance <= 1f) {


				Invoke ("attacktoplayer",2f);

				agr.destination = P2.position;
				IsReachAtTarget = true;
				behavior = "default";

				gameObject.GetComponent<NavMeshAgent> ().enabled=false;
				gameObject.GetComponent <NavMeshObstacle> ().enabled = true;

				if (Fire)
					Fire.SetActive (true);
			}


			break;


		}


	}


	private void attacktoplayer()
	{
		for (int i = 0; i < Zombie.Length; i++) {

//			Zombie [i].transform.FindChild ("Zombie").gameObject.GetComponent<Animator> ().Play ("Run");
//
//			Zombie [i].GetComponent <NavMeshAgent> ().enabled = true;
//			Zombie [i].GetComponent<AudioSource> ().enabled = true;
//			Zombie [i].GetComponent <AI> ().enabled = true;
//			Zombie [i].GetComponent<NPCAttack> ().enabled = true;
//			Zombie [i].GetComponent <CharacterDamage> ().enabled = true;


			Destroy (Zombie[i]);

		}
	}
}
