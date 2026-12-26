//GrenadeObject.cs by Azuline Studios© All Rights Reserved
//Detonates grenade after fuse timer has elapsed.
using UnityEngine;
using System.Collections;

public class GrenadeObject : MonoBehaviour {
	
	[HideInInspector]
	public float fuseTimeAmt;
	private float startTime;
	private ExplosiveObject ExplosiveObjectComponent;
	private WeaponBehavior WeaponBehaviorComponent;

	void Start(){
		//PlayerPref.LevelNo = 4;
		ExplosiveObjectComponent = GetComponent<ExplosiveObject>();
	}

	void OnEnable(){
		startTime = Time.time;
		if (PlayerPref.LevelNo == 4 || PlayerPref.LevelNo == 5)
			gameObject.GetComponent <Rigidbody> ().mass = 0.3f;
		else
			gameObject.GetComponent <Rigidbody> ().mass = 0.6f;
			
	}

	void Update () {
		if(startTime + fuseTimeAmt < Time.time){
			ExplosiveObjectComponent.ApplyDamage(ExplosiveObjectComponent.hitPoints + 1.0f);//detonate grenade
		}
	}
}
