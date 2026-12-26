using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuS : MonoBehaviour {

	public AudioSource AS_DogIdle;
	public AudioSource AS_DogBarking;
	public AudioSource AS_ZombieAttack_1;
	public AudioSource AS_ZombieAttack_2;
	public AudioSource AS_ZombieScream;
	public AudioSource AS_Hitoncar;

	public Animator D_animtor1;
	public Animator D_animtor2;
	public Animator Zombie_hurt;


	public Animator Zombie_Main;
	public GameObject Car;
	//public GameObject Car_tyre;
	public float tempTime;
	// Use this for initialization
	void Start () {
		StartDReaction ();


		Invoke ("Scream",12);
		Invoke ("ZombieIdle",4);
	}
	
	// Update is called once per frame
	void Update () {
		
	}



	private void StartDReaction()
	{


		D_animtor1.Play ("attack");
		D_animtor2.Play ("Idle_1");
		Zombie_hurt.Play ("hurt");

	
		AS_DogIdle.Play ();
		Invoke ("BarkingDog",6);

	}


	private void BarkingDog()
	{
		
		D_animtor1.Play ("Barking");
		D_animtor2.Play ("Barking");
		Zombie_hurt.Play ("idle");


	
		AS_DogBarking.Play ();
	
		Invoke ("IdleStart",tempTime);


		Invoke ("ZombieIdle",2);

	}


	private void IdleStart()
	{

		AS_DogBarking.Stop ();
		D_animtor1.Play ("Idlle2");
		D_animtor2.Play ("Idle2");

		if (Random.Range (0, 200) % 2 == 0)
			Invoke ("BarkingDog", 25);
		else
			Invoke ("StartDReaction", 25);

		Invoke ("ZombieIdle",12);

		Invoke ("ZombieIdle",20);
	}




	private void ZombieIdle()
	{


		if (Random.Range (0, 100) % 4 == 0) {

			Zombie_Main.Play ("attackoncar2");
			Invoke ("ZombieAttack2",0.5f);
			Invoke ("Shakecar",1.5f);
			Invoke ("hitoncar",1.5f);



		} else {


			Zombie_Main.Play ("attackoncar1");
			Invoke ("ZombieAttack1",0.5f);
			Invoke ("Shakecar",1.5f);
			Invoke ("hitoncar",1.5f);
		}





	}

	private void ZombieAttack1()
	{
		
		AS_ZombieAttack_1.Play ();
	}

	private void ZombieAttack2()
	{

		AS_ZombieAttack_2.Play ();
	}


	private void Shakecar()
	{
		iTween.PunchRotation (Car, iTween.Hash ("x", 20, "time", 2));
		//iTween.PunchRotation (Car_tyre, iTween.Hash ("x", 20, "time", 1.5));
	}



	private void Scream()
	{
		Zombie_Main.Play ("Scream");
		AS_ZombieAttack_1.Play ();

		Invoke ("ZombieIdle",Random.Range (2,5));
	}


	public void soundon()
	{
		

		if (PlayerPrefs.GetInt ("sound") == 1) {
			AS_DogBarking.volume = 1;
			AS_DogIdle.volume = 1;
			AS_ZombieAttack_1.volume = 1;
			AS_ZombieAttack_2.volume = 1;
			AS_ZombieScream.volume = 1;
			AS_Hitoncar.volume = 1;
		}

	}

	public void soundoff()
	{
		


		AS_DogBarking.volume = 0;
		AS_DogIdle.volume = 0;
		AS_ZombieAttack_1.volume = 0;
		AS_ZombieAttack_2.volume = 0;
		AS_ZombieScream.volume = 0;
		AS_Hitoncar.volume = 0;

	}


	private void hitoncar()
	{
		AS_Hitoncar.Play ();
	}

}
