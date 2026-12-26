using UnityEngine;
using System.Collections;

public class in_app_Handler : MonoBehaviour {

	void Awake()
	{
		
		var key = "your public key from the Android developer portal here";

		key = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAoNUjJFywvEVrhcwQQ5Q3ji1aYWI2WsjrvVqAgN+ZRuLgX3oc4DjqOaOpsib9YNfF6WZ9w/OWD5HowmcKd7Q5Hhg8QeGEiZL2YYZJN2qxnfQ3rMweOKgL4UdstkNo8TPNR4ZXraHYozb+qfTCle24blyv8EDbSsRbYVecS+WJvXXXYGR4AKn9LwP0TlAqnp7l04uXvFWb7n2FlPHc6j+AQFIdKM3x8GSktmE6VE8NPHk4vGYtndImtlNUiTBS0bMB79Bxri4BGP5cFAGqHe8QU9SLdeZ1C8RAPiwgTHhvzChS7nDL7+BINpfQ3LrGEzWO2AD3EuIWfR6ABxw2tghOOwIDAQAB";
		GoogleIAB.init( key );
		Invoke ("InitialCall", 1);
	}


	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}
	void InitialCall()
	{
		var skus = new string[] { "cash210", "cash450", "cash1150", "cash2400","cash5000","45medals","97medals","250medals","520medals","1200medals","removeads"};
		GoogleIAB.queryInventory( skus );
	}



}
