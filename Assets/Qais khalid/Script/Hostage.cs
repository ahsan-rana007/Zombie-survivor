using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Hostage : MonoBehaviour {

	NavMeshAgent agent;
	private string   behavior="default";
	public Transform Target;
	public Transform Player;
	private Animator anim;
	private bool isDead = false;

	private GP_manager Ob_GPmanaer=null;
	// Use this for initialization
	void Start () {

		agent = GetComponent<NavMeshAgent>();
		anim = GetComponent<Animator> ();

		if(PlayerPref.is_apply_chang)
			Ob_GPmanaer = GameObject.Find ("GP_Manager").GetComponent<GP_manager>();



		anim.SetLayerWeight (1,1f);
	}
	float playerDistance;
	float TargetDistance;
	// Update is called once per frame
	void Update () {
		if (isDead)
			return;



		playerDistance = Vector3.Distance(Player.transform.position, transform.position);
		TargetDistance = Vector3.Distance(Target.transform.position, transform.position);



		if (TargetDistance <= 1f) {
			behavior = "ReachToTargetPosition";
		}

		switch(behavior)
		{
		case "default":




			break;
		case "Fredom":
			agent.destination = Target.transform.position;
			//agent.speed = 0.5f;
			if (!anim.GetCurrentAnimatorStateInfo(0).IsName("Run"))
			{
				anim.Play ("Run");
			}

			behavior = "default";

			break;
		case "ReachToTargetPosition":
			
			if (!anim.GetCurrentAnimatorStateInfo(0).IsName("Idle"))
			{
				anim.Play ("Idle");

			}
			behavior = "default";
			agent.Stop ();
			break;


		}

	}



	public int RescueAfterKillEnemies = 2;
	private int KillEnemies=0;
	public void Rescue_hostage()
	{

		Debug.Log ("Rescue Hostage");
		KillEnemies++;
		if (KillEnemies >= RescueAfterKillEnemies) {

			behavior = "Fredom";
		}
	}

	public void Die()
	{

		Debug.Log ("Die Hostage");
		if (isDead)
			return;
		isDead = true;
		agent.Stop ();
		anim.Play ("Death");
		Destroy (gameObject,10);
		Invoke ("ShowWindowGameover",2);
	}


	public void ShowWindowGameover()
	{
		if (Ob_GPmanaer != null)
			Ob_GPmanaer.GameOver ();
	}
}
