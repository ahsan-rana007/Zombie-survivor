using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GP_animation : MonoBehaviour {



	public Canvas m_Canvas;
	public GAui TargetTask;
	public GAui ExtraTaskComplete;


	public Text TxtTargetTask;
	public Text TxtExtraTaskComple;

	void Awake ()
	{
		TxtTargetTask.text = PlayerPref.MissionTask.ToString();

		if(enabled){
			GSui.Instance.m_AutoAnimation = false;}
	}
	public void TargetTaskTextShow()
	{
		TargetTask.MoveIn(GSui.eGUIMove.Self);

		Invoke ("TargetTaskTextHide",10);
	}


	public void TargetTaskTextHide()
	{
		TargetTask.MoveOut(GSui.eGUIMove.Self);
	}



	public void ExtraTaskCompleteShow(string Task)
	{


		TxtExtraTaskComple.text = Task;
		ExtraTaskComplete.MoveIn(GSui.eGUIMove.Self);
		Invoke ("ExtraTaskCompleteHide",10);
	}


	public void ExtraTaskCompleteHide()
	{
		ExtraTaskComplete.MoveOut(GSui.eGUIMove.Self);
	}
}
