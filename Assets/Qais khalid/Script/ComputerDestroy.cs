using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ComputerDestroy : MonoBehaviour {


	private bool Firecomplete=false;
	public GameObject lcd;
	public GameObject MiniMap;
	public bl_MiniMapItem MMIcon;
	public void FireAtComputer()
	{

		if (Firecomplete)
			return;

		PlayerPref.ExtraTask_achivement++;

		if (GameObject.Find ("GP_Manager").GetComponent<GP_animation> ())
			GameObject.Find ("GP_Manager").GetComponent<GP_animation> ().ExtraTaskCompleteShow ( "Target Destroy  " + PlayerPref.ExtraTask_achivement + "/" + PlayerPref.TotalExtraTask);


		if (GameObject.Find ("GP_Manager").GetComponent<GP_manager> ())
			GameObject.Find ("GP_Manager").GetComponent<GP_manager> ().CheckMissionCompleteCondition ();

		iTween.ValueTo (gameObject, iTween.Hash ("from",2,"to",1,"time",1,"onupdate","UpdateMonitor","oncomplete","offlcd"));


		if(PlayerPref.is_apply_chang){
			MMIcon.HideItem ();
			MMIcon.DestroyItem(true);
			Destroy (MMIcon.gameObject,1);
		}
		Firecomplete = true;
	}


	private void UpdateMonitor(float t)
	{

		if (lcd.GetComponent<Renderer> ().enabled)
			lcd.GetComponent<Renderer> ().enabled = false;
		else
			lcd.GetComponent<Renderer> ().enabled = true;

	}
	public void offlcd()
	{
		lcd.GetComponent<Renderer> ().enabled = false;
	}
}
