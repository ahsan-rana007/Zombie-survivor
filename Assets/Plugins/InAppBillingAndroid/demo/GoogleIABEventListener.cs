using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
//using BuyCAsh;


public class GoogleIABEventListener : MonoBehaviour
{



#if UNITY_ANDROID
	void OnEnable()
	{
		// Listen to all events for illustration purposes
		GoogleIABManager.billingSupportedEvent += billingSupportedEvent;
		GoogleIABManager.billingNotSupportedEvent += billingNotSupportedEvent;
		GoogleIABManager.queryInventorySucceededEvent += queryInventorySucceededEvent;
		GoogleIABManager.queryInventoryFailedEvent += queryInventoryFailedEvent;
		GoogleIABManager.purchaseCompleteAwaitingVerificationEvent += purchaseCompleteAwaitingVerificationEvent;
		GoogleIABManager.purchaseSucceededEvent += purchaseSucceededEvent;
		GoogleIABManager.purchaseFailedEvent += purchaseFailedEvent;
		GoogleIABManager.consumePurchaseSucceededEvent += consumePurchaseSucceededEvent;
		GoogleIABManager.consumePurchaseFailedEvent += consumePurchaseFailedEvent;

	}


	void OnDisable()
	{
		// Remove all event handlers
		GoogleIABManager.billingSupportedEvent -= billingSupportedEvent;
		GoogleIABManager.billingNotSupportedEvent -= billingNotSupportedEvent;
		GoogleIABManager.queryInventorySucceededEvent -= queryInventorySucceededEvent;
		GoogleIABManager.queryInventoryFailedEvent -= queryInventoryFailedEvent;
		GoogleIABManager.purchaseCompleteAwaitingVerificationEvent -= purchaseCompleteAwaitingVerificationEvent;
		GoogleIABManager.purchaseSucceededEvent -= purchaseSucceededEvent;
		GoogleIABManager.purchaseFailedEvent -= purchaseFailedEvent;
		GoogleIABManager.consumePurchaseSucceededEvent -= consumePurchaseSucceededEvent;
		GoogleIABManager.consumePurchaseFailedEvent -= consumePurchaseFailedEvent;
	}



	void billingSupportedEvent()
	{
		Debug.Log( "billingSupportedEvent" );
	}


	void billingNotSupportedEvent( string error )
	{
		Debug.Log( "billingNotSupportedEvent: " + error );
	}


	void queryInventorySucceededEvent( List<GooglePurchase> purchases, List<GoogleSkuInfo> skus )
	{
		Debug.Log( string.Format( "queryInventorySucceededEvent. total purchases: {0}, total skus: {1}", purchases.Count, skus.Count ) );
		Prime31.Utils.logObject( purchases );
		Prime31.Utils.logObject( skus );
	}


	void queryInventoryFailedEvent( string error )
	{
		Debug.Log( "queryInventoryFailedEvent: " + error );
	}


	void purchaseCompleteAwaitingVerificationEvent( string purchaseData, string signature )
	{
		Debug.Log( "purchaseCompleteAwaitingVerificationEvent. purchaseData: " + purchaseData + ", signature: " + signature );
	}


	void purchaseSucceededEvent( GooglePurchase purchase )
	{



		switch (purchase.productId) {

		case "cash210":
			PlayerPrefs.SetInt ("RewardCash", 210);
			GameObject.Find ("iaphandle").SendMessage ("CashADs");
			break;
		case "cash450":
			PlayerPrefs.SetInt ("RewardCash", 450);
			GameObject.Find ("iaphandle").SendMessage ("CashADs");
			break;
		case "cash1150":
			PlayerPrefs.SetInt ("RewardCash", 1150);
			GameObject.Find ("iaphandle").SendMessage ("CashADs");
			break;
		case "cash2400":
			PlayerPrefs.SetInt ("RewardCash", 2400);
			GameObject.Find ("iaphandle").SendMessage ("CashADs");
			break;
		case "cash5000":
			PlayerPrefs.SetInt ("RewardCash", 5000);
			GameObject.Find ("iaphandle").SendMessage ("CashADs");
			break;



		case "45medals":
			PlayerPrefs.SetInt ("RewardMedal", 45);
			GameObject.Find ("iaphandle").SendMessage ("MedalAdds");
			break;

		case "97medals":
			PlayerPrefs.SetInt ("RewardMedal", 97);
			GameObject.Find ("iaphandle").SendMessage ("MedalAdds");
			break;

		case "250medals":
			PlayerPrefs.SetInt ("RewardMedal", 250);
			GameObject.Find ("iaphandle").SendMessage ("MedalAdds");
			break;


		case "520medals":
			PlayerPrefs.SetInt ("RewardMedal", 520);
			GameObject.Find ("iaphandle").SendMessage ("MedalAdds");
			break;


		case "1200medals":
			PlayerPrefs.SetInt ("RewardMedal", 1200);
			GameObject.Find ("iaphandle").SendMessage ("MedalAdds");
			break;


	case "removeads":
	PlayerPrefs.SetInt ("IsRemoveAds",1);
	break;


		}
	
	}


	void purchaseFailedEvent( string error, int response )
	{
		Debug.Log( "purchaseFailedEvent: " + error + ", response: " + response );
	}


	void consumePurchaseSucceededEvent( GooglePurchase purchase )
	{
		Debug.Log( "consumePurchaseSucceededEvent: " + purchase );
	}


	void consumePurchaseFailedEvent( string error )
	{
		Debug.Log( "consumePurchaseFailedEvent: " + error );
	}


#endif



	public void cashads()
	{
		
	}


//	public void CashADs(int cash)
//	{
//		PlayerPref.TotalDoller = PlayerPrefs.GetInt ("TotalDoller");
//		PlayerPref.TotalDoller = PlayerPref.TotalDoller + cash;
//		PlayerPrefs.SetInt ("TotalDoller",PlayerPref.TotalDoller);
//
//		TxtDoller.text = PlayerPref.TotalDoller.ToString ();
//	}
//
//	public void MedalAdds(int medal)
//	{
//
//		PlayerPref.TotalMedal = PlayerPrefs.GetInt ("TotalMedal");
//
//		PlayerPref.TotalMedal = PlayerPref.TotalMedal + medal;
//		PlayerPrefs.SetInt ("TotalMedal",PlayerPref.TotalMedal);
//
//		TxtMedal.text = PlayerPref.TotalMedal.ToString ();
//	}
}


