using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Advertisements;
using Heyzap;

public class GP_manager : MonoBehaviour {

	public bool is_apply_change = false;
	[System.Serializable]
	public class GP_MainC
	{
		public Text TxtCash;
		public Text TxtMedal;
		public Text TxtHealth;
		public Text TxtBulletLeft;
		public Text TxtTime;
		public Text TxtKill;
		public Text TxtAmmo;
		public Text TxtGarnade;
		public Text TxtArmor;
		public Image ImgArmor;
		public Image PowerBar;

		public GameObject crossHair1;
		public GameObject crossCentre;
		public GameObject Menu;
		public GameObject Pause;
		//public GameObject Minimap;
		public GameObject FPSMenu;
		public GameObject GlowArmor;
		public GameObject powerbar;
		public GameObject ArmorAds;
		public GameObject healthanimation;

	}

	[System.Serializable]
	public class Zoom{
		public GameObject Zoomimage;
		public GameObject MainMenu;
		public GameObject Jump;
		public GameObject garnade;
		public GameObject Gun;
		public GameObject MoveInput;

		public Slider ZoomSlider;

		public Camera WeaponCamera;

	}

	[System.Serializable]
	public class GP_GameComplete
	{
		public Text TxtCash;
		public Text TxtQuest;
		public Text Hint;
		public GameObject Gamecompleted;
	}

	[System.Serializable]
	public class GP_GamePause
	{
		public Text hint;
		public GameObject Pause;
		public AudioSource music;
	}


	[System.Serializable]
	public class GP_GameOver
	{
		public GameObject GameOver;
		public Text Cash;
		public Text Quest;
		public Text Hint;
	}
	[System.Serializable]
	public class GP_MissionInfo
	{
		public int TotalExtraItemTime;
		public bool IsExtraItemPick = false;
		public int TotalExtraItemPick;
	}








	public GP_MainC GPMain;
	public Zoom GPZoom;
	public GP_GameComplete GPGameCompleted;
	public GP_GamePause GPGamePause;
	public GP_GameOver GPGameOver;
	public GP_MissionInfo GPMissionInfo;
	private	WeaponEffects WeaponEffectsComponent;
	string gameID = "1602118";
	void Start () {

		//gameObject.GetComponent<Adss> ().hide_BannerAds ();

		HeyzapAds.Start ("4af3c0297c0966f2b2b252fe3057d995",HeyzapAds.FLAG_NO_OPTIONS);

		//HZInterstitialAd.Show ();


		Advertisement.Initialize (gameID, false);

		//PlayerPref.MissionNo = 4;
		AudioListener.volume = 1.0F;
		Resetvalues ();
		WeaponEffectsComponent = Camera.main.GetComponent<CameraControl>().playerObj.GetComponent<FPSPlayer>().WeaponEffectsComponent;


		PlayerPref.TotalDoller = PlayerPrefs.GetInt ("TotalDoller");
		PlayerPref.TotalMedal = PlayerPrefs.GetInt ("TotalMedal");


		PlayerPref.is_apply_chang = is_apply_change;
		GPZoom.ZoomSlider.onValueChanged.AddListener(delegate {ValueChangeCheck(); });


		GPMain.TxtKill.text = PlayerPref.KillEnemy+"/"+PlayerPref.TotalEnemy;

		bulletLeft=PlayerPref.BulletLeft+1;




		GPMain.TxtCash.text = PlayerPref.TotalDoller.ToString ();
		GPMain.TxtMedal.text = PlayerPref.TotalMedal.ToString ();
		CrossHairHide ();



		PlayerPrefs.SetInt ("Total Enemy In Mission " + PlayerPref.MissionNo,PlayerPref.TotalEnemy);

		//PlayerPrefs.SetInt ("TotalArmor",5);
		//PlayerPrefs.SetInt ("TotalGarnade",200);
		PlayerPref.TotalGrenade = PlayerPrefs.GetInt ("TotalGarnade");
		PlayerPref.TotalArmor = PlayerPrefs.GetInt ("TotalArmor");

		GPMain.TxtGarnade.text = PlayerPref.TotalGrenade.ToString("00");
		GPMain.TxtArmor.text = PlayerPref.TotalArmor.ToString ("00");



		ArmorAdsShow ();












	}


