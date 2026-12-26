using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Info : MonoBehaviour {

	public Canvas m_Canvas;
	public GAui title;
	public GAui skip;
	public AudioSource music;
	public GameObject Missioninfosimple;
	// Use this for initialization
	void Start () {


		GSui.Instance.SetGraphicRaycasterEnable(m_Canvas, true);
	}

	void Awake ()
	{
		

		if(enabled)
		{
			// Set GSui.Instance.m_AutoAnimation to false in Awake() will let you control all GUI Animator elements in the scene via scripts.
			GSui.Instance.m_AutoAnimation = false;
		}
	}
	public int skiptime=20;
	public void newsd()
	{




		Invoke ("startotherinfo", skiptime);
		music.Play ();
		title.MoveIn(GSui.eGUIMove.SelfAndChildren);
		skip.MoveIn(GSui.eGUIMove.Self);

		Destroy (gameObject,skiptime+1);


	}

	public void startotherinfo()
	{
		
		Missioninfosimple.SetActive (true);
	}


	public void skipinfo()
	{
		CancelInvoke ("startotherinfo");
	}
}
