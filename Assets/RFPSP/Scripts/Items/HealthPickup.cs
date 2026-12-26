//HealthPickup.cs by Azuline Studios© All Rights Reserved
//script for health pickup items
using UnityEngine;
using System.Collections;

public class HealthPickup : MonoBehaviour {
	private Transform myTransform;
	private FPSPlayer FPSPlayerComponent;
	
	[Tooltip("Amount of health this pickup should restore on use.")]
	public float healthToAdd = 25.0f;
	[Tooltip("True if this pickup should disappear when used/activated by player.")]
	public bool removeOnUse = true;
	[Tooltip("Sound to play when picking up this item.")]
	public AudioClip pickupSound;
	[Tooltip("Sound to play when health is full and item cannot be used.")]
	public AudioClip fullSound;
	[Tooltip("If not null, this texture used for the pick up crosshair of this item.")]
	public Texture2D healthPickupReticle;
	private GP_manager Ob_GPmanaer=null;
	void Start () {

		if(PlayerPref.is_apply_chang)
			Ob_GPmanaer = GameObject.Find ("GP_Manager").GetComponent<GP_manager>();



		myTransform = transform;//manually set transform for efficiency
		FPSPlayerComponent = Camera.main.transform.GetComponent<CameraControl>().playerObj.GetComponent<FPSPlayer>();
		Physics.IgnoreCollision(myTransform.GetComponent<Collider>(), FPSPlayerComponent.FPSWalkerComponent.capsule, true);
	}
	
	public void PickUpItem (GameObject user){



		FPSPlayerComponent = user.GetComponent<FPSPlayer>();
	
		if (FPSPlayerComponent.hitPoints < FPSPlayerComponent.maximumHitPoints){
			//heal player
			FPSPlayerComponent.HealPlayer(healthToAdd);



			if(PlayerPref.is_apply_chang){

				if (Ob_GPmanaer != null)
					Ob_GPmanaer.healthTextanimate ();
				MMIcon.HideItem ();
				MMIcon.DestroyItem(true);
				Destroy (MMIcon.gameObject,1);
			}
			
			if(pickupSound){
				if(PlayerPref.IsSoundOn)
				PlayAudioAtPos.PlayClipAt(pickupSound, myTransform.position, 0.75f);
			}
			
			if(removeOnUse){
				FreePooledObjects();
				//remove this pickup
				Object.Destroy(gameObject);
			}




		}else{



//			//player is already at max health, just play beep sound effect
//			if(fullSound){
//				if(PlayerPref.IsSoundOn)
//				PlayAudioAtPos.PlayClipAt(fullSound, myTransform.position, 0.75f);
//			}



		}
	}
	//[HideInInspector]
	public bl_MiniMapItem MMIcon;
	//return pooled objects back to object pool to prevent them from being destroyed when this object is destroyed after use
	private void FreePooledObjects(){
		FadeOutDecals[] decals = gameObject.GetComponentsInChildren<FadeOutDecals>(true);
		foreach (FadeOutDecals dec in decals) {
			dec.parentObjTransform.parent = AzuObjectPool.instance.transform;
			dec.parentObj.SetActive(false);
		}
		//drop arrows if object is destroyed
		ArrowObject[] arrows = gameObject.GetComponentsInChildren<ArrowObject>(true);
		foreach (ArrowObject arr in arrows) {
			arr.transform.parent = null;
			arr.myRigidbody.isKinematic = false;
			arr.myBoxCol.isTrigger = false;
			arr.gameObject.tag = "Usable";
			arr.falling = true;
		}
	}
	
}