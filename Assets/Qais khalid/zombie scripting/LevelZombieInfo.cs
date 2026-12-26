using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelZombieInfo : MonoBehaviour {



	public GameObject End_Zombie;
	private bool is_last_zombie_instantiate=false;
	// Use this for initialization






	public  GameObject[] GOLevel;
	[HideInInspector]
	public  GameObject   FlyCamera;

	[HideInInspector]
	public  GameObject   Otherobject;

	[HideInInspector]
	public  GameObject   playerPosition;


	public SmoothMouseLook playerRotation;

	Vector3 playerrotation;
	private GameObject ObLevel;
	public int levelno;
	// Use this for initialization
	void Start () {

		PlayerPref.Total_Enemy_Instantitale = 0;
		is_last_zombie_instantiate=false;

		PlayerPref.isSkipCamera = false;



	}



	void Awake()
	{


	    levelno = PlayerPref.LevelNo;
		if (PlayerPref.IsReplayGame == false) {

			ObLevel = Instantiate (GOLevel [levelno - 1]);


			FlyCamera = ObLevel.transform.Find ("FlyingCamera").gameObject;
			Otherobject = ObLevel.transform.Find ("otherobject").gameObject;
			End_Zombie = ObLevel.transform.Find ("FinalZombie").gameObject;
			playerPosition=ObLevel.transform.Find ("PlayerPosition").gameObject;
			GameObject.Find ("FPS Player").transform.position=playerPosition.transform.position;
			GameObject.Find ("FPS Camera").GetComponent <SmoothMouseLook> ().setrotation (playerPosition.GetComponent <PlayerAngle> ().PlayerLookRation.y);
			playerRotation.minimumX = playerPosition.GetComponent <PlayerAngle> ().minimumX;
			playerRotation.maximumX = playerPosition.GetComponent <PlayerAngle> ().maximumX;
			Invoke ("Delaysmall",0.5f);
		}
	}

	private void Delaysmall()
	{

	}



	// Update is called once per frame
	void Update () {

		//Debug.Log ("is_last zombie instantiate   = "+is_last_zombie_instantiate);
		if (is_last_zombie_instantiate == false) {




			if (PlayerPref.KillEnemy + 1 >= PlayerPref.TotalEnemy)
			if (End_Zombie) {
				End_Zombie.SetActive (true);
				is_last_zombie_instantiate = true;
			}
		}
	
	}



	public GameObject menu;
	public GameObject fire;
	public void SetEnvironment()
	{
		menu.SetActive (true);
		fire.SetActive (true);
	}


	public void startinfo()
	{

		ObLevel=Instantiate (GOLevel[levelno-1]);
		FlyCamera=ObLevel.transform.Find ("FlyingCamera").gameObject;
		Otherobject=ObLevel.transform.Find ("otherobject").gameObject;
		End_Zombie = ObLevel.transform.Find ("FinalZombie").gameObject;
		playerPosition=ObLevel.transform.Find ("PlayerPosition").gameObject;
		GameObject.Find ("FPS Player").transform.position=playerPosition.transform.position;
		GameObject.Find ("FPS Camera").GetComponent <SmoothMouseLook> ().setrotation (playerPosition.GetComponent <PlayerAngle> ().PlayerLookRation.y);
		playerRotation.minimumX = playerPosition.GetComponent <PlayerAngle> ().minimumX;
		playerRotation.maximumX = playerPosition.GetComponent <PlayerAngle> ().maximumX;
		Otherobject.SetActive (true);
		FlyCamera.SetActive (true);
	}


	public void skipFlyCamera()
	{
		FlyCamera.transform.Find ("Camera").GetComponent <FlythroughCameraController>().delay ();
		Otherobject.GetComponent <Skip>().SkipF ();
		PlayerPref.isSkipCamera = true;


	}
}