	void Resetvalues()
	{
		timer = 0;
		PlayerPref.DefuseBombTime =GPMissionInfo.TotalExtraItemTime;
		PlayerPref.isExtraItemPick = GPMissionInfo.IsExtraItemPick;
		PlayerPref.ExtraTask_achivement = 0;
		PlayerPref.TotalExtraTask = GPMissionInfo.TotalExtraItemPick;
		PlayerPref.Fov=15;
		PlayerPref.Health = 100;
		PlayerPref.KillEnemy = 0;
		PlayerPref.IsGameOver = false;
		PlayerPref.IsGamePause = false;
		PlayerPref.isMinesTextShow = false;
		PlayerPref.isGarnadeThrough = false;
		//PlayerPref.TotalEnemy = 30;
	}
	public void ValueChangeCheck()
	{

		PlayerPref.Fov=(int)GPZoom.ZoomSlider.value;


		//timer = 0;
		//Debug.Log ("zoom check timers");
		PlayerPref.IsGameOver=false;
		PlayerPref.IsGamePause = false;
	}

	private float minutes;
	private float seconds;
	private float tempt;
	// Update is called once per frame
	void Update () {


		if (PlayerPref.IsGameOver == true || PlayerPref.IsGamePause == true)
			return;
		timer += Time.deltaTime;





		if (PlayerPref.isExtraItemPick) {


			tempt = 60*PlayerPref.DefuseBombTime - timer;
			tempt = Mathf.Clamp (tempt,0,tempt);

			minutes =Mathf.Floor(tempt / 60);
			seconds =tempt%60;


			if (tempt <= 10)
				GPMain.TxtTime.color = Color.red;

			if (tempt <= 0) {

				Timeover (Camera.main.transform.position);
			}

		} else {

			minutes = Mathf.Floor(timer / 60);
			seconds = timer%60;
		}

		GPMain.TxtTime.text = string.Format("{0:0}:{1:00}", minutes, seconds);


				if (Input.GetKeyUp(KeyCode.Escape))
				{
					if (Application.platform == RuntimePlatform.Android)
					{
				     GPMain.Pause.SetActive (true);
				     Time.timeScale = 0;


			
					}
				}



	}


	public void Timeover(Vector3 point)
	{
		GameObject.Find ("FPS Player").GetComponent<FPSPlayer> ().ApplyDamage (200);
		Health (0);
		WeaponEffectsComponent.ExplosionEffect(point);
		Invoke("GameOver",1f);

	}
	public static float timer;
	public void Health(float health)
	{
		PlayerPref.Health = (int)Mathf.Clamp(health,0,100);

		if (Mathf.Clamp (Mathf.Round (health), 0, 100) >=40) {
			GPMain.powerbar.transform.Find ("bar_simple").gameObject.SetActive (true);
		 	GPMain.powerbar.transform.Find ("bar_glow").gameObject.SetActive (false);
			GPMain.healthanimation.SetActive (false);
		} else {
			GPMain.healthanimation.SetActive (true);
			GPMain.powerbar.transform.Find ("bar_simple").gameObject.SetActive (false);
			GPMain.powerbar.transform.Find ("bar_glow").gameObject.SetActive (true);

		}


		GPMain.powerbar.transform.Find ("bar_simple").GetComponent<Image>().fillAmount=PlayerPref.Health*0.01f;
		GPMain.powerbar.transform.Find ("bar_glow").GetComponent<Image>().fillAmount=PlayerPref.Health*0.01f;

	}

	public void usegarnade()
	{
		
		
		PlayerPref.TotalGrenade = PlayerPrefs.GetInt ("TotalGarnade");
		PlayerPref.TotalGrenade = PlayerPref.TotalGrenade - 1;

		PlayerPref.TotalGrenade = Mathf.Clamp (PlayerPref.TotalGrenade,0,PlayerPref.TotalGrenade);
		PlayerPrefs.SetInt ("TotalGarnade",PlayerPref.TotalGrenade);


		GPMain.TxtGarnade.text = Mathf.Clamp (PlayerPref.TotalGrenade,0,PlayerPref.TotalGrenade)+"";

	}
	private float armortime = 1f;
	public void usearmor()
	{
		//PlayerPrefs.SetInt ("TotalArmor", 5);
		PlayerPref.TotalArmor = PlayerPrefs.GetInt ("TotalArmor");



		if(PlayerPref.IsPickArmor==false)
		if (PlayerPref.TotalArmor >=1) {

			PlayerPref.TotalArmor = PlayerPref.TotalArmor - 1;
			PlayerPref.TotalArmor = Mathf.Clamp (PlayerPref.TotalArmor,0,PlayerPref.TotalArmor);
			PlayerPrefs.SetInt ("TotalArmor",PlayerPref.TotalArmor);
			GPMain.TxtArmor.text = PlayerPref.TotalArmor.ToString("00");
			GPMain.ImgArmor.fillAmount = 1;
			PlayerPref.IsPickArmor = true;
			GPMain.GlowArmor.SetActive (true);

			gameObject.GetComponent<ExtraItemADs> ().armorPick_in();
		}








	}

