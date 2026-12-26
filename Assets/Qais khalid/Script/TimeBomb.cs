using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeBomb : MonoBehaviour {


	public TextMesh TxtTimeBump;
	private float RemainingTime=5;
	private float minutes;
	private float seconds;
	private float timer;
	private float temp;
	public AudioSource AsBombDifuse;
	private bool IsDifuseBump=false;
	private Camera mainCamera;

	public GameObject SparkEffect;
	public GameObject TxtDiffuse;

	public TextMesh Bar;
	public AudioSource aSource;
	void Start () {
		timer = 0;


		if(GameObject.Find ("Weapon Camera"))
			mainCamera = GameObject.Find ("Weapon Camera").gameObject.GetComponent<Camera>();

		Target = mainCamera.transform;



		Invoke ("settime",0.05f);
	}

	private void settime()
	{
		RemainingTime = 60 * PlayerPref.DefuseBombTime;
	}
	private float defusetime=6;
	float playerDistance;
	private Transform Target;
	private float vl;
	public bl_MiniMapItem MMIcon;
	// Update is called once per frame
	void Update () {



		if (temp <= 0) {
			TxtTimeBump.text = string.Format ("{0:00}:{1:00}", 0, 0);
			//return;
		}

		if (IsDifuseBump)
			return;

		timer += Time.deltaTime;
		temp =RemainingTime-timer;
		minutes = Mathf.Floor(temp / 60);
		seconds = temp%60;


		TxtTimeBump.text = string.Format("{0:00}:{1:00}", minutes, seconds);
		playerDistance = Vector3.Distance(Target.transform.position, transform.position);

		RaycastHit hit;
		if(mainCamera!=null)
		if (Physics.Raycast (mainCamera.transform.position, mainCamera.transform.forward, out hit, 5)) {







			if (hit.collider.tag == "timeBomb"&&playerDistance<6) {

	
				if (IsStartDufusingBomp == false) {
					IsStartDufusingBomp = true;
					iTween.ValueTo (gameObject, iTween.Hash ("from",defusetime,"to",1,"time",defusetime*0.5f,"onupdate","UpdateDefusingBomb","oncomplete","EndDefusingBomb"));
				}

			} else {


				if (IsStartDufusingBomp) {
					
					iTween.Stop (gameObject);
					IsStartDufusingBomp = false;
				}
			}
		}
			



	}
	private bool IsStartDufusingBomp=false;
	private void StartDefusingBomb()
	{

		IsStartDufusingBomp = true;
	}

	private void EndDefusingBomb()
	{



		PlayerPref.ExtraTask_achivement++;

		if (GameObject.Find ("GP_Manager").GetComponent<GP_animation> ())
			GameObject.Find ("GP_Manager").GetComponent<GP_animation> ().ExtraTaskCompleteShow ( "Diffuse Bomb  " + PlayerPref.ExtraTask_achivement + "/" + PlayerPref.TotalExtraTask);


		if (GameObject.Find ("GP_Manager").GetComponent<GP_manager> ())
			GameObject.Find ("GP_Manager").GetComponent<GP_manager> ().CheckMissionCompleteCondition ();

		if (AsBombDifuse)
			AsBombDifuse.Play ();
		gameObject.GetComponent<AudioSource> ().enabled = false;
		IsDifuseBump = true;
		TxtTimeBump.text = "STOP";
		Bar.text = "";
		SparkEffect.SetActive (true);


		if(PlayerPref.is_apply_chang){
			MMIcon.HideItem ();
			MMIcon.DestroyItem(true);
			Destroy (MMIcon.gameObject,1);
		}

		Invoke ("EndBomb",2f);

	}


	private void EndBomb()
	{
		TxtDiffuse.SetActive (true);
		SparkEffect.SetActive (false);
		TxtTimeBump.text = "";
	}

	private void UpdateDefusingBomb(float t)
	{
		defusetime = t;


		switch ((int)t) {
		case 6:
			Bar.text = "------";
			break;
		case 5:
			Bar.text = "-----";
			break;
		case 4:
			Bar.text = "----";
			break;
		case 3:
			Bar.text = "---";
			break;
		case 2:
			Bar.text = "--";
			break;
		case 1:
			Bar.text = "-";
			break;
		case 0:
			Bar.text = "";
			break;
		}
	}
}
