using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExtraItemADs : MonoBehaviour {



	public Canvas m_Canvas;
	// GAui objects of title text
	public GAui health;
	public GAui Lackofcash;
	public GAui bullets;
	public GAui Cash;
	public GAui AmmoEquiped;
	public GAui armorEquiped;
	public GAui healthEquiped;
	public GAui healthFull;
	public GAui HeadShoot;
	public GAui MagazineFull;
	public GAui FreeGrenade;
	public GAui FreeArmor;
	public GAui EnjoyingWindow;
	public GAui RateusWindow;
	public GAui TextMinesNearby;
	public GAui TextExtraWarning;
	public Text TxtCash;





	public AudioSource counting;
	public AudioSource AudioHeadShoot;
	public AudioSource AudioSwipe;
	public FPSPlayer player;
	public Text TxtAmo;
	public GameObject LackoffCash_Health;
	public GameObject LackoffCash_Bullet;
	public WeaponBehavior Grenade_amo;

	void Start () {
		//PlayerPrefs.SetInt ("TotalDoller",200);
		healthAnimate_out ();
		GSui.Instance.SetGraphicRaycasterEnable(m_Canvas, true);
		Cash.MoveIn(GSui.eGUIMove.Self);
		weaponObj = Camera.main.transform.GetComponent<CameraControl>().weaponObj;
		//find the PlayerWeapons script in the FPS Prefab to access weaponOrder array
		PlayerWeaponsComponent = weaponObj.GetComponentInChildren<PlayerWeapons>();
	}



	private GameObject weaponObj;//the GameObject that is a child of FPS Weapons which has the WeaponBehavior script attatched
	private WeaponBehavior WeaponBehaviorComponent;
	private PlayerWeapons PlayerWeaponsComponent;
	void Awake ()
	{


		if(enabled)
		{
			// Set GSui.Instance.m_AutoAnimation to false in Awake() will let you control all GUI Animator elements in the scene via scripts.
			GSui.Instance.m_AutoAnimation = false;
		}
	}



	public void healthAnimate_in()
	{
		Time.timeScale = 0;
		health.MoveIn(GSui.eGUIMove.SelfAndChildren);
	}

	public void healthAnimate_out()
	{
		Time.timeScale = 1;
		health.MoveOut(GSui.eGUIMove.SelfAndChildren);
	}



	public void BulletAnimate_in()
	{
		Time.timeScale = 0;
		bullets.MoveIn(GSui.eGUIMove.SelfAndChildren);
	}


	public void EnjoyingWindwoAnimate_in()
	{
		Debug.Log ("enjoying window");
		EnjoyingWindow.MoveIn(GSui.eGUIMove.SelfAndChildren);
	}

	public void EnjoyingWindwoAnimate_out()
	{

		EnjoyingWindow.MoveOut(GSui.eGUIMove.SelfAndChildren);
	}


	public void RateusAnimate_in()
	{

		RateusWindow.MoveIn(GSui.eGUIMove.SelfAndChildren);
	}


	public void RateusAnimate_out()
	{
		RateusWindow.MoveOut(GSui.eGUIMove.SelfAndChildren);
	}

	public void bulletAnimate_out()
	{
		Time.timeScale = 1;
		bullets.MoveOut(GSui.eGUIMove.SelfAndChildren);
	}



	public void lackofcash_out()
	{
		Time.timeScale = 1;
		Lackofcash.MoveOut(GSui.eGUIMove.SelfAndChildren);
	}
	public void Lackofcashw()
	{
		//Time.timeScale = 1;
		health.MoveOut(GSui.eGUIMove.SelfAndChildren);
		Lackofcash.MoveIn(GSui.eGUIMove.SelfAndChildren);
		Invoke ("delaytimetozero",1f);
	}
	void delaytimetozero()
	{
		Time.timeScale = 0;
	}
	public void useButon_health()
	{

		PlayerPref.TotalDoller = PlayerPrefs.GetInt ("TotalDoller");

		if (PlayerPref.Health < 100) {


			if (PlayerPref.TotalDoller >= 100) {
				counting.Play ();


				iTween.ValueTo (gameObject, iTween.Hash ("from", PlayerPref.TotalDoller, "to", (PlayerPref.TotalDoller - 100), "time", 0.01 * 100f, "onupdate", "shopCashAnaimation", "oncomplete", "stopsound"));
				PlayerPref.TotalDoller = PlayerPref.TotalDoller - 100;
				PlayerPrefs.SetInt ("TotalDoller", PlayerPref.TotalDoller);

				healthPick_in ();

				player.HealPlayer(10);

			} else {


				LackoffCash_Health.SetActive (true);
				LackoffCash_Bullet.SetActive (false);
				Lackofcashw ();
			}
			
		} else {



			healthfull_in();
			
		}









	}
	public void useButon_Bullet()
	{





		PlayerPref.TotalDoller = PlayerPrefs.GetInt ("TotalDoller");

		if (PlayerPref.TotalDoller >= 100) {


		


			weaponObj = PlayerWeaponsComponent.weaponOrder[PlayerPref.CurrentGunIndex];
			WeaponBehaviorComponent = weaponObj.GetComponent<WeaponBehavior>();




			if(WeaponBehaviorComponent.ammo + 6 > WeaponBehaviorComponent.maxAmmo){
				//just give player max ammo if they only are a few bullets away from having max ammo
				WeaponBehaviorComponent.ammo = WeaponBehaviorComponent.maxAmmo;	
				MagazineFull_in ();
			}else{
				//give player the ammoToAdd amount
				WeaponBehaviorComponent.ammo += 6;

				counting.Play ();
				iTween.ValueTo (gameObject, iTween.Hash ("from", PlayerPref.TotalDoller, "to", (PlayerPref.TotalDoller - 100), "time", 0.01 * 100f, "onupdate", "shopCashAnaimation", "oncomplete", "stopsound"));
				PlayerPref.TotalDoller = PlayerPref.TotalDoller - 100;
				PlayerPrefs.SetInt ("TotalDoller", PlayerPref.TotalDoller);
				ammoPick_in ();
			}

			TxtAmo.text = WeaponBehaviorComponent.bulletsLeft + "/" + WeaponBehaviorComponent.ammo;





		} else {

			LackoffCash_Health.SetActive (false);
			LackoffCash_Bullet.SetActive (true);
			Lackofcashw ();
		}

	}
	public void Resetmagzine()
	{

		weaponObj = PlayerWeaponsComponent.weaponOrder[PlayerPref.CurrentGunIndex];
		WeaponBehaviorComponent = weaponObj.GetComponent<WeaponBehavior>();
		TxtAmo.text = WeaponBehaviorComponent.bulletsLeft + "/" + WeaponBehaviorComponent.ammo;

		MagazineFull_in ();
		
	}
	void shopCashAnaimation(float newvalue)
	{
		TxtCash.text = (int)newvalue+"";
		Cash.MoveIn(GSui.eGUIMove.Self);
	}
	void stopsound()
	{
		counting.Stop ();
	}
	public void armorPick_in()
	{
		AudioSwipe.Play ();
		armorEquiped.MoveIn(GSui.eGUIMove.Self);
		Invoke ("armorPick_out",3);
	}
	public void armorPick_out()
	{
		armorEquiped.MoveOut(GSui.eGUIMove.Self);
	}
	public void ammoPick_in()
	{
		AudioSwipe.Play ();
		AmmoEquiped.MoveIn(GSui.eGUIMove.Self);
		Invoke ("ammoPick_out",3);
	}
	public void ammoPick_out()
	{
		AmmoEquiped.MoveOut(GSui.eGUIMove.Self);
	}
	public void healthPick_in()
	{
		AudioSwipe.Play ();
		healthEquiped.MoveIn(GSui.eGUIMove.Self);
		Invoke ("healthPick_out",3);
	}
	public void healthPick_out()
	{
		healthEquiped.MoveOut(GSui.eGUIMove.Self);
	}
	public void healthfull_in()
	{
		AudioSwipe.Play ();
		healthFull.MoveIn(GSui.eGUIMove.Self);
		Invoke ("healthFull_out",3);
	}
	public void healthFull_out()
	{
		healthFull.MoveOut(GSui.eGUIMove.Self);
	}
	public void headshoot_in()
	{
		AudioHeadShoot.Play ();
		HeadShoot.MoveIn(GSui.eGUIMove.Self);
		Invoke ("headshoot_out",2);
	}
	public void headshoot_out()
	{
		HeadShoot.MoveOut(GSui.eGUIMove.Self);
	}
	public void MagazineFull_in()
	{
		AudioSwipe.Play ();
		MagazineFull.MoveIn(GSui.eGUIMove.Self);
		Invoke ("MagazineFull_out",3);
	}
	public void MagazineFull_out()
	{
		MagazineFull.MoveOut(GSui.eGUIMove.Self);
	}
	public void HealthAdsByVedioAds()
	{
		if (PlayerPref.Health < 100) {



				healthPick_in ();
				player.HealPlayer(10);
			lackofcash_out();
			healthAnimate_out ();

		} else {

			lackofcash_out();
			healthAnimate_out ();
			healthfull_in();

		}
	}
	public void BulletAdsByVedioAds()
	{


		weaponObj = PlayerWeaponsComponent.weaponOrder[PlayerPref.CurrentGunIndex];
		WeaponBehaviorComponent = weaponObj.GetComponent<WeaponBehavior>();




		if(WeaponBehaviorComponent.ammo + 6 > WeaponBehaviorComponent.maxAmmo){
			//just give player max ammo if they only are a few bullets away from having max ammo
			WeaponBehaviorComponent.ammo = WeaponBehaviorComponent.maxAmmo;	
			bulletAnimate_out ();
			MagazineFull_in ();
			lackofcash_out();
		}else{
			//give player the ammoToAdd amount
			WeaponBehaviorComponent.ammo += 6;
			lackofcash_out();
			bulletAnimate_out ();
			ammoPick_in ();
		}
		TxtAmo.text = WeaponBehaviorComponent.bulletsLeft + "/" + WeaponBehaviorComponent.ammo;
	}
	public void FreeGrenade_in()
	{
		AudioSwipe.Play ();
		FreeGrenade.MoveIn(GSui.eGUIMove.Self);
		Invoke ("FreeGrenade_out",3);
	}
	public void FreeGrenade_out()
	{
		FreeGrenade.MoveOut(GSui.eGUIMove.Self);
	}


	public void MinesNearby_in()
	{
		AudioSwipe.Play ();
		TextMinesNearby.MoveIn(GSui.eGUIMove.Self);
		Invoke ("Minesnearby_out",3);
	}
	public void Minesnearby_out()
	{
		TextMinesNearby.MoveOut(GSui.eGUIMove.Self);
	}




	public void ExtraTextShow_in()
	{
		AudioSwipe.Play ();
		TextExtraWarning.MoveIn(GSui.eGUIMove.Self);
		Invoke ("ExtraTextShow_out",3);
	}
	public void ExtraTextShow_out()
	{
		TextExtraWarning.MoveOut(GSui.eGUIMove.Self);
	}

}
