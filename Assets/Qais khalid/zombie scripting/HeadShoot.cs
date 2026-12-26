using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeadShoot : MonoBehaviour {

	public void HeadShotf(float demange)
	{
		if (GameObject.Find ("GP_Manager").GetComponent<GP_manager>())
			GameObject.Find ("GP_Manager").GetComponent<GP_manager>().SaveTotalHeadShoot ("HeadShot");

		gameObject.transform.root.GetComponent <AI_For_Zombie>().ApplyDemange (demange);
	}
}
