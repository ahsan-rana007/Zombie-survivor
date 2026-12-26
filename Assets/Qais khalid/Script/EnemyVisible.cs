using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyVisible : MonoBehaviour {

	// Use this for initialization
	private Transform Target;
	public GameObject HealthBar;
	void Start () {
		mainCamera = GameObject.Find ("Main Camera").GetComponent<Camera>();
		Target = gameObject.transform;
	}
	private Camera mainCamera;
	private bool isEnemyVisible=true;
	// Update is called once per frame
	float playerDistance;
	void Update () {

		playerDistance = Vector3.Distance(mainCamera.transform.position, transform.position);
		if (HealthBar != null) {

			if (playerDistance<15&& !HealthBar.activeSelf)
				HealthBar.SetActive (true);

			if (playerDistance>=15&& HealthBar.activeSelf)
				HealthBar.SetActive (false);

		}



	}


	private bool I_Can_See(Transform targetPoint) {
		
		Vector3 screenPoint = mainCamera.WorldToViewportPoint(targetPoint.position);
		bool onScreen = screenPoint.z > 0 && screenPoint.x > 0 && screenPoint.x < 1 && screenPoint.y > 0 && screenPoint.y < 1;


		return onScreen;


}


}
