using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skip : MonoBehaviour {



	public GameObject[] DeleteGameobject;

	public AudioSource[] SkipSound;
	// Use this for initialization
	void Start () {
		
	}


	public void SkipF()
	{

		if (DeleteGameobject.Length > 0) {


			for (int i = 0; i < DeleteGameobject.Length; i++) {

				Destroy (DeleteGameobject[i]);
			}
		}



		if (SkipSound.Length > 0) {



			for (int i = 0; i < SkipSound.Length; i++) {

				SkipSound [i].volume = 0;

			}
		}

	

	}
}