	public void ArmorAdsShow()
	{

		PlayerPref.IsPickArmor = false;
		PlayerPref.IsStartArmor = false;

		if (PlayerPref.TotalArmor <= 0)
			GPMain.ArmorAds.SetActive (true);
		else
			GPMain.ArmorAds.SetActive (false);
	}

	public void StartArmor()
	{
		PlayerPrefs.SetInt ("upgrade" + "armor",3);
		float timearmor= PlayerPrefs.GetInt ("upgrade" + "armor")*5;

		armortime = 1;
		iTween.ValueTo (gameObject, iTween.Hash ("from",armortime,"to",armortime*0,"time",timearmor,"onupdate","UpdateArmor","oncomplete","armorend"));
	}

	private void UpdateArmor(float newvalue)
	{
		GPMain.ImgArmor.fillAmount = newvalue;
	
	}

	private void armorend()
	{
		PlayerPref.IsPickArmor = false;
		PlayerPref.IsStartArmor = false;
		GPMain.GlowArmor.SetActive (false);

		ArmorAdsShow ();

	}
	private int bulletLeft;
	public void  Ammo()
	{

		if (bulletLeft != PlayerPref.BulletLeft) {
			bulletLeft=PlayerPref.BulletLeft;
			GPMain.TxtAmmo.text =PlayerPref.BulletLeft+"/"+PlayerPref.Ammo;
		}

	}



	public void KillEnemy()
	{



		GPMain.TxtKill.text = PlayerPref.KillEnemy+"/"+PlayerPref.TotalEnemy;
		/////////////save total enemies of mision
		saveTotalEnemiesInMission();
		/////////////////////Save Total Enemies in All Mission  ////////////////
		SaveTotalEnemiesKillInAllMission();
		/////////////////////Save Total Enemies By Weapon ////////////////
		SaveTotalEnemiesKillByWeapon();


		CheckMissionCompleteCondition ();

		if (gameObject.GetComponent<Target> ()) {
			gameObject.GetComponent<Target> ().checkClearArea ();
		}

	}



	public void CheckMissionCompleteCondition()
	{




		if (PlayerPref.KillEnemy >= PlayerPref.TotalEnemy) {



			if (GPMissionInfo.IsExtraItemPick) {


				if (PlayerPref.ExtraTask_achivement >= GPMissionInfo.TotalExtraItemPick) {

					if (GameObject.Find ("GP_Manager").GetComponent<GP_animation> ())
						GameObject.Find ("GP_Manager").GetComponent<GP_animation> ().ExtraTaskCompleteHide();


					 ratesusandlevelcompletesave();
					Invoke ("GameCompleted", 2f);


					Debug.Log ("(allkill = "+PlayerPref.KillEnemy);
					Invoke ("TimeControll",3f);
				}


				if (PlayerPref.ExtraTask_achivement == 0) {



					if (GameObject.Find ("GP_Manager").GetComponent<GP_animation> ())
						GameObject.Find ("GP_Manager").GetComponent<GP_animation> ().TargetTaskTextShow();
				}




			} else {     //////// mission complete simple kill enemyies
			ratesusandlevelcompletesave();
				Invoke ("GameCompleted", 2f);
				Invoke ("TimeControll",3f);
			}






		}

	}


	public void  ratesusandlevelcompletesave()
	{

			

		if (Application.internetReachability == NetworkReachability.NotReachable) {
		} else {



			if (PlayerPrefs.GetInt ("IsRate") == 0) {



				StartCoroutine (EnjoyingWindow_in());
			}

		}


		int saveleve;
		saveleve=PlayerPrefs.GetInt("Total_unlock_levels");

		if(saveleve<=PlayerPref.MissionNo)
			PlayerPrefs.SetInt("Total_unlock_levels",(PlayerPref.MissionNo+1));


		if(PlayerPref.MissionNo==5)
			PlayerPrefs.SetInt("Total_unlock_levels",5);



	}


