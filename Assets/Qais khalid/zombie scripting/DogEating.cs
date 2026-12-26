using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;


public class DogEating : MonoBehaviour {


	public AudioSource Dog_eatingSound;
	public AudioSource Dog_Barking;
	public AudioSource Dog_Bite;
	public float timestop=1.0f;
	public NavMeshAgent agr;
	public Transform Target;
	public GameObject OtherDog;
	public GameObject FlyingCAmera;
	// Use this for initialization
	void Start () {
		Dog_eatingSound.Play ();
		Invoke ("stopsound",timestop);
		agr = gameObject.GetComponent <NavMeshAgent> ();
		OtherDog.SetActive (true);
	}


	private void stopsound()
	{

		Dog_eatingSound.Stop ();
		Dog_Barking.Play ();
		Invoke ("Attackoncamera",2.5f);
	}


	private void Attackoncamera()
	{
		agr.SetDestination (Target.transform.position);
		Invoke ("dogbite",1.0f);
		//Invoke ("dogbite",2.5f);
		Invoke ("finalstep",1.5f);
	}


	private void dogbite()
	{
		Dog_Bite.Play ();
		Dog_Barking.Stop ();
	}

	private void finalstep()
	{
		if(FlyingCAmera)
		if(FlyingCAmera.GetComponent <FlythroughCameraController>())
		FlyingCAmera.GetComponent <FlythroughCameraController>().delay ();
		Destroy (gameObject);
	}
	// Update is called once per frame

}
