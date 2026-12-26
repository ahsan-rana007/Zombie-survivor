using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AI_For_Zombie : MonoBehaviour {





	public GameObject Target;
	private NavMeshAgent nav;
	private Animator anim;

	public float Zombie_power=100;
	private bool Is_zombie_kill = false;
	private FPSPlayer fpsplayer;




	public AudioClip acHurt;
	public AudioClip acDeath;

	// Use this for initialization
	void Start () {
		nav = gameObject.GetComponent <NavMeshAgent> ();
		nav.destination = Target.transform.position;
		anim = gameObject.GetComponent <Animator> ();

		if(anim)
			Debug.Log ("anim   ==   play  ");

		fpsplayer = GameObject.Find ("FPS Player").GetComponent <FPSPlayer> ();
		//Hit ();
	}
	private string   behavior="SeeTarget";
	float TargetDistance;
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



			if (TargetDistance <= 2f) {


			
			


				Debug.Log ("behavior   = rrrrrr  ");
				behavior = "default";
				Hit ();

				Destroy (gameObject,1);

			}


			break;


		}
	}



	private bool is_play_hurtsound=false;


	public void  ApplyDemange(float demage)
	{


		if (Is_zombie_kill)
			return;
		Zombie_power = Zombie_power - demage;


		if (Zombie_power > 0) {

			anim.Play ("hit");
			if (gameObject.GetComponent <AudioSource> ()  && PlayerPref.IsSoundOn) {

				if (is_play_hurtsound == false) {
					gameObject.GetComponent <AudioSource> ().clip = acHurt;
					gameObject.GetComponent <AudioSource> ().Play ();
					is_play_hurtsound = true;
				}


			}
		} else {
			PlayerPref.KillEnemy += 1;
			if (GameObject.Find ("GP_Manager").GetComponent <GP_manager> ())
				GameObject.Find ("GP_Manager").GetComponent <GP_manager> ().KillEnemy ();
			if(Random.Range (0,100)%2==0)
				anim.Play ("death1");
			else
				anim.Play ("death2");
			
			if (gameObject.GetComponent <AudioSource> ()  && PlayerPref.IsSoundOn) {

				if (acDeath) {
					gameObject.GetComponent <AudioSource> ().clip = acDeath;
					gameObject.GetComponent <AudioSource> ().Play ();
				}
			}
			Is_zombie_kill = true;
			gameObject.GetComponent <CapsuleCollider>().enabled=false;
			Destroy (gameObject,3);
			nav.Stop ();


		}



	}




	public void Hit()
	{
		fpsplayer.ApplyDamage(10.0f, null,true);
	}
}
