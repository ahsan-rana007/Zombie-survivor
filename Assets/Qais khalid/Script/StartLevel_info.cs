using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartLevel_info : MonoBehaviour {



	public GameObject Level_One_info;
	public GameObject other_level_info;
	public GameObject SkipButton;
	// Use this for initialization
	void Start () {


		//Debug.Log ("mission no = "+PlayerPref.MissionNo+"  come from menu "+PlayerPref.IsComeFromMenu);
		if (PlayerPref.IsComeFromMenu == true) {
			if (PlayerPref.MissionNo == 200) {
				Level_One_info.SetActive (true);
				Invoke ("leveloneinfo", 0.05f);
			} else {
				other_level_info.SetActive (true);
			}

		} else {

			gameObject.GetComponent<GP_animation> ().TargetTaskTextShow ();


			SkipButton.SetActive (true);

//			if (FlyingCamera) {
//				FlyingCamera.SetActive (true);
//
//
//				if (FirstLevel_car)
//					FirstLevel_car.SetActive (true);
//			}

		
			//if(GameObject.Find ("GP_Manager").GetComponent <LevelZombieInfo>().FlyCamera)
			GameObject.Find ("GP_Manager").GetComponent <LevelZombieInfo>().startinfo ();
			//if(GameObject.Find ("GP_Manager").GetComponent <LevelZombieInfo>().Otherobject)
			//	GameObject.Find ("GP_Manager").GetComponent <LevelZombieInfo> ().Otherobject.SetActive (true);


		}




		PlayerPref.IsComeFromMenu = false;
		
	}

	void leveloneinfo()
	{
		Level_One_info.GetComponent<Info> ().newsd ();
	}
}
