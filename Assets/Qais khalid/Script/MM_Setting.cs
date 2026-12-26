using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MM_Setting : MonoBehaviour {


	public Toggle sound;
	public Toggle music;
	public Toggle quality;
	public Toggle auto_shoot;
	public Slider sensitivity;


	public AudioSource bbmusic;
	public Transform  OBSound;
	public Transform[] ObSound_no;


	// Use this for initialization
	void Start () {
		ObSound_no = OBSound.GetComponentsInChildren<Transform> ();
		sound.onValueChanged.AddListener((value) =>{Sound(value);});
		music.onValueChanged.AddListener((value) =>{Music(value);});
		quality.onValueChanged.AddListener((value) =>{Quality(value);});
		auto_shoot.onValueChanged.AddListener((value) =>{Auto_shoot(value);});


		sensitivity.onValueChanged.AddListener(delegate {ValueChangeCheck(); });

		defaultsetting ();

	


	}


	void ValueChangeCheck ()
	{

		PlayerPref.Sensitivity = sensitivity.value;
		PlayerPrefs.SetFloat ("sensivity",PlayerPref.Sensitivity);

	}

	public void defaultsetting()
	{

		if (!PlayerPrefs.HasKey ("sound")) {
			PlayerPrefs.SetInt ("sound",1);
			PlayerPrefs.SetInt ("music",1);
			PlayerPrefs.SetInt ("autoshoot",1);
			PlayerPrefs.SetInt ("lowquality",1);
			PlayerPrefs.SetFloat ("sensivity",1.0f);
		}







		if (PlayerPrefs.GetInt ("sound") == 1) {
			PlayerPref.IsSoundOn = true;
			sound.isOn = true;
			sound.gameObject.transform.Find ("Background").GetComponent<Image> ().enabled = false;

			foreach (Transform ob in ObSound_no) {
				if(ob.GetComponent<AudioSource> ())
				ob.GetComponent<AudioSource> ().volume = 1;


				if (ob.name == "Fire") {
					if(ob.GetComponent<AudioSource> ())
						ob.GetComponent<AudioSource> ().volume = 0.1f;
				}
			}
		} else {
			PlayerPref.IsSoundOn = false;
			sound.isOn = false;

			foreach (Transform ob in ObSound_no) {
				if(ob.GetComponent<AudioSource> ())
				ob.GetComponent<AudioSource> ().volume = 0;
			}
		}





		if (PlayerPrefs.GetInt ("music") == 1) {
			PlayerPref.IsMusicOn = true;
			music.isOn = true;
			music.gameObject.transform.Find ("Background").GetComponent<Image> ().enabled = false;
			bbmusic.Play ();
		} else {
			PlayerPref.IsMusicOn = false;
			music.isOn = false;
			bbmusic.Stop ();
		}


		if (PlayerPrefs.GetInt ("autoshoot") == 1) {
			PlayerPref.AutoFire = true;
			auto_shoot.isOn = true;
			auto_shoot.gameObject.transform.Find ("Background").GetComponent<Image> ().enabled = false;
		} else {
			PlayerPref.AutoFire = false;
			auto_shoot.isOn = false;
		}




		if (PlayerPrefs.GetInt ("lowquality") == 1) {
			PlayerPref.IsQualityLow = true;
			quality.isOn = true;
			quality.gameObject.transform.Find ("Background").GetComponent<Image> ().enabled = false;
			QualitySettings.SetQualityLevel (3);

		} else {
			QualitySettings.SetQualityLevel (4);
			PlayerPref.IsQualityLow = false;
			quality.isOn = false;
		}
			



		PlayerPref.Sensitivity=PlayerPrefs.GetFloat ("sensivity");;
		sensitivity.value = PlayerPref.Sensitivity;
	}
	// Update is called once per frame
	void Update () {
		
	}


	void Sound(bool value)
	{
		if (value == true) {
			sound.gameObject.transform.Find ("Background").GetComponent<Image> ().enabled = false;
			PlayerPref.IsSoundOn = true;
			PlayerPrefs.SetInt ("sound",1);

			foreach (Transform ob in ObSound_no) {
				if(ob.GetComponent<AudioSource> ())
				ob.GetComponent<AudioSource> ().volume = 1;

				if (ob.name == "Fire") {
					if(ob.GetComponent<AudioSource> ())
						ob.GetComponent<AudioSource> ().volume = 0.1f;
				}


			}
		} else {
			sound.gameObject.transform.Find ("Background").GetComponent<Image> ().enabled = true;
			PlayerPref.IsSoundOn = false;
			PlayerPrefs.SetInt ("sound",0);
			foreach (Transform ob in ObSound_no) {
				if(ob.GetComponent<AudioSource> ())
				ob.GetComponent<AudioSource> ().volume = 0;
			}
		}
			
	}

	void Music(bool value)
	{
		if (value == true) {
			music.gameObject.transform.Find ("Background").GetComponent<Image> ().enabled = false;
			PlayerPref.IsMusicOn = true;
			PlayerPrefs.SetInt ("music",1);
			if (!bbmusic.isPlaying)
				bbmusic.Play ();
			bbmusic.UnPause ();
		} else {
			music.gameObject.transform.Find ("Background").GetComponent<Image> ().enabled = true;
			PlayerPref.IsMusicOn = false;
			PlayerPrefs.SetInt ("music",0);
			bbmusic.Pause ();
		}

	}



	void Quality(bool value)
	{
		if (value == true) {
			quality.gameObject.transform.Find ("Background").GetComponent<Image> ().enabled = false;
			PlayerPref.IsQualityLow = true;
			PlayerPrefs.SetInt ("lowquality",1);
			QualitySettings.SetQualityLevel (4);
		} else {
			quality.gameObject.transform.Find ("Background").GetComponent<Image> ().enabled = true;
			PlayerPref.IsQualityLow = false;
			PlayerPrefs.SetInt ("lowquality",0);
			QualitySettings.SetQualityLevel (3);
		}

	}

	void Auto_shoot(bool value)
	{
		if (value == true) {
			auto_shoot.gameObject.transform.Find ("Background").GetComponent<Image> ().enabled = false;
			PlayerPref.AutoFire = true;
			PlayerPrefs.SetInt ("autoshoot",1);
		} else {
			auto_shoot.gameObject.transform.Find ("Background").GetComponent<Image> ().enabled = true;
			PlayerPref.AutoFire = false;
			PlayerPrefs.SetInt ("autoshoot",0);
		}

	}
}
