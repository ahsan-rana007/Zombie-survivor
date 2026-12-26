using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;


public class Helpme : MonoBehaviour {


	public Transform Target;
	private NavMeshAgent agr;

	public AudioSource asFlycamera;
	public AudioSource asPleaseHelpme;


	float TargetDistance;
	private string   behavior="SeeTarget";

	public bool IsFirstPerson = false;
	private Animator anim;

	// Use this for initialization
	void Start () {

		anim = gameObject.GetComponent <Animator> ();
		agr = gameObject.GetComponent <NavMeshAgent> ();
		if (IsFirstPerson) {
			StartCoroutine (PlayAudioSound (asFlycamera, 0.5f));

			StartCoroutine (PlayAudioSound (asPleaseHelpme, 9));
			//StartCoroutine (Playanimation ("Talk",9));
			Invoke ("Talkanimation",9);
		}


		StartCoroutine (Playanimation ("Run",11));
		Invoke ("setDestination",11);
		Destroy (gameObject,30);
	}
	
	IEnumerator PlayAudioSound(AudioSource file,float delay)
	{
		yield return new WaitForSeconds (delay);

		file.Play ();
	}


	public void Talkanimation()
	{
		anim.Play ("Talk");
	}


	IEnumerator Playanimation(string name,float delay)
	{


		yield return new WaitForSeconds (delay);

	
		anim.Play (name);
	}


	void setDestination()
	{
		agr.SetDestination (Target.position);
	}


	void Update () {


		if (PlayerPref.isSkipCamera) {



			if (isSetTarget == false) {

				StartCoroutine (Playanimation ("Run",0));
				Invoke ("setDestination",0);
				CancelInvoke ("Talkanimation");

				isSetTarget = true;
			}
		}




		if(Target)
			TargetDistance = Vector3.Distance(Target.transform.position, transform.position);

		switch(behavior)
		{
		case "default":
			break;
		case "SeeTarget":









			if (TargetDistance <= 6f) {


				gameObject.GetComponent <Animator>().Play ("attack");





				//Destroy (AllZombie,10);
				behavior = "default";


			}


			break;


		}
	}


	private bool isSetTarget=false;
}
