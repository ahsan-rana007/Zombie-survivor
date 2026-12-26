using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Loading : MonoBehaviour {


	AsyncOperation async;
	private bool is_open_scene=false;
	public AllMissionInfo info;
	void Start () {
		is_open_scene = false;
	}

	void Update () {


		if(is_open_scene)
    	PlayerPref.Menu_Loading.value=async.progress;
	}

	IEnumerator LoadScene (int levelname) {
		async = Application.LoadLevelAsync(levelname);
		yield return async;
	}

	public void LoadLevel(int levelname)
	{

		if(GameObject.Find ("Ads").GetComponent<Adss> ())
		GameObject.Find ("Ads").GetComponent<Adss> ().hide_BannerAds ();

		PlayerPref.LevelNo = levelname;
		PlayerPref.MissionNo = levelname;
		PlayerPref.Menu_Loading = gameObject.GetComponent<MM_manager>().OBLevelselection.LoadingSlder[levelname-1];
		PlayerPref.MissionTask=info.MissionTask[levelname-1];
		PlayerPref.MissionName=info.MissionName[levelname-1];
		PlayerPref.TotalEnemy=info.TotalKillInMission[levelname-1];
		gameObject.GetComponent<MM_manager>().OBLevelselection.LoadingSlder [levelname-1].gameObject.SetActive(true);

		is_open_scene = true;
		StartCoroutine (LoadScene (1));


		PlayerPref.IsComeFromMenu = true;
		PlayerPref.IsReplayGame = false;
	}
}
