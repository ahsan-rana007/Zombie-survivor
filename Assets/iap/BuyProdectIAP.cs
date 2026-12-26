using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class BuyProdectIAP   : MonoBehaviour {



	public Text TxtDoller;
	public Text TxtMedal;



	void Awake()
	{
		var key = "your public key from the Android developer portal here";

		key = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAoNUjJFywvEVrhcwQQ5Q3ji1aYWI2WsjrvVqAgN+ZRuLgX3oc4DjqOaOpsib9YNfF6WZ9w/OWD5HowmcKd7Q5Hhg8QeGEiZL2YYZJN2qxnfQ3rMweOKgL4UdstkNo8TPNR4ZXraHYozb+qfTCle24blyv8EDbSsRbYVecS+WJvXXXYGR4AKn9LwP0TlAqnp7l04uXvFWb7n2FlPHc6j+AQFIdKM3x8GSktmE6VE8NPHk4vGYtndImtlNUiTBS0bMB79Bxri4BGP5cFAGqHe8QU9SLdeZ1C8RAPiwgTHhvzChS7nDL7+BINpfQ3LrGEzWO2AD3EuIWfR6ABxw2tghOOwIDAQAB";


		GoogleIAB.init( key );

		Invoke ("InitialCall",1);
	}



	void InitialCall()
	{
		var skus = new string[] { "cash210", "cash450", "cash1150", "cash2400","cash5000","45medals","97medals","250medals","520medals","1200medals","removeads"};
		GoogleIAB.queryInventory( skus );
	}

	// Use this for initialization
	void Start () {
		PlayerPrefs.SetInt ("RewardCash", 0);
		PlayerPrefs.SetInt ("RewardMedal", 0);
	}
	
	// Update is called once per frame
	void Update () {
		
	}


	public void BuyItemCash(int cash)
	{
		GoogleIAB.purchaseProduct( "cash"+cash);
		Debug.Log ("cash"+cash);
	}



	public void BuyItemMedal(int Medal)
	{
		GoogleIAB.purchaseProduct(Medal+"medals");
		Debug.Log (Medal+"medals");
	}



	public void Removeads()
	{
		GoogleIAB.purchaseProduct("removeads");
	}



	public void CashADs()
	{
		PlayerPref.TotalDoller = PlayerPrefs.GetInt ("TotalDoller");
		PlayerPref.TotalDoller = PlayerPref.TotalDoller + PlayerPrefs.GetInt ("RewardCash");
		PlayerPrefs.SetInt ("TotalDoller",PlayerPref.TotalDoller);
		//Debug.Log ("cash 2010  = "+PlayerPrefs.GetInt ("RewardCash"));
		TxtDoller.text = PlayerPref.TotalDoller.ToString ();


		PlayerPrefs.SetInt ("RewardCash", 0);
	}

	public void MedalAdds()
	{

		PlayerPref.TotalMedal = PlayerPrefs.GetInt ("TotalMedal");
		PlayerPref.TotalMedal = PlayerPref.TotalMedal + PlayerPrefs.GetInt ("RewardMedal");;
		PlayerPrefs.SetInt ("TotalMedal",PlayerPref.TotalMedal);


		PlayerPrefs.SetInt ("RewardMedal", 0);
		TxtMedal.text = PlayerPref.TotalMedal.ToString ();
	}



}
