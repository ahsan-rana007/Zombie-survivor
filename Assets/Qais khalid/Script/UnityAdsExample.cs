using UnityEngine;
using System.Collections;
using UnityEngine.Advertisements;
using UnityEngine.UI;

public class UnityAdsExample : MonoBehaviour
{


	 string gameID = "1602118";



	public GameObject RewardAds;
	public GameObject RewardAds_panal;


	void Awake()
	{


		//Debug.Log (Application.loadedLevelName);
		Advertisement.Initialize (gameID, false);
	}



	public void ShowRewardedvedioAds()
	{
		if (Advertisement.IsReady("rewardedVideo"))
		{
			var options = new ShowOptions { resultCallback = HandleShowResult };
			Advertisement.Show("rewardedVideo", options);
		}
	}

	public void showunityrewardedAds()
	{

//		if (Advertisement.IsReady("rewardedVideo"))
//		{
//			var options = new ShowOptions { resultCallback = HandleShowResult };
//			Advertisement.Show("rewardedVideo", options);
//		}


		ShowRewardedvedioAds ();

	}





	public void ShowRewardedAd(string type)
	{




		PlayerPref.RewardedBonusType = type;


		int randtemp=Random.Range (0,100)%2;


	




		if (randtemp == 1) {
			ShowRewardedvedioAds ();
		} else {


			////   if mainmenu    ///////
			/// 0

			if (type != "Playmode_Grenade" && type != "Playmode_Bullet" && type != "Playmode_Armor" && type != "Playmode_Armor" && type != "Playmode_Health") {

				if (gameObject.GetComponent<Adss> ())
					gameObject.GetComponent <Adss> ().ShowVedioAds ();
				else {
					if (GameObject.Find ("Ads").GetComponent <Adss> ())
						GameObject.Find ("Ads").GetComponent <Adss> ().ShowVedioAds ();
				}

			} else
				ShowRewardedvedioAds ();
		}


	
	}

	private void HandleShowResult(ShowResult result)
	{
		switch (result)
		{
		case ShowResult.Finished:
			ONCompleteVedioAds ();
			break;
		case ShowResult.Skipped:
			Debug.Log("The ad was skipped before reaching the end.");
			break;
		case ShowResult.Failed:
			Debug.LogError("The ad failed to be shown.");
			break;
		}
	}



	private void ONCompleteVedioAds()
	{

		switch(PlayerPref.RewardedBonusType)
		{
		case "Cash":
			RewardAds.SetActive (true);
			RewardAds_panal.SetActive (true);
			RewardAds.transform.Find ("RewardText").GetComponent<Text> ().text = "Cash + 15";
			RewardAds.transform.Find ("grenade").gameObject.SetActive (false);
			RewardAds.transform.Find ("armor").gameObject.SetActive (false);
			RewardAds.transform.Find ("medal").gameObject.SetActive (false);
			RewardAds.transform.Find ("cash").gameObject.SetActive (true);
			PlayerPref.TotalDoller = PlayerPref.TotalDoller + 15;
			PlayerPrefs.SetInt ("TotalDoller", PlayerPref.TotalDoller);
			if(gameObject.GetComponent<MM_manager> ())
			gameObject.GetComponent<MM_manager> ().ResetDoler ();
			break;

		case "Medal":
			RewardAds.SetActive (true);
			RewardAds_panal.SetActive (true);
			RewardAds.transform.Find ("RewardText").GetComponent<Text> ().text ="Medal + 3";
			RewardAds.transform.Find ("grenade").gameObject.SetActive (false);
			RewardAds.transform.Find ("armor").gameObject.SetActive (false);
			RewardAds.transform.Find ("medal").gameObject.SetActive (true);
			RewardAds.transform.Find ("cash").gameObject.SetActive (false);
			PlayerPref.TotalMedal = PlayerPref.TotalMedal + 3;
			PlayerPrefs.SetInt ("TotalMedal", PlayerPref.TotalMedal);
			if(gameObject.GetComponent<MM_manager> ())
			gameObject.GetComponent<MM_manager> ().ResetDoler ();
			break;


		case "Grenade":
			RewardAds.SetActive (true);
			RewardAds_panal.SetActive (true);
			RewardAds.transform.Find ("RewardText").GetComponent<Text> ().text ="Grenade + 1";
			RewardAds.transform.Find ("grenade").gameObject.SetActive (true);
			RewardAds.transform.Find ("armor").gameObject.SetActive (false);
			RewardAds.transform.Find ("medal").gameObject.SetActive (false);
			RewardAds.transform.Find ("cash").gameObject.SetActive (false);
			PlayerPref.TotalGrenade = PlayerPref.TotalGrenade + 1;
			PlayerPrefs.SetInt ("TotalGarnade", PlayerPref.TotalGrenade);
			if(gameObject.GetComponent<MM_manager> ())
			gameObject.GetComponent<MM_manager> ().ResetDoler ();
			break;

		case "Armor":
			RewardAds.SetActive (true);
			RewardAds_panal.SetActive (true);
			RewardAds.transform.Find ("RewardText").GetComponent<Text> ().text ="Armor + 1";
			RewardAds.transform.Find ("grenade").gameObject.SetActive (false);
			RewardAds.transform.Find ("armor").gameObject.SetActive (true);
			RewardAds.transform.Find ("medal").gameObject.SetActive (false);
			RewardAds.transform.Find ("cash").gameObject.SetActive (false);
			PlayerPref.TotalArmor = PlayerPref.TotalArmor + 1;
			PlayerPrefs.SetInt ("TotalArmor", PlayerPref.TotalArmor);
			if(gameObject.GetComponent<MM_manager> ())
			gameObject.GetComponent<MM_manager> ().ResetDoler ();
			break;



		case "Playmode_Health":
			
			gameObject.GetComponent<ExtraItemADs> ().HealthAdsByVedioAds ();
			break;


		case "Playmode_Bullet":
			gameObject.GetComponent<ExtraItemADs> ().BulletAdsByVedioAds ();
			break;

		case "Playmode_Grenade":

			PlayerPref.TotalGrenade = PlayerPref.TotalGrenade + 1;
			PlayerPrefs.SetInt ("TotalGarnade", PlayerPref.TotalGrenade);


			gameObject.GetComponent<GP_manager> ().GPMain.TxtGarnade.text = PlayerPref.TotalGrenade.ToString ();
			gameObject.GetComponent<ExtraItemADs> ().FreeGrenade_in ();
			break;

		case "Playmode_Armor":
			PlayerPref.TotalArmor = PlayerPref.TotalArmor + 1;
			PlayerPrefs.SetInt ("TotalArmor", PlayerPref.TotalArmor);
			gameObject.GetComponent<GP_manager> ().GPMain.TxtArmor.text = PlayerPref.TotalArmor.ToString ();
			gameObject.GetComponent<GP_manager> ().ArmorAdsShow ();
			break;


		case "":
			break;

		}

	}
}