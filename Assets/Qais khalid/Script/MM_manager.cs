using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class MM_manager : MonoBehaviour {




	private int total_level_unlock;

	[System.Serializable]
	public class LevelSelection
	{
		public GameObject[] LevelSelectionO;
		public Slider[] LoadingSlder;
		public Sprite[] Star;
		public AllMissionInfo info;
	}


	[System.Serializable]
	public class Weapon
	{
		public GameObject[] Gun;

		public Slider slRange;
		public Slider slDamage;
		public Slider slAccuracy;

		public Slider slUpgRange;
		public Slider slUpgDamage;
		public Slider slUpgAccuracy;



		public Slider slBRange;
		public Slider slBDamage;
		public Slider slBAccuracy;

		public Slider slBUpgRange;
		public Slider slBUpgDamage;
		public Slider slBUpgAccuracy;

		public Slider slBPlusRange;
		public Slider slBPlusDamage;
		public Slider slBPlusAccuracy;

		public int[] range;
		public int[] damage;
		public int[] accuracy;

		public int[] upgRange;
		public int[] upgDamage;
		public int[] upgAccuracy;


		public Text TxtTotalDaller;
		public Text TxtTotalMedal;
		public Text TxtTotalGarnade;
		public Text TxtTotalArmor;





		public GameObject Buy;
		public GameObject upgrade;
		public GameObject ItemUpgrade;


		public Text TxtGunName;
		public string[] GunName;


		public bool[] IsBuyedByDoller;
		public int[] GunPrice;
		public int[] upgradePrice;
		public int[] OtherItemPrice;


		public GameObject primary;
		public GameObject secondary;

		public Sprite Select_Pr_Sec;
		public Sprite UnSelect_Pr_Sec;


		public GameObject LOfMondy;
		public GameObject SWantoBuyGun;
		public GameObject SWantoBuyOtherItem;
		public GameObject SWantoUpgradeGun;
		public GameObject SWantoUpgradeItem;
		public GameObject SWantoUpgradeOtherItem;


		public Text txtCDollerBuy;
		public Text TxtCMedalUpgrade;
		public GameObject CDoller;
		public GameObject CMedal;


		public GameObject[] CUpdrage;
		public Text CTxtupgradePrice;


		public GameObject CSliders;
		public GameObject CGarnade;
		public GameObject CArmor;


		public GameObject BtnOtherItem;
		public GameObject BtnGuns;


		public int grenadePrice=100;
		public int ArmorPrice=100;



		public Image Btnprimary;
		public Image BtnSecodary;
		public Sprite BtnCheck;
		public Sprite BtnUncheck;




		public GameObject[] GunPanel;

	}

	[System.Serializable]
	public class Menu{

		public Text TxtMedal;
		public Text TxtCash;
		//public GameObject  Gun_modal;
	}



	[System.Serializable]
	public class Quest{

		public Text TxtMedal;
		public Text TxtCash;
		public Text TxtGarnade;
		public Text TxtArmor;

		}


	[System.Serializable]
	public class Store{

		public Text TxtMedal;
		public Text TxtCash;

	}


	[System.Serializable]
	public class Score{

		public Text TxtHeadshot;
		public Text TxtKill;
		public Text TxtTotalTime;
		public Text TxtMedal;
		public Text TxtCash;

	}


	[System.Serializable]
	public class Tutorial{

		public GameObject Menu;
		public GameObject shop;



	}



	[Header("Menu")]
	public Menu OBMenu;
	[Header("Mission")]
	public LevelSelection OBLevelselection;
	[Header("Weapon")]
	public Weapon OBWeapon;
	[Header("QUEST")]
	public Quest OBQuest;
	[Header("SCORE")]
	public Score OBScore;

	[Header("STORE")]
	public Store OBStore;



	[Header("Turorial")]
	public Tutorial OBTutorial;



	private int plus_range;
	private int plus_demage;
	private int plus_accuracy;
	private string otheritem="";
	private static int TotalGrenade;
	private static int TotalArmor;
	public static int Gun_Num=0;
	private bool IsGunBuyed=false;
	private GameObject CurrentGun;
	private GameObject CurrentUpgradeGun_Level;

	private GameObject[] WLock;
	private GameObject[] WPrimary;
	private GameObject[] WSeconary;
	private GameObject[] WPrice;
	private GameObject[] WTextPrice;

	public string GameName = "Sniper Shooter";
	public Text TextTotalQuest;
	public AudioSource counting;
	public GameObject Exit_window;
	private string otheritemtype;
	// Use this for initialization
	public Color ColorDark;
	public Color ColorLowAlpha;
	void Start () {
		
		AudioListener.volume = 1;
		//PlayerPrefs.DeleteAll ();

		//PlayerPrefs.SetInt ("TotalDoller",10000);
		//PlayerPrefs.SetInt ("TotalMedal",10000);

		PlayerPrefs.SetInt ("TutotialComplete",1);
//
//		if (!PlayerPrefs.HasKey ("TutotialComplete")) {
//
//			OBTutorial.Menu.SetActive (true);
//			OBTutorial.shop.SetActive (true);
//
//			PlayerPrefs.SetInt ("TotalDoller",100);
//			PlayerPrefs.SetInt ("TotalMedal",100);
//
//		}





		OBLevelselection.LoadingSlder = new Slider[OBLevelselection.LevelSelectionO.Length];
		if(!PlayerPrefs.HasKey("Total_unlock_levels"))
			PlayerPrefs.SetInt("Total_unlock_levels",1);

		total_level_unlock=PlayerPrefs.GetInt("Total_unlock_levels");

		//total_level_unlock = 5;
		int abc=0;


		////////////////////// Level selsection  ///////////
		for (abc = 0; abc <OBLevelselection.LevelSelectionO.Length; abc++) {

			OBLevelselection.LevelSelectionO [abc].transform.Find ("LevelName").GetComponent<Text> ().text = OBLevelselection.info.MissionName[abc];
			OBLevelselection.LevelSelectionO [abc].transform.Find ("TargetTask").GetComponent<Text> ().text = OBLevelselection.info.MissionTask[abc];
			OBLevelselection.LoadingSlder [abc] = OBLevelselection.LevelSelectionO [abc].transform.Find ("Slider").GetComponent<Slider> ();
			OBLevelselection.LoadingSlder [abc].gameObject.SetActive(false);



			if (!PlayerPrefs.HasKey ("Star " + abc)) {

				PlayerPrefs.SetInt ("Star "+abc,Random.Range(2,3));
			}


			if (abc >= total_level_unlock) {
				OBLevelselection.LevelSelectionO [abc].transform.Find ("Lock").gameObject.SetActive(true);
			

				OBLevelselection.LevelSelectionO [abc].transform.Find ("Stars").GetComponent<Image>().sprite=OBLevelselection.Star[0];


			} else {
				OBLevelselection.LevelSelectionO [abc].transform.Find ("Stars").GetComponent<Image>().sprite=OBLevelselection.Star[PlayerPrefs.GetInt("Star "+abc)];
				OBLevelselection.LevelSelectionO [abc].transform.Find ("Lock").gameObject.SetActive(false);
			}

		}

		//OBLevelselection.LoadingSlder [0].gameObject.SetActive(false);
		//OBLevelselection.LoadingSlder [2].gameObject.SetActive(false);

		////////////////////shop//////////////////////
		PlayerPrefs.SetInt ("IsGunBuyed" + 0,1);








		//PlayerPrefs.SetInt ("TotalDoller", 550);
		//PlayerPrefs.SetInt ("TotalMedal", 500);
		PlayerPref.TotalDoller = PlayerPrefs.GetInt ("TotalDoller");
		PlayerPref.TotalMedal = PlayerPrefs.GetInt ("TotalMedal");
		TotalArmor = PlayerPrefs.GetInt ("TotalArmor");
		TotalGrenade = PlayerPrefs.GetInt ("TotalGarnade");








		defaultvaluesset ();


		//Open_Waapon ();



		OBMenu.TxtCash.text = PlayerPref.TotalDoller+"";
		OBMenu.TxtMedal.text = PlayerPref.TotalMedal+"";



		OBQuest.TxtCash.text=PlayerPref.TotalDoller+"";
		OBQuest.TxtMedal.text = PlayerPref.TotalMedal+"";



		if (!PlayerPrefs.HasKey ("Primary")) {

			PlayerPrefs.SetInt ("Primary",0);
			PlayerPrefs.SetInt ("Secandary",1);
		}
		//PlayerPrefs.SetInt ("Primary", 0);
	//	PlayerPrefs.SetInt ("Secandary", 1);

		PlayerPref.primarygun = PlayerPrefs.GetInt ("Primary");
		PlayerPref.secondarygun = PlayerPrefs.GetInt ("Secandary");

	}
	void Update () {
//		if (Input.GetKeyUp(KeyCode.Escape))
//		{
//			if (Application.platform == RuntimePlatform.Android)
//			{
//				Exit_window.SetActive (true);
//			}
//			else
//			{
//				Application.Quit();
//			}
//		}
	}


	public static int Ads_fre=4;



	public void ShowInterStitial()
	{


		if (Ads_fre >= 4) {
			Ads_fre = 1;
			GameObject.Find ("Ads").GetComponent <Adss>().showInterstitial ();
		} else {
			Ads_fre++;
		}


	}






	public void exitGame()
	{
		Application.Quit ();
	}
	public void  openurl(string url)
	{
		Application.OpenURL (url);
	}
	private void defaultvaluesset()
	{


		PlayerPrefs.SetInt("IsGunBuyed"+0,1);
		PlayerPrefs.SetInt("IsGunBuyed"+1,1);
		int abc;
		for(abc=0;abc<OBWeapon.Gun.Length;abc++)
		{
			if (PlayerPrefs.GetInt ("IsGunBuyed"+abc) == 1) {


				PlayerPrefs.SetInt ("upgrade" + abc,1);
				//PlayerPrefs.SetInt("IsGunBuyed"+abc,0);
			}




		

			////////////////////////for set default

			//PlayerPrefs.SetInt ("PlusRange" + abc, 0);
			//PlayerPrefs.SetInt ("PlusDamage" + abc, 0);
			//PlayerPrefs.SetInt ("PlusAccuracy" + abc, 0);
		}


	
	}
	public void BWeapon()
	{
		CurrentGun=OBWeapon.Gun[Gun_Num];
		CurrentGun.SetActive (true);


		OBWeapon.slRange.value=OBWeapon.range[Gun_Num];
		OBWeapon.slDamage.value=OBWeapon.damage[Gun_Num];
		OBWeapon.slAccuracy.value=OBWeapon.accuracy[Gun_Num];
	}


	private GameObject Turotial_primary_gun1;
	private GameObject Turotial_wseconady_gun1;
	private GameObject Turotial_primary_gun2;
	private GameObject Turotial_wseconady_gun2;
	private GameObject Tutorial_Lock_gun1;
	private GameObject Tutorial_Lock_gun2;
	private GameObject Tutorial_price_gun1;
	private GameObject Tutorial_price_gun2;


	public void Open_Waapon()
	{



		Gun_Num = 0;
		WLock = new GameObject[OBWeapon.GunPanel.Length];
		WPrimary = new GameObject[OBWeapon.GunPanel.Length];
		WSeconary = new GameObject[OBWeapon.GunPanel.Length];
		WPrice = new GameObject[OBWeapon.GunPanel.Length];
		WTextPrice = new GameObject[OBWeapon.GunPanel.Length];




		for (int i = 0; i < OBWeapon.GunPanel.Length; i++) {

			WLock [i] = OBWeapon.GunPanel[i].gameObject.transform.Find ("lock").gameObject;
			WPrimary [i] = OBWeapon.GunPanel[i].transform.Find ("primary").gameObject;
			WSeconary [i] = OBWeapon.GunPanel[i].transform.Find ("secondary").gameObject;
			WPrice [i] = OBWeapon.GunPanel[i].transform.Find ("price").gameObject;
			WTextPrice [i] = WPrice[i].transform.Find ("Text").gameObject;





			if (PlayerPref.primarygun == Gun_Num) {

				OBWeapon.primary.GetComponent<Image> ().sprite = OBWeapon.Select_Pr_Sec;
				OBWeapon.secondary.GetComponent<Image> ().sprite = OBWeapon.UnSelect_Pr_Sec;

			} else if (PlayerPref.secondarygun == Gun_Num) {
				OBWeapon.primary.GetComponent<Image> ().sprite = OBWeapon.UnSelect_Pr_Sec;
				OBWeapon.secondary.GetComponent<Image> ().sprite = OBWeapon.Select_Pr_Sec;



			} else if (PlayerPref.secondarygun != Gun_Num &&PlayerPref.primarygun != Gun_Num){

				OBWeapon.primary.GetComponent<Image> ().sprite = OBWeapon.UnSelect_Pr_Sec;
				OBWeapon.secondary.GetComponent<Image> ().sprite = OBWeapon.UnSelect_Pr_Sec;
			}
		}

		/////////////////////Turorial////////////////////////////////////


		Tutorial_Lock_gun1 = WLock[0];
		Tutorial_Lock_gun2 = WLock[1];
		Tutorial_price_gun1= WPrice [0];
		Tutorial_price_gun2=WPrice [1];

			
		//OBMenu.Gun_modal.SetActive (true);


		CurrentGun=OBWeapon.Gun[0];
		CurrentGun.SetActive (true);

		OBWeapon.TxtTotalDaller.text = "" + PlayerPref.TotalDoller;
		OBWeapon.TxtTotalMedal.text = "" + PlayerPref.TotalMedal;
		OBWeapon.TxtTotalArmor.text = "" + TotalArmor;
		OBWeapon.TxtTotalGarnade.text = "" + TotalGrenade;
		//////////title set
		OBWeapon.TxtGunName.text = OBWeapon.GunName[Gun_Num];
		OBWeapon.CGarnade.SetActive (false);
		OBWeapon.CArmor.SetActive (false);

		///Gun show
		//CurrentGun=OBWeapon.Gun[Gun_Num];
		//CurrentGun.SetActive (true);


		//////slider show/////////////////////////////////
		OBWeapon.slRange.value=OBWeapon.range[Gun_Num];
		OBWeapon.slDamage.value=OBWeapon.damage[Gun_Num];
		OBWeapon.slAccuracy.value = OBWeapon.accuracy [Gun_Num];


		OBWeapon.slUpgRange.value=OBWeapon.upgRange[Gun_Num];
		OBWeapon.slUpgDamage.value=OBWeapon.upgDamage[Gun_Num];
		OBWeapon.slUpgAccuracy.value = OBWeapon.upgAccuracy [Gun_Num];

		PlayerPrefs.SetInt ("IsGunBuyed"+0,1);

		WPrimary [PlayerPref.primarygun].SetActive (true);
		WSeconary [PlayerPref.secondarygun].SetActive (true);

		///////////////////////////////////////////////////////////////
		///////////////   set All weapon property in Gun list//////////
		/// ///////////////////////////////////////////////////////////
		for (int abc = 0; abc < OBWeapon.Gun.Length; abc++) {





			//WPrimary[abc].SetActive (false);
			//WSeconary[abc].SetActive (false);

			if (PlayerPrefs.GetInt ("IsGunBuyed"+abc) == 0) {
				IsGunBuyed = false;

				WLock[abc].SetActive (true);
				WPrice[abc].SetActive (true);

				////////////upgrade//////////////
				OBWeapon.CUpdrage [0].SetActive (true);
				CurrentUpgradeGun_Level = OBWeapon.CUpdrage [1];
			     

			} else {
				IsGunBuyed = true;


				OBWeapon.Buy.SetActive (false);
				WLock[abc].SetActive (false);
				WPrice [abc].SetActive (false);



				OBWeapon.CUpdrage [PlayerPrefs.GetInt ("upgrade" + Gun_Num)].SetActive (true);
				CurrentUpgradeGun_Level = OBWeapon.CUpdrage [PlayerPrefs.GetInt ("upgrade" + Gun_Num)];

				OBWeapon.CTxtupgradePrice.text = OBWeapon.upgradePrice [PlayerPrefs.GetInt ("upgrade" + Gun_Num)]+"";
			}


			WTextPrice[abc].GetComponent<Text>().text=OBWeapon.GunPrice[abc].ToString();




		}


	
		//////////////////show updrage buttom in c field
		if (PlayerPrefs.GetInt ("upgrade" + Gun_Num) <= 3)
			OBWeapon.upgrade.SetActive (true);
		else
			OBWeapon.upgrade.SetActive (false);











		OBWeapon.primary.SetActive (true);
		OBWeapon.secondary.SetActive (true);




		OBWeapon.BtnOtherItem.SetActive (false);
		OBWeapon.BtnGuns.SetActive (true);





		if (!PlayerPrefs.HasKey ("TutotialComplete")) {

			OBWeapon.primary.SetActive (false);
			OBWeapon.secondary.SetActive (false);


			OBWeapon.BtnOtherItem.SetActive (false);
			OBWeapon.BtnGuns.SetActive (false);

			//OBWeapon.Buy.SetActive(true);
			//OBWeapon.b

			WPrimary [0].SetActive (false);
			WSeconary [0].SetActive (false);

			WPrimary [1].SetActive (false);
			WSeconary [1].SetActive (false);

			WLock[0].SetActive (true);
			WPrice[0].SetActive (true);

			WLock[1].SetActive (true);
			WPrice[1].SetActive (true);


			OBWeapon.primary.GetComponent<Image> ().sprite = OBWeapon.Select_Pr_Sec;
			OBWeapon.secondary.GetComponent<Image> ().sprite = OBWeapon.UnSelect_Pr_Sec;
		}



	}



	public void Tutorial_Gun1()
	{





			animation_number (PlayerPref.TotalDoller, (PlayerPref.TotalDoller - 100), "shopCashAnaimation");


		PlayerPref.TotalDoller = PlayerPref.TotalDoller - 100;


		PlayerPrefs.SetInt ("TotalDoller",PlayerPref.TotalDoller);
	}


	public void Tutorial_Gun2()
	{

		OBWeapon.primary.GetComponent<Image> ().sprite = OBWeapon.UnSelect_Pr_Sec;
		OBWeapon.secondary.GetComponent<Image> ().sprite = OBWeapon.Select_Pr_Sec;
		animation_number (PlayerPref.TotalMedal,(PlayerPref.TotalMedal - 100),"shopMedalAnaimation");


		PlayerPref.TotalMedal = PlayerPref.TotalMedal - 100;

		PlayerPrefs.SetInt ("TotalMedal",PlayerPref.TotalMedal);
	}
	public void SelectGun (int Gunno)
	{
		Gun_Num = Gunno;

		CurrentGun.SetActive (false);
		CurrentGun=OBWeapon.Gun[Gun_Num];
		CurrentGun.SetActive (true);


		if (PlayerPref.primarygun == Gun_Num) {

			OBWeapon.primary.GetComponent<Image> ().sprite = OBWeapon.Select_Pr_Sec;
			OBWeapon.secondary.GetComponent<Image> ().sprite = OBWeapon.UnSelect_Pr_Sec;
		} else if (PlayerPref.secondarygun == Gun_Num) {
			OBWeapon.primary.GetComponent<Image> ().sprite = OBWeapon.UnSelect_Pr_Sec;
			OBWeapon.secondary.GetComponent<Image> ().sprite = OBWeapon.Select_Pr_Sec;
		} else if (PlayerPref.secondarygun != Gun_Num &&PlayerPref.primarygun != Gun_Num){

			OBWeapon.primary.GetComponent<Image> ().sprite = OBWeapon.UnSelect_Pr_Sec;
			OBWeapon.secondary.GetComponent<Image> ().sprite = OBWeapon.UnSelect_Pr_Sec;
		}


		//////slider show
		OBWeapon.slRange.value=OBWeapon.range[Gun_Num]+PlayerPrefs.GetInt("PlusRange"+Gun_Num);
		OBWeapon.slDamage.value=OBWeapon.damage[Gun_Num]+PlayerPrefs.GetInt("PlusDamage"+Gun_Num);
		OBWeapon.slAccuracy.value = OBWeapon.accuracy [Gun_Num]+PlayerPrefs.GetInt("PlusAccuracy"+Gun_Num);


		OBWeapon.slUpgRange.value=OBWeapon.upgRange[Gun_Num];
		OBWeapon.slUpgDamage.value=OBWeapon.upgDamage[Gun_Num];
		OBWeapon.slUpgAccuracy.value = OBWeapon.upgAccuracy [Gun_Num];
        OBWeapon.TxtGunName.text = OBWeapon.GunName[Gun_Num];



		//////show sliders Gun
		OBWeapon.CSliders.SetActive (true);




		/////////////////////////////////////////////////////////////////////////
		//////////////////////////check weather gun is buy or not/////////////////
		//////////////////////////////////////////////////////////////////////////

		if (PlayerPrefs.GetInt("IsGunBuyed"+Gun_Num) == 0) {
			IsGunBuyed = false;

			OBWeapon.Buy.SetActive (true);
			OBWeapon.upgrade.SetActive (false);

			OBWeapon.primary.SetActive (false);
			OBWeapon.secondary.SetActive (false);


			OBWeapon.txtCDollerBuy.text=OBWeapon.GunPrice[Gun_Num]+"";
			OBWeapon.TxtCMedalUpgrade.text=""+50;



			CurrentUpgradeGun_Level.SetActive (false);
			OBWeapon.CUpdrage [0].SetActive (true);
			CurrentUpgradeGun_Level = OBWeapon.CUpdrage [0];
			OBWeapon.CTxtupgradePrice.text = OBWeapon.upgradePrice [PlayerPrefs.GetInt ("upgrade" + Gun_Num)]+"";


			//////////////// check  buyed by doller or medal 
			if(OBWeapon.IsBuyedByDoller[Gun_Num])
			{
				OBWeapon.CMedal.SetActive (false);
				OBWeapon.CDoller.SetActive(true);
			}
			else
			{
				OBWeapon.CMedal.SetActive (true);
				OBWeapon.CDoller.SetActive(false);
			}


		} else {
			IsGunBuyed = true;


			OBWeapon.Buy.SetActive (false);



			if (PlayerPrefs.GetInt ("upgrade" + Gun_Num) <= 3)
				OBWeapon.upgrade.SetActive (true);
			else
				OBWeapon.upgrade.SetActive (false);


			OBWeapon.primary.SetActive (true);
			OBWeapon.secondary.SetActive (true);


			CurrentUpgradeGun_Level.SetActive (false);
			OBWeapon.CUpdrage [PlayerPrefs.GetInt ("upgrade" + Gun_Num)].SetActive (true);
			CurrentUpgradeGun_Level = OBWeapon.CUpdrage [PlayerPrefs.GetInt ("upgrade" + Gun_Num)];
			OBWeapon.CTxtupgradePrice.text = OBWeapon.upgradePrice [PlayerPrefs.GetInt ("upgrade" + Gun_Num)]+"";

		

		}




		OBWeapon.CArmor.SetActive (false);
		OBWeapon.CGarnade.SetActive (false);



		OBWeapon.BtnOtherItem.SetActive (false);
		OBWeapon.BtnGuns.SetActive (true);

	}
	public void Buy_Gun()
	{


		PlayerPref.TotalDoller = PlayerPrefs.GetInt ("TotalDoller");
		PlayerPref.TotalMedal = PlayerPrefs.GetInt ("TotalMedal");
		GameObject ChildAds;
		ChildAds = OBWeapon.LOfMondy.transform.Find ("Panel").gameObject;
		ChildAds.transform.Find ("Cash").gameObject.SetActive(false);
		ChildAds.transform.Find ("Medal").gameObject.SetActive(false);
		ChildAds.transform.Find ("Grenade").gameObject.SetActive(false);
		ChildAds.transform.Find ("Armor").gameObject.SetActive(false);


		ChildAds.transform.Find ("Cash_withoutnet").gameObject.SetActive(false);
		ChildAds.transform.Find ("Medal_withoutnet").gameObject.SetActive(false);
		ChildAds.transform.Find ("Grenade_withoutnet").gameObject.SetActive(false);
		ChildAds.transform.Find ("Armor_withoutnet").gameObject.SetActive(false);


		Transform tempgo;
		//////////////////////////buy by doller
		if (OBWeapon.IsBuyedByDoller [Gun_Num]) {

			//   can buy gun
			if (PlayerPref.TotalDoller >= OBWeapon.GunPrice [Gun_Num]) {



				OBWeapon.SWantoBuyGun.SetActive (true);


				if (Application.internetReachability == NetworkReachability.NotReachable) {

					tempgo=	OBWeapon.SWantoBuyGun.transform.Find ("Panel");
					tempgo.transform.Find ("ADS").GetComponent<Image> ().color = ColorDark;
					tempgo.transform.Find ("ADS").GetComponent<Button> ().enabled = false;
					tempgo = tempgo.Find ("ADS");
					tempgo.transform.Find ("icon").GetComponent<Image> ().color = ColorLowAlpha;
				}


			} else {


				// lack of money



				if (Application.internetReachability == NetworkReachability.NotReachable) {

					ChildAds.transform.Find ("Cash_withoutnet").gameObject.SetActive(true);

				} else {

					ChildAds.transform.Find ("Cash").gameObject.SetActive(true);

				}






				OBWeapon.LOfMondy.SetActive (true);


			}
		           //////////////buy by model/////////////
		} else {





			if (PlayerPref.TotalMedal >= OBWeapon.GunPrice [Gun_Num]) {



				OBWeapon.SWantoBuyGun.SetActive (true);


			} else {



				if (Application.internetReachability == NetworkReachability.NotReachable) {

					ChildAds.transform.Find ("Medal_withoutnet").gameObject.SetActive(true);

				} else {

					ChildAds.transform.Find ("Medal").gameObject.SetActive(true);

				}

				OBWeapon.LOfMondy.SetActive (true);


			}


		}

	}


	public Image sprt;
	public void Buy_OtherItem()
	{



		PlayerPref.TotalDoller = PlayerPrefs.GetInt ("TotalDoller");
		PlayerPref.TotalMedal = PlayerPrefs.GetInt ("TotalMedal");




		GameObject ChildAds;
		ChildAds = OBWeapon.SWantoBuyOtherItem.transform.Find ("Panel").gameObject;
		ChildAds.transform.Find ("Grenade").gameObject.SetActive(false);
		ChildAds.transform.Find ("Armor").gameObject.SetActive(false);
		ChildAds.transform.Find ("Grenade_withoutnet").gameObject.SetActive(false);
		ChildAds.transform.Find ("Armor_withoutnet").gameObject.SetActive(false);




		GameObject LChildAds;
		LChildAds = OBWeapon.LOfMondy.transform.Find ("Panel").gameObject;
		LChildAds.transform.Find ("Cash").gameObject.SetActive(false);
		LChildAds.transform.Find ("Medal").gameObject.SetActive(false);
		LChildAds.transform.Find ("Grenade").gameObject.SetActive(false);
		LChildAds.transform.Find ("Armor").gameObject.SetActive(false);


		LChildAds.transform.Find ("Cash_withoutnet").gameObject.SetActive(false);
		LChildAds.transform.Find ("Medal_withoutnet").gameObject.SetActive(false);
		LChildAds.transform.Find ("Grenade_withoutnet").gameObject.SetActive(false);
		LChildAds.transform.Find ("Armor_withoutnet").gameObject.SetActive(false);




		if (otheritemtype == "grenade") {


			if (PlayerPref.TotalDoller >= OBWeapon.grenadePrice) {



				OBWeapon.SWantoBuyOtherItem.SetActive (true);

				if (Application.internetReachability == NetworkReachability.NotReachable) {

					ChildAds.transform.Find ("Grenade_withoutnet").gameObject.SetActive(true);

				} else {

					ChildAds.transform.Find ("Grenade").gameObject.SetActive(true);

				}




			} else {





				if (Application.internetReachability == NetworkReachability.NotReachable) {

					LChildAds.transform.Find ("Grenade_withoutnet").gameObject.SetActive(true);

				} else {

					LChildAds.transform.Find ("Grenade").gameObject.SetActive(true);

				}

				OBWeapon.LOfMondy.SetActive (true);


			}

		}




		if (otheritemtype == "armor") {


			if (PlayerPref.TotalDoller >= OBWeapon.grenadePrice) {



				OBWeapon.SWantoBuyOtherItem.SetActive (true);


				if (Application.internetReachability == NetworkReachability.NotReachable) {

					ChildAds.transform.Find ("Armor_withoutnet").gameObject.SetActive(true);

				} else {

					ChildAds.transform.Find ("Armor").gameObject.SetActive(true);

				}

			} else {
				
				if (Application.internetReachability == NetworkReachability.NotReachable) {

					LChildAds.transform.Find ("Armor_withoutnet").gameObject.SetActive(true);

				} else {

					LChildAds.transform.Find ("Armor").gameObject.SetActive(true);

				}
				OBWeapon.LOfMondy.SetActive (true);


			}

		}





	

	}
	public void YesBuyGun()
	{


		PlayerPref.TotalDoller = PlayerPrefs.GetInt ("TotalDoller");
		PlayerPref.TotalMedal = PlayerPrefs.GetInt ("TotalMedal");


		//////////////////////////buy by doller
		if (OBWeapon.IsBuyedByDoller [Gun_Num]) {



			animation_number (PlayerPref.TotalDoller,(PlayerPref.TotalDoller - OBWeapon.GunPrice [Gun_Num]),"shopCashAnaimation");



			PlayerPref.TotalDoller = PlayerPref.TotalDoller - OBWeapon.GunPrice [Gun_Num];
			PlayerPrefs.SetInt ("TotalDoller",PlayerPref.TotalDoller);

			WLock [Gun_Num].SetActive (false);
			WPrice [Gun_Num].SetActive (false);


			OBWeapon.Buy.SetActive (false);
			OBWeapon.upgrade.SetActive (true);

			OBWeapon.primary.SetActive (true);
			OBWeapon.secondary.SetActive (true);



			//OBWeapon.TxtTotalDaller.text = PlayerPref.TotalDoller + "";


			OBWeapon.SWantoBuyGun.SetActive (false);


			PlayerPrefs.SetInt ("IsGunBuyed" + Gun_Num,1);



			CurrentUpgradeGun_Level.SetActive (false);
			OBWeapon.CUpdrage [PlayerPrefs.GetInt ("upgrade" + Gun_Num)].SetActive (true);
			CurrentUpgradeGun_Level = OBWeapon.CUpdrage [PlayerPrefs.GetInt ("upgrade" + Gun_Num)];


		} else {



			animation_number (PlayerPref.TotalMedal,(PlayerPref.TotalMedal - OBWeapon.GunPrice[Gun_Num]),"shopMedalAnaimation");




			PlayerPref.TotalMedal=PlayerPref.TotalMedal-OBWeapon.GunPrice[Gun_Num];
			PlayerPrefs.SetInt ("TotalMedal",PlayerPref.TotalMedal);






			WLock [Gun_Num].SetActive (false);
			WPrice [Gun_Num].SetActive (false);


			OBWeapon.Buy.SetActive (false);
			OBWeapon.upgrade.SetActive (true);

			OBWeapon.primary.SetActive (true);
			OBWeapon.secondary.SetActive (true);


			//OBWeapon.TxtTotalMedal.text = PlayerPref.TotalMedal + "";

			PlayerPrefs.SetInt ("IsGunBuyed" + Gun_Num,1);

			OBWeapon.SWantoBuyGun.SetActive (false);



			CurrentUpgradeGun_Level.SetActive (false);
			OBWeapon.CUpdrage [PlayerPrefs.GetInt ("upgrade" + Gun_Num)].SetActive (true);
			CurrentUpgradeGun_Level = OBWeapon.CUpdrage [PlayerPrefs.GetInt ("upgrade" + Gun_Num)];
		}


	}
	public void YesBuyOtherItem()
	{   


		PlayerPref.TotalDoller = PlayerPrefs.GetInt ("TotalDoller");
		PlayerPref.TotalMedal = PlayerPrefs.GetInt ("TotalMedal");


		PlayerPref.TotalArmor = PlayerPrefs.GetInt ("TotalArmor");
		PlayerPref.TotalGrenade = PlayerPrefs.GetInt ("TotalGarnade");
		
		if (otheritemtype == "grenade") {


			PlayerPref.TotalDoller = PlayerPref.TotalDoller - OBWeapon.grenadePrice;
			PlayerPrefs.SetInt ("TotalDoller",PlayerPref.TotalDoller);



			OBWeapon.TxtTotalDaller.text = PlayerPref.TotalDoller.ToString();
			OBWeapon.SWantoBuyOtherItem.SetActive (false);

			PlayerPref.TotalGrenade = PlayerPref.TotalGrenade + 1;
			PlayerPrefs.SetInt ("TotalGarnade",PlayerPref.TotalGrenade);
			OBWeapon.TxtTotalGarnade.text = PlayerPref.TotalGrenade.ToString();


		}



		if (otheritemtype == "armor") {


			PlayerPref.TotalDoller = PlayerPref.TotalDoller - OBWeapon.ArmorPrice;
			PlayerPrefs.SetInt ("TotalDoller",PlayerPref.TotalDoller);



			OBWeapon.TxtTotalDaller.text = PlayerPref.TotalDoller.ToString();
			OBWeapon.SWantoBuyOtherItem.SetActive (false);

			PlayerPref.TotalArmor = PlayerPref.TotalArmor + 1;
			PlayerPrefs.SetInt ("TotalArmor",PlayerPref.TotalArmor);
			OBWeapon.TxtTotalArmor.text = PlayerPref.TotalArmor.ToString();


		}
	}
	public void OpenLevel(int missionno)
	{
		PlayerPref.LevelNo = missionno;
		PlayerPref.MissionNo = missionno;
		//OBLevelselection.LoadingSlder[missionno].gameObject.SetActive(true);
		PlayerPref.Menu_Loading = OBLevelselection.LoadingSlder [missionno - 1];
		//OBLevelselection.LoadingSlder [missionno].gameObject.SetActive(false);
		//Application.LoadLevel ("Mission_"+missionno);
		OBLevelselection.LoadingSlder [missionno-1].gameObject.SetActive(true);
	}
	public int upgragevalue(int up, int org)
	{

		int temp =Mathf.RoundToInt(((up - org) / 3)+0.6f);
		return (int)((up - org) / 3);
	}
	public void WeaponUpgrade(int type)
	{
		
		PlayerPref.TotalDoller = PlayerPrefs.GetInt ("TotalDoller");
		PlayerPref.TotalMedal = PlayerPrefs.GetInt ("TotalMedal");


		OBWeapon.CTxtupgradePrice.text = OBWeapon.upgradePrice [PlayerPrefs.GetInt ("upgrade" + Gun_Num)]+"";



		GameObject LChildAds;
		LChildAds = OBWeapon.LOfMondy.transform.Find ("Panel").gameObject;
		LChildAds.transform.Find ("Cash").gameObject.SetActive(false);
		LChildAds.transform.Find ("Medal").gameObject.SetActive(false);
		LChildAds.transform.Find ("Grenade").gameObject.SetActive(false);
		LChildAds.transform.Find ("Armor").gameObject.SetActive(false);


		LChildAds.transform.Find ("Cash_withoutnet").gameObject.SetActive(false);
		LChildAds.transform.Find ("Medal_withoutnet").gameObject.SetActive(false);
		LChildAds.transform.Find ("Grenade_withoutnet").gameObject.SetActive(false);
		LChildAds.transform.Find ("Armor_withoutnet").gameObject.SetActive(false);




		//////////////////////////buy by doller
		if (type==1) {

			//   can buy gun
			if (PlayerPref.TotalDoller >= OBWeapon.upgradePrice [PlayerPrefs.GetInt ("upgrade" + Gun_Num)]) {



				OBWeapon.SWantoUpgradeGun.SetActive (true);


			} else {



				if (Application.internetReachability == NetworkReachability.NotReachable) {

					LChildAds.transform.Find ("Cash_withoutnet").gameObject.SetActive(true);

				} else {

					LChildAds.transform.Find ("Cash").gameObject.SetActive(true);

				}



				OBWeapon.LOfMondy.SetActive (true);


			}
				
			//////slider show
			OBWeapon.slBRange.value=OBWeapon.range[Gun_Num]+PlayerPrefs.GetInt("PlusRange"+Gun_Num);
			OBWeapon.slBDamage.value=OBWeapon.damage[Gun_Num]+PlayerPrefs.GetInt("PlusDamage"+Gun_Num);
			OBWeapon.slBAccuracy.value = OBWeapon.accuracy [Gun_Num]+PlayerPrefs.GetInt("PlusAccuracy"+Gun_Num);


			OBWeapon.slBUpgRange.value=OBWeapon.upgRange[Gun_Num];
			OBWeapon.slBUpgDamage.value=OBWeapon.upgDamage[Gun_Num];
			OBWeapon.slBUpgAccuracy.value = OBWeapon.upgAccuracy [Gun_Num];

			int plusrange=upgragevalue (OBWeapon.upgRange[Gun_Num],OBWeapon.range[Gun_Num]);
			int plusdemage=upgragevalue (OBWeapon.upgDamage[Gun_Num],OBWeapon.damage[Gun_Num]);
			int plusaccurcy=upgragevalue (OBWeapon.upgAccuracy [Gun_Num],OBWeapon.accuracy [Gun_Num]);


			plus_range=plusrange*(PlayerPrefs.GetInt ("upgrade" + Gun_Num));
			plus_demage=plusdemage*(PlayerPrefs.GetInt ("upgrade" + Gun_Num));
			plus_accuracy=plusaccurcy*(PlayerPrefs.GetInt ("upgrade" + Gun_Num));




			OBWeapon.slBPlusRange.value=OBWeapon.range[Gun_Num]+plusrange*(PlayerPrefs.GetInt ("upgrade" + Gun_Num));
			OBWeapon.slBPlusDamage.value=OBWeapon.damage[Gun_Num]+plusdemage*(PlayerPrefs.GetInt ("upgrade" + Gun_Num));
			OBWeapon.slBPlusAccuracy.value = OBWeapon.accuracy [Gun_Num]+plusaccurcy*(PlayerPrefs.GetInt ("upgrade" + Gun_Num));





			//OBWeapon.slBPlusRange.value=


			//////////////buy by model/////////////
		} else  if(type==2) {





			if (PlayerPref.TotalMedal >= OBWeapon.GunPrice [Gun_Num]) {



				OBWeapon.SWantoBuyGun.SetActive (true);


			} else {



				if (Application.internetReachability == NetworkReachability.NotReachable) {

					LChildAds.transform.Find ("Medal_withoutnet").gameObject.SetActive(true);

				} else {

					LChildAds.transform.Find ("Medal").gameObject.SetActive(true);

				}


				OBWeapon.LOfMondy.SetActive (true);


			}


		}

	}

	private string itemtype;

	public void ItemUpgrade()
	{



		GameObject LChildAds;
		LChildAds = OBWeapon.LOfMondy.transform.Find ("Panel").gameObject;
		LChildAds.transform.Find ("Cash").gameObject.SetActive(false);
		LChildAds.transform.Find ("Medal").gameObject.SetActive(false);
		LChildAds.transform.Find ("Grenade").gameObject.SetActive(false);
		LChildAds.transform.Find ("Armor").gameObject.SetActive(false);


		LChildAds.transform.Find ("Cash_withoutnet").gameObject.SetActive(false);
		LChildAds.transform.Find ("Medal_withoutnet").gameObject.SetActive(false);
		LChildAds.transform.Find ("Grenade_withoutnet").gameObject.SetActive(false);
		LChildAds.transform.Find ("Armor_withoutnet").gameObject.SetActive(false);




		if (PlayerPref.TotalMedal >= OBWeapon.OtherItemPrice[PlayerPrefs.GetInt ("upgrade" + itemtype)]) {






			OBWeapon.SWantoUpgradeItem.SetActive (true);


			GameObject ChildAds;
			ChildAds=OBWeapon.SWantoUpgradeItem.transform.Find ("Panel").gameObject;
			ChildAds.transform.Find ("ADS_withoutnet").gameObject.SetActive(false);
			ChildAds.transform.Find ("ADS").gameObject.SetActive(false);


			if (Application.internetReachability == NetworkReachability.NotReachable) {

				ChildAds.transform.Find ("ADS_withoutnet").gameObject.SetActive(true);

			} else {

				ChildAds.transform.Find ("ADS").gameObject.SetActive(true);

			}




		} else {


			if (Application.internetReachability == NetworkReachability.NotReachable) {

				LChildAds.transform.Find ("Medal_withoutnet").gameObject.SetActive(true);

			} else {

				LChildAds.transform.Find ("Medal").gameObject.SetActive(true);

			}




			OBWeapon.LOfMondy.SetActive (true);


		}
			

	}


	public void YesUpgradeItem()
	{
		PlayerPref.TotalDoller = PlayerPrefs.GetInt ("TotalDoller");
		PlayerPref.TotalMedal = PlayerPrefs.GetInt ("TotalMedal");





		animation_number (PlayerPref.TotalMedal,(PlayerPref.TotalMedal - OBWeapon.OtherItemPrice[PlayerPrefs.GetInt ("upgrade" + itemtype)]),"shopMedalAnaimation");



		PlayerPref.TotalMedal=PlayerPref.TotalMedal-OBWeapon.OtherItemPrice[PlayerPrefs.GetInt ("upgrade" + itemtype)];
		PlayerPrefs.SetInt ("TotalMedal",PlayerPref.TotalMedal);



		int updragelevel = PlayerPrefs.GetInt ("upgrade" + itemtype)+1;
		PlayerPrefs.SetInt ("upgrade" + itemtype,updragelevel);


		if (PlayerPrefs.GetInt ("upgrade" + itemtype) <= 3)
			OBWeapon.ItemUpgrade.SetActive (true);
		else
			OBWeapon.ItemUpgrade.SetActive (false);


		CurrentUpgradeGun_Level.SetActive (false);



		OBWeapon.CUpdrage [PlayerPrefs.GetInt ("upgrade" + itemtype)].SetActive (true);
		CurrentUpgradeGun_Level = OBWeapon.CUpdrage [PlayerPrefs.GetInt ("upgrade" + itemtype)];
		OBWeapon.CTxtupgradePrice.text = OBWeapon.upgradePrice [PlayerPrefs.GetInt ("upgrade" + itemtype)].ToString();

		OBWeapon.SWantoUpgradeItem.SetActive (false);


		OBWeapon.ItemUpgrade.transform.Find ("price").GetComponent<Text> ().text = OBWeapon.OtherItemPrice[PlayerPrefs.GetInt ("upgrade" + itemtype)]+"";

	}
	public void YesUpdrage(int type)
	{

		PlayerPref.TotalDoller = PlayerPrefs.GetInt ("TotalDoller");
		PlayerPref.TotalMedal = PlayerPrefs.GetInt ("TotalMedal");

		if (type == 1) {





			//////slider show
			OBWeapon.slBRange.value=OBWeapon.range[Gun_Num]+PlayerPrefs.GetInt("PlusRange"+Gun_Num);
			OBWeapon.slBDamage.value=OBWeapon.damage[Gun_Num]+PlayerPrefs.GetInt("PlusDamage"+Gun_Num);
			OBWeapon.slBAccuracy.value = OBWeapon.accuracy [Gun_Num]+PlayerPrefs.GetInt("PlusAccuracy"+Gun_Num);


			OBWeapon.slBUpgRange.value=OBWeapon.upgRange[Gun_Num];
			OBWeapon.slBUpgDamage.value=OBWeapon.upgDamage[Gun_Num];
			OBWeapon.slBUpgAccuracy.value = OBWeapon.upgAccuracy [Gun_Num];






			PlayerPrefs.SetInt("PlusRange"+Gun_Num,plus_range);
			PlayerPrefs.SetInt("PlusDamage"+Gun_Num,plus_demage);
			PlayerPrefs.SetInt("PlusAccuracy"+Gun_Num,plus_accuracy);




			OBWeapon.slRange.value=OBWeapon.range[Gun_Num]+PlayerPrefs.GetInt("PlusRange"+Gun_Num);
			OBWeapon.slDamage.value=OBWeapon.damage[Gun_Num]+PlayerPrefs.GetInt("PlusDamage"+Gun_Num);
			OBWeapon.slAccuracy.value = OBWeapon.accuracy [Gun_Num]+PlayerPrefs.GetInt("PlusAccuracy"+Gun_Num);



			animation_number (PlayerPref.TotalDoller,(PlayerPref.TotalDoller - OBWeapon.upgradePrice [PlayerPrefs.GetInt ("upgrade" + Gun_Num)]),"shopCashAnaimation");


			PlayerPref.TotalDoller = PlayerPref.TotalDoller - OBWeapon.upgradePrice [PlayerPrefs.GetInt ("upgrade" + Gun_Num)];
			PlayerPrefs.SetInt ("TotalDoller",PlayerPref.TotalDoller);


		//	OBWeapon.TxtTotalDaller.text = PlayerPref.TotalDoller + "";

			int updragelevel = PlayerPrefs.GetInt ("upgrade" + Gun_Num)+1;
			PlayerPrefs.SetInt ("upgrade" + Gun_Num,updragelevel);


			if (PlayerPrefs.GetInt ("upgrade" + Gun_Num) <= 3)
				OBWeapon.upgrade.SetActive (true);
			else
				OBWeapon.upgrade.SetActive (false);



			CurrentUpgradeGun_Level.SetActive (false);
			OBWeapon.CUpdrage [PlayerPrefs.GetInt ("upgrade" + Gun_Num)].SetActive (true);
			CurrentUpgradeGun_Level = OBWeapon.CUpdrage [PlayerPrefs.GetInt ("upgrade" + Gun_Num)];
			OBWeapon.CTxtupgradePrice.text = OBWeapon.upgradePrice [PlayerPrefs.GetInt ("upgrade" + Gun_Num)]+"";





			OBWeapon.SWantoUpgradeGun.SetActive (false);













		} else if (type == 2) {
		} else {
		}




	


		
	}
	public void openOtherItem(string type)
	{


		if (!PlayerPrefs.HasKey ("upgrade" + "grenade")) {
			PlayerPrefs.SetInt ("upgrade" + "grenade",1);
			PlayerPrefs.SetInt ("upgrade" + "armor",1);
		}

//
//		PlayerPrefs.SetInt ("upgrade" + "grenade",1);
//		PlayerPrefs.SetInt ("upgrade" + "armor",1);

		itemtype = type;
		otheritem = type;
		otheritemtype = type;





		if (PlayerPrefs.GetInt ("upgrade" + itemtype) <= 3)
			OBWeapon.ItemUpgrade.SetActive (true);
		else
			OBWeapon.ItemUpgrade.SetActive (false);

		OBWeapon.ItemUpgrade.transform.Find ("price").GetComponent<Text> ().text =OBWeapon.OtherItemPrice[PlayerPrefs.GetInt ("upgrade" + itemtype)]+"";

		CurrentUpgradeGun_Level.SetActive (false);
		OBWeapon.CUpdrage [PlayerPrefs.GetInt ("upgrade" + itemtype)].SetActive (true);
		CurrentUpgradeGun_Level = OBWeapon.CUpdrage [PlayerPrefs.GetInt ("upgrade" + itemtype)];
		OBWeapon.CTxtupgradePrice.text = OBWeapon.upgradePrice [PlayerPrefs.GetInt ("upgrade" + itemtype)]+"";



		if (type == "grenade") {
			CurrentGun.SetActive (false);
			OBWeapon.TxtGunName.text = "GRENADE";

			OBWeapon.CSliders.SetActive (false);


			OBWeapon.primary.SetActive (false);
			OBWeapon.secondary.SetActive (false);

			OBWeapon.CArmor.SetActive (false);
			OBWeapon.CGarnade.SetActive (true);


			OBWeapon.BtnOtherItem.SetActive (true);
			OBWeapon.BtnGuns.SetActive (false);





		} else if (type == "armor") {


			CurrentGun.SetActive (false);
			OBWeapon.TxtGunName.text = "ARMOR";

			OBWeapon.CSliders.SetActive (false);


			OBWeapon.primary.SetActive (false);
			OBWeapon.secondary.SetActive (false);

			OBWeapon.CArmor.SetActive (true);
			OBWeapon.CGarnade.SetActive (false);


			OBWeapon.BtnOtherItem.SetActive (true);
			OBWeapon.BtnGuns.SetActive (false);

		}


		

	}
	public void MenutoShop()
	{
		//OBMenu.Gun_modal.SetActive (true);
	}
	public void ShoptoMenu()
	{
		CurrentGun.SetActive (false);
		//OBMenu.Gun_modal.SetActive (false);
		OBMenu.TxtCash.text = PlayerPref.TotalDoller+"";
		OBMenu.TxtMedal.text = PlayerPref.TotalMedal+"";
	}
	public void ShoptoStores()
	{
		///OBMenu.Gun_modal.SetActive (false);
		CurrentGun.SetActive (false);
	}
	public void ShareLink(string body){
		//execute the below lines if being run on a Android device
		//#if UNITY_ANDROID
		//Refernece of AndroidJavaClass class for intent
		AndroidJavaClass intentClass = new AndroidJavaClass ("android.content.Intent");
		//Refernece of AndroidJavaObject class for intent
		AndroidJavaObject intentObject = new AndroidJavaObject ("android.content.Intent");
		//call setAction method of the Intent object created
		intentObject.Call<AndroidJavaObject>("setAction", intentClass.GetStatic<string>("ACTION_SEND"));
		//set the type of sharing that is happening
		intentObject.Call<AndroidJavaObject>("setType", "text/plain");
		//add data to be passed to the other activity i.e., the data to be sent
		intentObject.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_SUBJECT"), GameName);
		intentObject.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_TEXT"), body);
		//get the current activity
		AndroidJavaClass unity = new AndroidJavaClass ("com.unity3d.player.UnityPlayer");
		AndroidJavaObject currentActivity = unity.GetStatic<AndroidJavaObject>("currentActivity");
		//start the activity by sending the intent data
		currentActivity.Call ("startActivity", intentObject);
	//	#endif

	}
	public void MenuToScore()
	{


		OBScore.TxtKill.text = PlayerPrefs.GetInt ("Total Enemies Kills In All Missions") + "";
		OBScore.TxtHeadshot.text = PlayerPrefs.GetInt ("Total HeadShot") + "";
		OBScore.TxtMedal.text = PlayerPrefs.GetInt ("TotalMedal") + "";
		OBScore.TxtCash.text = PlayerPrefs.GetInt ("TotalDoller") + "";

		float totaltime = PlayerPrefs.GetFloat("Total Time Played");

		float minutes = Mathf.Floor(totaltime / 60);
		float seconds = totaltime%60;

		OBScore.TxtTotalTime.text = string.Format("{0:00}:{1:00}", minutes, seconds);

	}
	public void Primary()
	{
		int primary = PlayerPref.primarygun;
		int secondary = PlayerPref.secondarygun;
		if (PlayerPref.primarygun != Gun_Num) {


			OBWeapon.primary.GetComponent<Image> ().sprite = OBWeapon.Select_Pr_Sec;
			OBWeapon.secondary.GetComponent<Image> ().sprite = OBWeapon.UnSelect_Pr_Sec;

			WPrimary [primary].SetActive (false);
			WSeconary [secondary].SetActive (false);

			WPrimary [Gun_Num].SetActive (true);
			WSeconary [Gun_Num].SetActive (false);





			if (PlayerPref.secondarygun == Gun_Num) {


				PlayerPref.secondarygun = primary;
				PlayerPrefs.SetInt ("Secandary", primary);
				WSeconary [primary].SetActive (true);



				PlayerPref.primarygun = Gun_Num;
				PlayerPrefs.SetInt ("Primary", Gun_Num);


				WPrimary [secondary].SetActive (true);

			} else {


				WPrimary [primary].SetActive (false);

				PlayerPref.primarygun = Gun_Num;
				PlayerPrefs.SetInt ("Primary", Gun_Num);

				WPrimary [Gun_Num].SetActive (true);

				WSeconary [secondary].SetActive (true);

			}



		}



	}
	public void Secondary()
	{
		int primary = PlayerPref.primarygun;
		int secondary = PlayerPref.secondarygun;





		if (PlayerPref.secondarygun != Gun_Num) {


			OBWeapon.primary.GetComponent<Image> ().sprite = OBWeapon.UnSelect_Pr_Sec;
			OBWeapon.secondary.GetComponent<Image> ().sprite = OBWeapon.Select_Pr_Sec;

			WPrimary [primary].SetActive (false);
			WSeconary [secondary].SetActive (false);

			WPrimary [Gun_Num].SetActive (false);
			WSeconary [Gun_Num].SetActive (true);





			if (PlayerPref.primarygun == Gun_Num) {

				PlayerPref.primarygun = secondary;
				PlayerPrefs.SetInt ("Primary", secondary);
				WPrimary [secondary].SetActive (true);
				PlayerPref.secondarygun = Gun_Num;
				PlayerPrefs.SetInt ("Secandary", Gun_Num);
				WSeconary [primary].SetActive (true);

			} else {
				
				WSeconary [secondary].SetActive (false);
				PlayerPref.secondarygun = Gun_Num;
				PlayerPrefs.SetInt ("Secandary", Gun_Num);
				WSeconary [Gun_Num].SetActive (true);
				WPrimary [primary].SetActive (true);
			}



		}
	}
	public void ResetDoler()
	{
		OBMenu.TxtCash.text = PlayerPref.TotalDoller+"";
		OBMenu.TxtMedal.text = PlayerPref.TotalMedal+"";
		OBQuest.TxtCash.text = PlayerPref.TotalDoller.ToString ();
		OBQuest.TxtMedal.text = PlayerPref.TotalMedal.ToString ();

		OBStore.TxtCash.text = PlayerPref.TotalDoller.ToString ();
		OBStore.TxtMedal.text = PlayerPref.TotalMedal.ToString ();



		OBWeapon.TxtTotalDaller.text = PlayerPref.TotalDoller.ToString ();
		OBWeapon.TxtTotalMedal.text=PlayerPref.TotalMedal.ToString ();
		OBWeapon.TxtTotalArmor.text = PlayerPref.TotalArmor.ToString ();
		OBWeapon.TxtTotalGarnade.text = PlayerPref.TotalGrenade.ToString();


	}
	public void   QuestTaskComplete(GameObject gm)
	{

		int no =(int) gm.transform.Find ("No").GetComponent<Slider> ().value;
		PlayerPrefs.SetInt ("TaskCompleted"+no,1);

		int medal1 =(int) gm.transform.Find ("Price").GetComponent<Slider> ().value;


		PlayerPref.TotalDoller = PlayerPrefs.GetInt ("TotalDoller");
		PlayerPref.TotalMedal = PlayerPrefs.GetInt ("TotalMedal");





		animation_number(PlayerPref.TotalMedal,PlayerPref.TotalMedal + medal1,"questmadal");




		PlayerPref.TotalMedal = PlayerPref.TotalMedal + medal1;
		PlayerPrefs.SetInt ("TotalMedal", PlayerPref.TotalMedal);


		OBQuest.TxtCash.text = PlayerPref.TotalDoller+"";


		PlayerPrefs.SetInt("Temp_percentage ="+no,-10*no);

		PlayerPref.TotalQuest--;
		TextTotalQuest.text = PlayerPref.TotalQuest.ToString("00") + "";

	}
	public void animation_number(int from_value,int to_value,string updatefunction)
	{
		int difference = 10;
		if (from_value < to_value)
			difference = to_value - from_value;
		else
			difference = from_value - to_value;
		counting.Play ();
		float timedifference=0.0f;

		if (difference <= 5)
			timedifference = difference * 0.1f;
		else if(difference>5&&difference<=10)
			timedifference = difference * 0.08f;
		else if(difference>10&&difference<=15)
			timedifference = difference * 0.05f;
		else if(difference>15&&difference<=50)
			timedifference = difference * 0.02f;
		else if(difference>50&&difference<=100)
			timedifference = difference * 0.01f;
		else if(difference>100&&difference<=200)
			timedifference = difference * 0.005f;
		else if(difference>200)
			timedifference = difference * 0.002f;


		//timedifference = 0.5f;
		iTween.ValueTo (gameObject, iTween.Hash ("from",from_value,"to",to_value,"time",timedifference,"onupdate",updatefunction,"oncomplete","stopsound"));
	}
	void questmadal(float newvalue)
	{
		OBQuest.TxtMedal.text = (int)newvalue+"";
		GetComponent<MM_Animation> ().QuestMedalA ();
	}
	void shopCashAnaimation(float newvalue)
	{
		OBWeapon.TxtTotalDaller.text = (int)newvalue+"";
		GetComponent<MM_Animation> ().ShopCashA();
	}
	void shopMedalAnaimation(float newvalue)
	{
		OBWeapon.TxtTotalMedal.text = (int)newvalue+"";
		GetComponent<MM_Animation> ().ShopMedalA();
	}
	void stopsound()
	{
		counting.Stop ();
	}

}
