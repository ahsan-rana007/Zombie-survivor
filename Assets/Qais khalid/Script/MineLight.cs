using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MineLight : MonoBehaviour {

	private Renderer rend;
	// Use this for initialization
	private  Transform Target;
	private ExtraItemADs Ob_GPmanaer=null;
	void Start () {
		rend = gameObject.GetComponent<Renderer>().GetComponent<Renderer>();

		//Debug.Log ("pack id   =   "+Application.bundleIdentifier);

		increasingPower ();
		if(GameObject.Find ("FPS Player"))
			Target = GameObject.Find ("FPS Player").transform;


		if(PlayerPref.is_apply_chang)
			Ob_GPmanaer = GameObject.Find ("GP_Manager").GetComponent<ExtraItemADs>();
	}
	float playerDistance;
	// Update is called once per frame
	void colorUpdate (float t) {
		rend.material.SetFloat("_InnerColorPower", t);
	}


	void increasingPower()
	{
		iTween.ValueTo(gameObject,iTween.Hash("from",0.25f,"to",1f,"time",0.35f,"eassetype",iTween.EaseType.easeInOutCubic,"onupdate","colorUpdate","oncomplete","decreasingPower"));	
	}

	void decreasingPower()
	{
		iTween.ValueTo(gameObject,iTween.Hash("from",1f,"to",0.25f,"time",0.35f,"eassetype",iTween.EaseType.easeInOutCubic,"onupdate","colorUpdate","oncomplete","increasingPower"));	
	}


	void Update()
	{
		playerDistance = Vector3.Distance(Target.transform.position, transform.position);


		if (PlayerPref.isMinesTextShow == false) {

			if (playerDistance <= 9) {



				if (Ob_GPmanaer != null)
					Ob_GPmanaer.MinesNearby_in ();

				PlayerPref.isMinesTextShow = true;
			}
		}

	}

}