	private void TimeControll()
	{
		Time.timeScale = 0;
	}
	public void saveTotalEnemiesInMission()
	{
		if(PlayerPref.KillEnemy>PlayerPrefs.GetInt("Total Enemies Kill In Mission"+PlayerPref.MissionNo))
		{
			PlayerPrefs.SetInt ("Total Enemies Kill In Mission" + PlayerPref.MissionNo, PlayerPref.KillEnemy);

		}
	}
	public void SaveTotalEnemiesKillInAllMission()
	{
		int temp = PlayerPrefs.GetInt ("Total Enemies Kills In All Missions");
		temp = temp + 1;


	


		PlayerPrefs.SetInt ("Total Enemies Kills In All Missions",temp);
	}
	public void SaveTotalEnemiesKillByWeapon()
	{
		int temp = PlayerPrefs.GetInt ("Total Enemies Kills By Weapon "+PlayerPref.CurrentWeaponName);
		temp = temp + 1;





		PlayerPrefs.SetInt ("Total Enemies Kills By Weapon "+PlayerPref.CurrentWeaponName,temp);
	}
	public void SaveTotalHeadShoot(string shottype)
	{


		int temp = PlayerPrefs.GetInt ("Total "+shottype);
		temp = temp + 1;


	



		if(shottype=="HeadShot")
			gameObject.GetComponent<ExtraItemADs> ().headshoot_in();
		PlayerPrefs.SetInt ("Total "+shottype,temp);
	}
	public void saveTotalTime()
	{
		PlayerPref.TotalTimePlayed = PlayerPrefs.GetFloat ("Total Time Played");
		PlayerPref.TotalTimePlayed = PlayerPref.TotalTimePlayed + timer;
		PlayerPrefs.SetFloat ("Total Time Played",PlayerPref.TotalTimePlayed);

	}

	public void GameCompleted()
	{





		StartCoroutine (showGameoverADs());
		gameObject.GetComponent<Adss> ().show_BannerAds ();
		AudioListener.volume = 0.0F;
		GPGamePause.music.Pause ();
		PlayerPref.IsGameOver = true;

		//Save Total Time When Gameover
		saveTotalTime ();


		GPGameCompleted.Gamecompleted.SetActive (true);


		GPMain.Menu.SetActive (false);
		//GPMain.Minimap.SetActive (false);
		GPMain.FPSMenu.SetActive (false);
		GPGameCompleted.Hint.text=hints[Random.Range(0,hints.Length)];

		GPGameCompleted.TxtQuest.text = PlayerPref.TotalQuest.ToString();
		PlayerPref.TotalDoller =PlayerPref.TotalDoller+12 + PlayerPref.KillEnemy * 2;
		GPGameCompleted.TxtCash.text = "+"+(12 + PlayerPref.KillEnemy * 2);
		PlayerPrefs.SetInt ("TotalDoller",PlayerPref.TotalDoller);






		Time.timeScale = 0;


		//AudioListener.volume


	}



	public void ShowADS()
	{
		////play randomly ads unity and admob interstitaal
		if (PlayerPrefs.GetInt ("IsRemoveAds") == 0) {




			int randtemp = Random.Range (0, 100) % 2;

			if (randtemp == 1)
				Advertisement.Show ();
			else
				gameObject.GetComponent<Adss>().showInterstitial ();



		}
	}



	public void Reset()
	{
		GPMain.TxtCash.text = PlayerPref.TotalDoller.ToString ();
		GPMain.TxtMedal.text = PlayerPref.TotalMedal.ToString ();
		GPMain.TxtGarnade.text = PlayerPref.TotalGrenade.ToString("00");
		GPMain.TxtArmor.text = PlayerPref.TotalArmor.ToString ("00");
	}

	public void CrossHairColer_red()
	{

		if (GPMain.crossHair1.GetComponent<Image> ().color != Color.red)
			GPMain.crossHair1.GetComponent<Image> ().color = Color.red;
		GPMain.crossHair1.GetComponent<Image> ().color = Color.red;
		//iTween.FadeTo(GPMain.crossHair1,iTween.Hash("alpha",0));
	}

