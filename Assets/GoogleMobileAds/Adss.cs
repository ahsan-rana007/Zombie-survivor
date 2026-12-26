using UnityEngine;
using System.Collections;
using GoogleMobileAds.Api;
using System;
using UnityEngine.UI;
using UnityEngine.Advertisements;


public class Adss : MonoBehaviour {

	// Use this for initialization
	public GameObject RewardAds;
	public GameObject RewardAds_panal;



	[HideInInspector]
	public string BannerAdsId="YOUR_ADMOB_AD_UNIT_ID";
	[HideInInspector]
	public string InterstialAdsId="YOUR_ADMOB_AD_UNIT_ID"; 
	[HideInInspector]
	public string vedioAdsId="YOUR_ADMOB_AD_UNIT_ID";






		void OnEnable () {
	
			//RequestNativeAd ();
		    RequestBanner();
			Invoke ("RequestInterstitialAd", 0.5f);
		    Invoke ("RequestRewardBasedVideo", 1f);
		}


	private BannerView bannerView;


	private void RequestBanner()
	{


		if (PlayerPrefs.GetInt ("IsRemoveAds") == 1)
			return;

//		#if UNITY_EDITOR
//		BannerAdsId = "unused";
//		#elif UNITY_ANDROID
//		BannerAdsId = "INSERT_ANDROID_BANNER_AD_UNIT_ID_HERE";
//		#elif UNITY_IPHONE
//		BannerAdsId = "INSERT_IOS_BANNER_AD_UNIT_ID_HERE";
//		#else
//		BannerAdsId = "unexpected_platform";
//		#endif

		// Create a 320x50 banner at the top of the screen.
		bannerView = new BannerView(BannerAdsId, AdSize.Banner, AdPosition.Bottom);
		// Create an empty ad request.
		AdRequest request = new AdRequest.Builder().Build();
		// Load the banner with the request.
		bannerView.LoadAd(request);



		hide_BannerAds ();
		}


		public void show_BannerAds()
	{

		if (PlayerPrefs.GetInt ("IsRemoveAds") == 1)
			return;
		//RequestBanner ();
		bannerView.Show();
	}

		public void hide_BannerAds()
		{

		if (PlayerPrefs.GetInt ("IsRemoveAds") == 1)
			return;
		bannerView.Hide();
		}




		public NativeExpressAdView nativeExpressAdView;




		private InterstitialAd interstitial;

		private void RequestInterstitialAd()
		{

		if (PlayerPrefs.GetInt ("IsRemoveAds") == 1)
			return;
//		#if UNITY_ANDROID
//		InterstialAdsId = "INSERT_ANDROID_INTERSTITIAL_AD_UNIT_ID_HERE";
//		#elif UNITY_IPHONE
//		InterstialAdsId = "INSERT_IOS_INTERSTITIAL_AD_UNIT_ID_HERE";
//		#else
//		InterstialAdsId = "unexpected_platform";
//		#endif

		// Initialize an InterstitialAd.
		interstitial = new InterstitialAd(InterstialAdsId);
		// Create an empty ad request.
		AdRequest request = new AdRequest.Builder().Build();
		// Load the interstitial with the request.
		interstitial.LoadAd(request);
		}


			public void showInterstitial () {

		if (PlayerPrefs.GetInt ("IsRemoveAds") == 1)
			return;

				if (interstitial.IsLoaded ()) {
					interstitial.Show ();
					RequestInterstitialAd ();
				}
		
			}






		private RewardBasedVideoAd rewardBasedVideo;

		private void RequestRewardBasedVideo()
		{
//		#if UNITY_EDITOR
//		vedioAdsId = "unused";
//		#elif UNITY_ANDROID
//		vedioAdsId = "YOUR_ADMOB_AD_UNIT_ID";
//		#elif UNITY_IPHONE
//		vedioAdsId = "YOUR_ADMOB_AD_UNIT_ID";
//		#else
//		vedioAdsId = "unexpected_platform";
//		#endif

	    rewardBasedVideo = RewardBasedVideoAd.Instance;

		AdRequest request = new AdRequest.Builder().Build();
		rewardBasedVideo.LoadAd(request, vedioAdsId);

		rewardBasedVideo.OnAdLoaded += HandleOnAdLoaded;
		rewardBasedVideo.OnAdOpening += HandleOnAdOpening;
		rewardBasedVideo.OnAdClosed += HandleOnAdClose;
		rewardBasedVideo.OnAdFailedToLoad += HandleOnFailedtoload;
		rewardBasedVideo.OnAdRewarded += HandleRewardBasedVideoRewarded;
		}


		public void ShowVedioAds(){

		if (PlayerPref.IsGameOver)
			return;

		if(rewardBasedVideo!=null)
		rewardBasedVideo.Show ();
		RequestRewardBasedVideo ();
	    }

