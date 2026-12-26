using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MM_Animation : MonoBehaviour {



	public Canvas m_Canvas;

	// GAui objects of title text
	public GAui MainMenu;
	public GAui Store;
	public GAui Shop;
	public GAui Quest;
	public GAui LevelSelection;
	public GAui Score;
	public GAui Setting;
	public GAui QuestMedal;
	public GAui ShopMedal;
	public GAui ShopCash;

	public GameObject Fire;
	private string status = "Menu";
	void Awake ()
	{
		if(enabled)
		{
			// Set GSui.Instance.m_AutoAnimation to false in Awake() will let you control all GUI Animator elements in the scene via scripts.
			GSui.Instance.m_AutoAnimation = false;
		}
			
	}
	public GameObject Exit_window;
	void Update()
	{






		if (Input.GetKeyUp (KeyCode.Escape)) {
			switch (status) {
			case "Menu":
				Exit_window.SetActive (true);
				break;
			case "Levelselection":
				LevelSelectionToMenu ();
				break;
			case "Shop":
				gameObject.GetComponent<MM_manager> ().ShoptoMenu ();
				ShopToMenu ();
				break;
			case "Score":
				ScoreToMenu ();
				Fire.SetActive (true);
				break;
			case "Store":
				StoreToMenu ();
				Fire.SetActive (true);
				break;
			case "Quest":
				QuestToMenu ();
				Fire.SetActive (true);
				break;
			case "setting":
				SettingToMenu ();
				Fire.SetActive (true);
				break;
			}

			GameObject.Find ("Ads").GetComponent <Adss>().hide_BannerAds ();

		}


	}
	void Start () {

		MainMenu.MoveIn(GSui.eGUIMove.SelfAndChildren);
		GSui.Instance.SetGraphicRaycasterEnable(m_Canvas, true);
	}

	public void  MenuToLevelSelection()
	{

		status = "Levelselection";
		MainMenu.MoveOut(GSui.eGUIMove.SelfAndChildren);
	    LevelSelection.MoveIn(GSui.eGUIMove.SelfAndChildren);

	}
	public void  LevelSelectionToMenu()
	{
		status = "Menu";
		MainMenu.MoveIn(GSui.eGUIMove.SelfAndChildren);
		LevelSelection.MoveOut(GSui.eGUIMove.SelfAndChildren);

	}
	public void  MenuToShop()
	{

		status = "Shop";
		MainMenu.MoveOut(GSui.eGUIMove.SelfAndChildren);
		Shop.MoveIn(GSui.eGUIMove.SelfAndChildren);

	}
	public void  MenuToScore()
	{
		status = "Score";
		MainMenu.MoveOut(GSui.eGUIMove.SelfAndChildren);
		Score.MoveIn(GSui.eGUIMove.SelfAndChildren);

	}
	public void  MenuToStore()
	{
		status = "Store";
		MainMenu.MoveOut(GSui.eGUIMove.SelfAndChildren);
		Store.MoveIn(GSui.eGUIMove.SelfAndChildren);

	}
	public void  MenuToQuest()
	{
		status = "Quest";
		MainMenu.MoveOut(GSui.eGUIMove.SelfAndChildren);
		Quest.MoveIn(GSui.eGUIMove.SelfAndChildren);

	}
	public void  MenuToSetting()
	{
		status = "setting";
		MainMenu.MoveOut(GSui.eGUIMove.SelfAndChildren);
		Setting.MoveIn(GSui.eGUIMove.SelfAndChildren);

	}
	public void  ShopToMenu()
	{
		status = "Menu";
		MainMenu.MoveIn(GSui.eGUIMove.SelfAndChildren);
		Shop.MoveOut(GSui.eGUIMove.SelfAndChildren);

	}
	public void  StoreToMenu()
	{
		status = "Menu";
		MainMenu.MoveIn(GSui.eGUIMove.SelfAndChildren);
		Store.MoveOut(GSui.eGUIMove.SelfAndChildren);

	}
	public void  ShopToStore()
	{
		status = "Menu";
		Store.MoveIn(GSui.eGUIMove.SelfAndChildren);
		Shop.MoveOut(GSui.eGUIMove.SelfAndChildren);
		
	}
	public void  QuestToMenu()
	{
		status = "Menu";
		MainMenu.MoveIn(GSui.eGUIMove.SelfAndChildren);
		Quest.MoveOut(GSui.eGUIMove.SelfAndChildren);

	}
	public void  ScoreToMenu()
	{
		status = "Menu";
		MainMenu.MoveIn(GSui.eGUIMove.SelfAndChildren);
		Score.MoveOut(GSui.eGUIMove.SelfAndChildren);

	}

	public void  SettingToMenu()
	{
		status = "Menu";
		MainMenu.MoveIn(GSui.eGUIMove.SelfAndChildren);
		Setting.MoveOut(GSui.eGUIMove.SelfAndChildren);

	}


	public void  QuestMedalA()
	{
		QuestMedal.MoveIn(GSui.eGUIMove.Self);
	}


	public void ShopCashA()
	{
		ShopCash.MoveIn(GSui.eGUIMove.Self);
	}


	public void ShopMedalA()
	{
		ShopMedal.MoveIn(GSui.eGUIMove.Self);
	}


}