	public void CrossHairColer_white()
	{
		GPMain.crossHair1.GetComponent<Image> ().color = Color.white;

		if (GPMain.crossHair1.GetComponent<Image> ().color != Color.white)
			GPMain.crossHair1.GetComponent<Image> ().color = Color.white;
	}


	public void CrossHairHide()
	{
		GPMain.crossHair1.SetActive (false);
	}

	public void CrossHairShow()
	{

		GPMain.crossHair1.SetActive (true);
	}

	public void Zoom_in1()
	{
		
		GPZoom.MainMenu.SetActive (false);
		GPZoom.Jump.SetActive (false);
		GPZoom.garnade.SetActive (false);
		GPZoom.Gun.SetActive (false);
		GPZoom.MoveInput.SetActive (false);
		StartCoroutine (SetLayerOnAll(22,0.25f));

		GPZoom.ZoomSlider.value = 25.0f;
		PlayerPref.Fov = (int)GPZoom.ZoomSlider.value;
		GPMain.crossHair1.GetComponent<Image> ().enabled = false;
		GPMain.crossCentre.GetComponent<Image> ().enabled = false;
		CrossHairHide ();

		PlayerPref.IsZoom = true;
	}

	public void Zoom_out()
	{


		PlayerPref.IsZoom = false;
		GPZoom.Zoomimage.SetActive (false);
		GPZoom.MainMenu.SetActive (true);

		GPZoom.Jump.SetActive (true);
		GPZoom.garnade.SetActive (true);
		GPZoom.Gun.SetActive (true);
		GPZoom.MoveInput.SetActive (true);
		StartCoroutine (SetLayerOnAll(8,0));
		GPZoom.WeaponCamera.fieldOfView = 90;
		GPMain.crossHair1.GetComponent<Image> ().enabled = true;
		GPMain.crossCentre.GetComponent<Image> ().enabled = true;
		CrossHairHide ();
		//CrossHairShow ();
	}




	IEnumerator SetLayerOnAll(int layer,float delay)
	{
		yield return new WaitForSeconds (delay);
		GameObject obj = PlayerPref.CurrentGun;
		CrossHairHide ();
		obj.layer = layer;
		foreach (Transform trans in obj.GetComponentsInChildren<Transform>(true)) {
			trans.gameObject.layer = layer;
		}


		///show zoom image if zoomin
		if (layer == 22) {
			GPZoom.Zoomimage.SetActive (true);

		}

	}



	public void Amo(int amo,int bulletleft)
	{
		
		GPMain.TxtBulletLeft.text = bulletleft + "/" + amo;
	}



	public void Replay()
	{

		PlayerPref.IsReplayGame = true;
		gameObject.GetComponent<Adss> ().hide_BannerAds ();
		Time.timeScale = 1;
		Application.LoadLevel (Application.loadedLevelName);
	}

	public void Resume()
	{
		AudioListener.volume = 1.0F;
		musiconnoff ();

		Time.timeScale = 1;
		PlayerPref.IsGamePause = false;

		gameObject.GetComponent<Adss> ().hide_BannerAds ();
	}

	public AllMissionInfo info;

	public void NextMission()
	{
		gameObject.GetComponent<Adss> ().hide_BannerAds ();
		int nextlevel=PlayerPref.MissionNo+1;
		PlayerPrefs.SetInt("Total_unlock_levels",(PlayerPref.MissionNo+1));

		PlayerPref.IsComeFromMenu = true;


		info = GameObject.Find ("AllMissionInfo").gameObject.GetComponent<AllMissionInfo>();

//		int saveleve;
//		saveleve=PlayerPrefs.GetInt("Total_unlock_levels");
//
//		if(saveleve<nextlevel)
//			PlayerPrefs.SetInt("Total_unlock_levels",nextlevel);

		PlayerPref.LevelNo = nextlevel;
		PlayerPref.MissionNo = nextlevel;
		PlayerPref.MissionTask=info.MissionTask[nextlevel-1];
		PlayerPref.MissionName=info.MissionName[nextlevel-1];
		PlayerPref.TotalEnemy=info.TotalKillInMission[nextlevel-1];
		Debug.Log ("Totalkillenmies==  "+PlayerPref.TotalEnemy);
		Application.LoadLevel (1);
		PlayerPref.IsComeFromMenu = true;
		PlayerPref.IsReplayGame = false;









	}

