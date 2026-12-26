using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelSelection : MonoBehaviour {

	// Use this for initialization

	public Text[] Text_levelno;
	public GameObject[] lock_;
	public Slider level_slider;
	public GameObject[] Cars;
	public Image car_name_img;
	public Sprite[] car_name_sprite;

	public Image car_price_img;
	public Sprite[] car_price_sprite;

	[Space(20)]
	[Header("GUI Animation")]
	public Canvas m_Canvas;


	private int total_level_unlock;
	private static int portion_no=0;
	void Start () {



//		if (Playerutil.is_musicon) {
//			AudioListener.volume = 1;
//			toggle_sound.isOn = true;
//		}
//		else {
//			AudioListener.volume = 0;
//			toggle_sound.isOn = false;
//		}

	//	Playerutil.Selected_car=GameObject.Find ("Car_Caddy_group");
		//AudioListener.volume = 0;
		StartCoroutine (Playbtn());

		if(!PlayerPrefs.HasKey("Total_unlock_levels"))
			PlayerPrefs.SetInt("Total_unlock_levels",1);







		total_level_unlock=PlayerPrefs.GetInt("Total_unlock_levels");

		//total_level_unlock = 20;
		int abc=0;

		for(abc=0;abc<Text_levelno.Length;abc++)
		{
			Text_levelno[abc].text=""+(abc+1+portion_no*Text_levelno.Length);


			if((portion_no*Text_levelno.Length+abc)>=total_level_unlock)
			{
				lock_[abc].SetActive(true);
				Text_levelno[abc].gameObject.SetActive(false);
			}
			else
			{
				lock_[abc].SetActive(false);
				Text_levelno[abc].gameObject.SetActive(true);
			}

		}

	//	GSui.Instance.SetGraphicRaycasterEnable(m_Canvas, true);



		PlayerPrefs.SetInt ("is_car_buyed" + 0,1);



		if (PlayerPrefs.GetInt ("is_car_buyed"+carmodel) == 0) {
			is_car_buyed = false;
			btn_play_car.sprite = btn_play_car_img[1];
			btn_buy_car.sprite = btn_buy_car_img[0];
			car_price_img.sprite=car_price_sprite[carmodel];
		} else {
			is_car_buyed = true;
			btn_play_car.sprite = btn_play_car_img[0];
			btn_buy_car.sprite = btn_buy_car_img[1];
			car_price_img.sprite=car_price_sprite[carmodel];
		}


		//PlayerPrefs.SetInt ("total_coin",0);
		Total_coins.text = ""+PlayerPrefs.GetInt ("total_coin");



		sliderPower.value=power[carmodel];
		sliderspeed.value=speed[carmodel];
		sliderdefence.value=defence[carmodel];
	}



	void Update () {

		if (Input.GetKeyDown (KeyCode.Escape))
			Application.Quit ();
	}

	IEnumerator Playbtn()
	{
		yield return new WaitForSeconds (0.5f);
	//	m_menu.MoveIn(GSui.eGUIMove.SelfAndChildren);
	}

	public void btn_leveltomainmenu()
	{
	//	m_levelselection.MoveOut(GSui.eGUIMove.SelfAndChildren);
	//	m_menu.MoveIn(GSui.eGUIMove.SelfAndChildren);
	}

	public void btn_shoptomainmenu()
	{
	//	m_shop.MoveOut(GSui.eGUIMove.SelfAndChildren);
	//	m_menu.MoveIn(GSui.eGUIMove.SelfAndChildren);
	}

	void Awake ()
	{
		if(enabled)
		{
			// Set GSui.Instance.m_AutoAnimation to false in Awake() will let you control all GUI Animator elements in the scene via scripts.
		//	GSui.Instance.m_AutoAnimation = false;
		}
	}

	public void Btn_Next_level()
	{



		if(portion_no<10)
			portion_no++;
		level_slider.value = portion_no * 0.1f;
		for(int abc=0;abc<Text_levelno.Length;abc++)
		{

			Text_levelno[abc].text=""+(abc+1+portion_no*Text_levelno.Length);
			if ((portion_no * Text_levelno.Length + abc) >= total_level_unlock)
				lock_ [abc].SetActive (true);
			else
				lock_[abc].SetActive (false);

		}
	}


	public void Btn_Back_level()
	{
		if(portion_no>0)
			portion_no--; 
		level_slider.value = portion_no * 0.1f;
		for(int abc=0;abc<Text_levelno.Length;abc++)
		{

			Text_levelno[abc].text=""+(abc+1+portion_no*Text_levelno.Length);
			//star_gui[abc].texture=star_Texture[PlayerPrefs.GetInt("LevelStars"+(abc+1+portion_no*levelno_gui.Length))];
			if((portion_no*Text_levelno.Length+abc)>=total_level_unlock)
				lock_[abc].SetActive (true);
			else
				lock_[abc].SetActive (false);
		}
	}
	public void Btn_m_play()
	{   
	//	m_menu.MoveOut(GSui.eGUIMove.SelfAndChildren);
	//	m_levelselection.MoveIn (GSui.eGUIMove.SelfAndChildren);
	}

	public Sprite[] img_target_object;
	public GameObject[] Level_target;

	public void Level_nmbr(int levelnmbr)
	{
	}

	IEnumerator lackofmoneys()
	{
		//m_lackofmoney.MoveIn (GSui.eGUIMove.Self);
		yield return new WaitForSeconds (1);
	///	m_lackofmoney.MoveOut (GSui.eGUIMove.Self);
	}
	public static int carmodel=0;
	private bool is_car_buyed=false;
	[Space(20)]
	[Header("Shop")]
	public int[] car_price;
	public Image btn_play_car;
	public Sprite[] btn_play_car_img;
	public Image btn_buy_car;
	public Sprite[] btn_buy_car_img;



	public int[] power;
	public int[] speed;
	public int[] defence;


	public Slider sliderPower;
	public Slider sliderspeed;
	public Slider sliderdefence;


	public GameObject locks;

	public Text Total_coins;

	public void Btn_car_next()
	{
		
		if (carmodel < Cars.Length-1) {
			carmodel++;
		

		
		}


		else
			
				carmodel=0;


		//	Playerutil.Selected_car.layer = 0;

	//	Playerutil.Selected_car = Cars [carmodel];
		//	Playerutil.Selected_car.layer = 8;
		car_name_img.sprite=car_name_sprite[carmodel];


		//PlayerPrefs.SetInt ("is_car_buyed" + 0,1);
		//PlayerPrefs.SetInt ("is_car_buyed" + 1,1);


		sliderPower.value=power[carmodel];
		sliderspeed.value=speed[carmodel];
		sliderdefence.value=defence[carmodel];

		if (PlayerPrefs.GetInt ("is_car_buyed"+carmodel) == 0) {
			is_car_buyed = false;
			btn_play_car.sprite = btn_play_car_img[1];
			btn_buy_car.sprite = btn_buy_car_img[0];
			car_price_img.sprite=car_price_sprite[carmodel];
			locks.SetActive (true);
		} else {
			is_car_buyed = true;
			btn_play_car.sprite = btn_play_car_img[0];
			btn_buy_car.sprite = btn_buy_car_img[1];
			car_price_img.sprite=car_price_sprite[6];

			locks.SetActive (false);
		}
	}

	public void Btn_car_back()
	{
		if (carmodel > 0) {
			carmodel--;
		
		} else
			carmodel = Cars.Length - 1;

		//Playerutil.Selected_car = Cars [carmodel];
		car_name_img.sprite = car_name_sprite [carmodel];
		car_price_img.sprite = car_price_sprite [carmodel];
		sliderPower.value=power[carmodel];
		sliderspeed.value=speed[carmodel];
		sliderdefence.value=defence[carmodel];

		if (PlayerPrefs.GetInt ("is_car_buyed"+carmodel) == 0) {
			is_car_buyed = false;
			btn_play_car.sprite = btn_play_car_img[1];
			btn_buy_car.sprite = btn_buy_car_img[0];
			car_price_img.sprite=car_price_sprite[carmodel];
			locks.SetActive (true);
		} else {
			is_car_buyed = true;
			btn_play_car.sprite = btn_play_car_img[0];
			btn_buy_car.sprite = btn_buy_car_img[1];
			if(carmodel>0)
			car_price_img.sprite=car_price_sprite[6];
			else
				car_price_img.sprite=car_price_sprite[0];
			locks.SetActive (false);
		}


	}


	public void Btn_buy()
	{
		Total_coins.text = ""+PlayerPrefs.GetInt ("total_coin");


		if (is_car_buyed==false) {



			if (PlayerPrefs.GetInt ("total_coin") > car_price [carmodel]) {

				int remaining_amount = PlayerPrefs.GetInt ("total_coin") - car_price [carmodel];
				PlayerPrefs.SetInt ("total_coin",remaining_amount);
				Total_coins.text = ""+PlayerPrefs.GetInt ("total_coin");
				is_car_buyed = true;
				car_price_img.sprite=car_price_sprite[6];

				is_car_buyed = true;
				btn_play_car.sprite = btn_play_car_img[0];
				btn_buy_car.sprite = btn_buy_car_img[1];
				locks.SetActive (false);
				PlayerPrefs.SetInt ("is_car_buyed" + carmodel, 1);
			} else {


					StartCoroutine (lackofmoneys());
			}
		}
	}
		
	public Toggle toggle_sound;
	public Sprite music;
	public Image img;
	public void soundonoff()
	{
		if(toggle_sound.isOn)
		{
			//sound.isOn=false;
		//	Playerutil.is_musicon=true;
			AudioListener.volume=1;
		}
		else
		{
		//	sound.isOn=true;
		//	Playerutil.is_musicon=false;
			AudioListener.volume=0;
		}
	}
}
