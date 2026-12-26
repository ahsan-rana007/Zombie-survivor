using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Typewriter : MonoBehaviour {

	// Use this for initialization
	void Start () {
		if(doStart)
		StartTyping ();
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	string textToWrite;
	public float letterDelay = 0.02f;
	int detailsTypingIndex = 0;
	public Text MissionDetailsTextField;
	public bool doSkip=false;
	public AudioSource ads;
	public bool doStart = false;
	public Typewriter nextTypewriter=null;
	public GameObject info;
	public AllMissionInfo ObAllmissoninfo;

	public bool IsName;
	public bool IsDate;
	public bool IsLocation;
	public bool IsInitialize;

//	public GameObject FlyingCamera=null;
//	public GameObject FirstLevel_car;

	public void StartTyping () {

		ads.Play();

		if(IsName)
			textToWrite ="Mission: "+ ObAllmissoninfo.MissionName[PlayerPref.MissionNo-1];
		else if(IsDate)
			textToWrite = "Date: "+ObAllmissoninfo.MissionDate[PlayerPref.MissionNo-1];
		else if(IsLocation)
			textToWrite ="Location: "+ ObAllmissoninfo.MissionLocation[PlayerPref.MissionNo-1];
		else if(IsInitialize)
			textToWrite ="Initializing Mission Sequence...";
		
		MissionDetailsTextField.text = "";
		StartCoroutine (typeText());
	}
	int a;
	IEnumerator typeText () {
		//iTween.ValueTo(a,iTween.Hash(""))

		int abc = 0;
		foreach (char letters in textToWrite.ToCharArray()) {
			if (!doSkip) {
				abc++;
				MissionDetailsTextField.text += letters;
				if (abc >= (textToWrite.Length)) {
					
					ads.Stop ();
					if (nextTypewriter != null)
						nextTypewriter.StartTyping ();
					else {
						Invoke ("delayf", 1);
					}
				}
				yield return new WaitForSeconds (letterDelay);
			} else {

				yield break;
			}
		}
		detailsTypingIndex++;
	}


	public GameObject skipFlayCameraButton;
	public void delayf()
	{


		GameObject gp_manager = null;
		gp_manager = GameObject.Find ("GP_Manager").gameObject;



//		if (FlyingCamera != null) {
//
//			FlyingCamera.SetActive (true);
//
//
//			if (FirstLevel_car)
//			FirstLevel_car.SetActive (true);
//		}

		if (gp_manager != null) {

			PlayerPref.IsReplayGame = false;



			if (skipFlayCameraButton)
				skipFlayCameraButton.SetActive (true);

			gp_manager.GetComponent<GP_animation> ().TargetTaskTextShow ();

			if(gp_manager.GetComponent <LevelZombieInfo>().FlyCamera)
			gp_manager.GetComponent <LevelZombieInfo>().FlyCamera.SetActive (true);
			if (gp_manager.GetComponent <LevelZombieInfo> ().Otherobject) {
				gp_manager.GetComponent <LevelZombieInfo> ().Otherobject.SetActive (true);
			}

		}
		Destroy (info.gameObject);

	}

}