	public void Home()
	{
		gameObject.GetComponent<Adss> ().hide_BannerAds ();
		Time.timeScale = 1;
		////save Total Time when GoToHome
		saveTotalTime ();

		Application.LoadLevel (0);


	
	}

	public string[] hints;
	public void Pause()
	{
		
	    StartCoroutine (showPauseAds());
		gameObject.GetComponent<Adss> ().show_BannerAds ();

		AudioListener.volume = 0.0F;

		GPGamePause.music.Pause ();
		Time.timeScale = 0;
		GPGamePause.hint.text=hints[Random.Range(0,hints.Length)];
		PlayerPref.IsGamePause = true;

		GameObject ChildAds;
		ChildAds=GPGamePause.Pause.transform.Find ("Panel").gameObject;
		ChildAds.transform.Find ("BOTTOM").gameObject.SetActive(false);
		ChildAds.transform.Find ("BOTTOM_withoutnet").gameObject.SetActive(false);

		if (Application.internetReachability == NetworkReachability.NotReachable) {

			ChildAds.transform.Find ("BOTTOM_withoutnet").gameObject.SetActive(true);

		} else {

			ChildAds.transform.Find ("BOTTOM").gameObject.SetActive(true);

		}


	}


	IEnumerator showGameoverADs()
	{
		yield return new WaitForSecondsRealtime (1);
		ShowADS ();
	}


	IEnumerator showPauseAds()
	{
		yield return new WaitForSecondsRealtime (0.5f);

		if (PlayerPrefs.GetInt ("IsRemoveAds") == 0) {




			int randtemp = Random.Range (0, 100) % 2;

			if (randtemp == 1)
				HZInterstitialAd.Show ();
			else
				gameObject.GetComponent<Adss>().showInterstitial ();



		}
	}
	public void setting()
	{
		Time.timeScale = 0;
	}


	public void unsetting()
	{
		Time.timeScale = 1;
	}


	public void GameOver()
	{
		gameObject.GetComponent<Adss> ().show_BannerAds ();
		AudioListener.volume = 0.0f;
		Camera.main.transform.GetComponent<UnityStandardAssets.ImageEffects.ColorCorrectionCurves> ().enabled = true;
		GPGamePause.music.Pause ();
		PlayerPref.IsGameOver = true;

		GPMain.Menu.SetActive (false);
		//GPMain.Minimap.SetActive (false);
		GPMain.FPSMenu.SetActive (false);
		GPGameOver.GameOver.SetActive (true);
		GPGameOver.Hint.text=hints[Random.Range(0,hints.Length)];

		GPGameOver.Quest.text = PlayerPref.TotalQuest.ToString();
		PlayerPref.TotalDoller =PlayerPref.TotalDoller+12 + PlayerPref.KillEnemy * 2;
		GPGameOver.Cash.text = "+"+(12 + PlayerPref.KillEnemy * 2);
		PlayerPrefs.SetInt ("TotalDoller",PlayerPref.TotalDoller);
		StartCoroutine (showGameoverADs());
		Time.timeScale = 0;
	}
		

	public void healthTextanimate()
	{
		gameObject.GetComponent<ExtraItemADs> ().healthfull_in();
	}



	public void magzinefullanimation()
	{
		gameObject.GetComponent<ExtraItemADs> ().Resetmagzine ();
	}


	public void musiconnoff()
	{
		if (PlayerPrefs.GetInt ("music") == 1) {
			GPGamePause.music.Play ();
		} else {
			GPGamePause.music.UnPause ();
		}
	}


	IEnumerator EnjoyingWindow_in()
	{
		yield return new WaitForSecondsRealtime(2.7f);
		gameObject.GetComponent<ExtraItemADs> ().EnjoyingWindwoAnimate_in ();
	}

	public void EnjoyingWindow_out()
	{
		
		gameObject.GetComponent<ExtraItemADs> ().EnjoyingWindwoAnimate_out ();
	}


	public void RateUs(string url)
	{
		

		//Application.OpenURL ("https://play.google.com/store/apps/details?id="+Application.bundleIdentifier);
		gameObject.GetComponent<ExtraItemADs> ().RateusAnimate_out ();


		PlayerPrefs.SetInt ("IsRate",1);

	}

}
