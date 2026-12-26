using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovePointout : MonoBehaviour {



	private float from_value;
	private float to_value;
	// Use this for initialization
	void Start () {



		//Debug.Log (gameObject.GetComponent<RectTransform>().rect.position.y);

		uptodown ();
	}



	private void updatefunction(float t)
	{
		
		Vector3 temp = transform.position;
		temp.y =t;
		transform.position = temp;

	}

	private void uptodown()
	{
		from_value = gameObject.transform.position.y;
		to_value = gameObject.transform.position.y-5;
		iTween.ValueTo (gameObject, iTween.Hash ("from",from_value,"to",to_value,"time",0.25f,"onupdate","updatefunction","oncomplete","downtoup"));
	}

	private void downtoup()
	{
		from_value = gameObject.transform.position.y;
		to_value = gameObject.transform.position.y+5;
		iTween.ValueTo (gameObject, iTween.Hash ("from",from_value,"to",to_value,"time",0.25f,"onupdate","updatefunction","oncomplete","uptodown"));
	}
}
