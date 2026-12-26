using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EvilLaughing3level : MonoBehaviour {



	public AudioSource asEvilLaughing;
	public AudioSource asIWillKillYou;
	public AudioSource asAttack;

	private string   behavior="SeeTarget";
	float TargetDistance;
	public Transform Target;
	public GameObject AllZombie;
	// Use this for initialization
	void Start () {



		StartCoroutine (PlayAudioSound (asEvilLaughing,4));
		//asEvilLaughing.Play ();
		//Invoke ("PlayAudioSound",10);

		StartCoroutine (PlayAudioSound (asIWillKillYou,10));
	}
	
	// Update is called once per frame
	void Update () {
		if(Target)
			TargetDistance = Vector3.Distance(Target.transform.position, transform.position);

		switch(behavior)
		{
		case "default":
			break;
		case "SeeTarget":





	



			if (TargetDistance <= 6f) {


				gameObject.GetComponent <Animator>().Play ("attack");
				asAttack.Play ();
				Invoke ("Shakecamera",1f);
			
				          
				   
				Destroy (AllZombie,10);
				behavior = "default";


			}


			break;


		}
	}
	private void Shakecamera()
	{
		iTween.PunchRotation (Target.gameObject, iTween.Hash ("x", 100, "time", 1.5));
		//iTween.PunchRotation (Car_tyre, iTween.Hash ("x", 20, "time", 1.5));
	}




	IEnumerator PlayAudioSound(AudioSource file,float delay)
	{
		yield return new WaitForSeconds (delay);

		file.Play ();
	}


	public void KillAllZombie()
	{
		asEvilLaughing.Stop ();
		asIWillKillYou.Stop ();
		asAttack.Stop ();
		Destroy (AllZombie);
	}

}
