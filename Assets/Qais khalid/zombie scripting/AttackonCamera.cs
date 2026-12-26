using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AttackonCamera : MonoBehaviour {


	public Transform Target;

	private GameObject Zombie;

	private NavMeshAgent agr;
	public AudioSource sound_scream;
	float TargetDistance;
	// Use this for initialization
	void Start () {

		Zombie = transform.Find ("Zombie").gameObject;
		Zombie.transform.Find ("Zombie").GetComponent <Animator>().Play ("Zombie Idle");
		agr = gameObject.GetComponent <NavMeshAgent> ();
	}
	private string   behavior="SeeTarget";
	// Update is called once per frame
	void Update () {

		if(Target)
		TargetDistance = Vector3.Distance(Target.transform.position, transform.position);

		switch(behavior)
		{
		case "default":
			break;
		case "SeeTarget":





			//Debug.Log ("TargetDistance  =   " + TargetDistance);



			if (TargetDistance <= 4.5f) {


				Zombie.transform.Find ("Zombie").GetComponent <Animator>().Play ("Scream");
				sound_scream.Play ();
				Invoke ("attacktoplayer",2f);
				//attacktoplayer()

				agr.destination = Target.position;

				behavior = "default";

				gameObject.GetComponent<NavMeshAgent> ().enabled=false;
			}


			break;


		}
		
	}


	private void attacktoplayer()
	{
		sound_scream.Stop ();

//			Zombie.transform.FindChild ("Zombie").gameObject.GetComponent<Animator> ().Play ("Run");
//
//			Zombie.GetComponent <NavMeshAgent> ().enabled = true;
//			Zombie.GetComponent<AudioSource> ().enabled = true;
//			Zombie.GetComponent <AI> ().enabled = true;
//			Zombie.GetComponent<NPCAttack> ().enabled = true;
//			Zombie.GetComponent <CharacterDamage> ().enabled = true;


		Destroy (gameObject);


	}
}
