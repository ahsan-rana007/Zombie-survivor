using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Suicide : MonoBehaviour {





	private string   behavior="default";
	public Transform Target;
	private Animator anim;
	public ExplosiveObject exp_obj;
	private bool is_suiciderNearbyShow=false;

	private bool isDead = false;
	void Start () {
		anim = GetComponent<Animator> ();
		//Target.position = Camera.main.transform.position;

		is_suiciderNearbyShow=false;
	}
	float playerDistance;
	// Update is called once per frame
	void Update () {


		if (isDead)
			return;


		//transform.LookAt(new Vector3(Target.position.x, Target.position.y, Target.position.z));


		//transform.rotation = Quaternion.Euler (transform.rotation.eulerAngles.x,0,transform.rotation.eulerAngles.z);


		playerDistance = Vector3.Distance(Target.transform.position, transform.position);



		if (playerDistance < 30) {
			anim.SetLayerWeight (1,0.3f);

			if (is_suiciderNearbyShow == false) {
				is_suiciderNearbyShow = true;
				if (GameObject.Find("GP_Manager").gameObject.GetComponent<ExtraItemADs> ()) {
					GameObject gpmanager;
					gpmanager = GameObject.Find ("GP_Manager");
					gpmanager.gameObject.GetComponent<ExtraItemADs> ().ExtraTextShow_in ();
				
				}
			}

		}

 if (playerDistance <3) {
			Attack ();
			gameObject.SetActive (false);
		}
	}



	public void Attack()
	{
		
		GameObject gpmanager;
		if (GameObject.Find("GP_Manager").gameObject.GetComponent<GP_manager> ()) {

			gpmanager = GameObject.Find ("GP_Manager");
			gpmanager.gameObject.GetComponent<GP_manager> ().Timeover (transform.position);
			isDead = true;
		}
	
	}











}