	public UnityAdsExample unityAds=null;
	
		public void HandleOnFailedtoload(object sender, EventArgs args)
		{
		//print("OnAdLoaded event received.");

		if (unityAds != null)
			unityAds.showunityrewardedAds ();
		else {
			if (gameObject.GetComponent<UnityAdsExample> ())
				gameObject.GetComponent<UnityAdsExample> ().ShowRewardedvedioAds ();
		}

		}
		public void HandleOnAdLoaded(object sender, EventArgs args)
		{
		
		}
		public void HandleOnAdOpening(object sender, EventArgs args)
		{
		print("OnAdLoaded event received.");
		//openedVideoAd = true;
		}

		public void HandleOnAdClose(object sender, EventArgs args)
		{

		}

	public void HandleRewardBasedVideoRewarded(object sender, Reward args)
	{

		print ("Qais khalid  out=   "+PlayerPref.RewardedBonusType);

		switch(PlayerPref.RewardedBonusType)
		{
		case "Cash":
			RewardAds_panal.SetActive (true);
			RewardAds.transform.Find ("RewardText").GetComponent<Text> ().text = "Cash + 15";
			RewardAds.transform.Find ("grenade").gameObject.SetActive (false);
			RewardAds.transform.Find ("armor").gameObject.SetActive (false);
			RewardAds.transform.Find ("medal").gameObject.SetActive (false);
			RewardAds.transform.Find ("cash").gameObject.SetActive (true);
			PlayerPref.TotalDoller = PlayerPref.TotalDoller + 15;
			PlayerPrefs.SetInt ("TotalDoller", PlayerPref.TotalDoller);
			gameObject.GetComponent<MM_manager> ().ResetDoler ();
			break;

		case "Medal":
			RewardAds_panal.SetActive (true);
			RewardAds.transform.Find ("RewardText").GetComponent<Text> ().text ="Medal + 3";
			RewardAds.transform.Find ("grenade").gameObject.SetActive (false);
			RewardAds.transform.Find ("armor").gameObject.SetActive (false);
			RewardAds.transform.Find ("medal").gameObject.SetActive (true);
			RewardAds.transform.Find ("cash").gameObject.SetActive (false);
			PlayerPref.TotalMedal = PlayerPref.TotalMedal + 3;
			PlayerPrefs.SetInt ("TotalMedal", PlayerPref.TotalMedal);
			gameObject.GetComponent<MM_manager> ().ResetDoler ();
			break;


		case "Grenade":
			RewardAds_panal.SetActive (true);
			RewardAds.transform.Find ("RewardText").GetComponent<Text> ().text ="Grenade + 1";
			RewardAds.transform.Find ("grenade").gameObject.SetActive (true);
			RewardAds.transform.Find ("armor").gameObject.SetActive (false);
			RewardAds.transform.Find ("medal").gameObject.SetActive (false);
			RewardAds.transform.Find ("cash").gameObject.SetActive (false);
			PlayerPref.TotalGrenade = PlayerPref.TotalGrenade + 1;
			PlayerPrefs.SetInt ("TotalGarnade", PlayerPref.TotalGrenade);
			gameObject.GetComponent<MM_manager> ().ResetDoler ();
			break;

		case "Armor":
			RewardAds_panal.SetActive (true);
			RewardAds.transform.Find ("RewardText").GetComponent<Text> ().text ="Armor + 1";
			RewardAds.transform.Find ("grenade").gameObject.SetActive (false);
			RewardAds.transform.Find ("armor").gameObject.SetActive (true);
			RewardAds.transform.Find ("medal").gameObject.SetActive (false);
			RewardAds.transform.Find ("cash").gameObject.SetActive (false);
			PlayerPref.TotalArmor = PlayerPref.TotalArmor + 1;
			PlayerPrefs.SetInt ("TotalArmor", PlayerPref.TotalArmor);
			gameObject.GetComponent<MM_manager> ().ResetDoler ();
			break;



		case "Playmode_Health":

			gameObject.GetComponent<ExtraItemADs> ().HealthAdsByVedioAds ();
			break;


		case "Playmode_Bullet":
			gameObject.GetComponent<ExtraItemADs> ().BulletAdsByVedioAds ();
			break;

		case "Playmode_Grenade":
			print ("Qais khalid  in1=   "+PlayerPref.RewardedBonusType);
			PlayerPref.TotalGrenade = PlayerPref.TotalGrenade + 1;
			PlayerPrefs.SetInt ("TotalGarnade", PlayerPref.TotalGrenade);

			gameObject.GetComponent<ExtraItemADs> ().FreeGrenade_in ();
			gameObject.GetComponent<GP_manager> ().GPMain.TxtGarnade.text = PlayerPref.TotalGrenade.ToString ();


			print ("Qais khalid  in2=   "+PlayerPref.RewardedBonusType);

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
