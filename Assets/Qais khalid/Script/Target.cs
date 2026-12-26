using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour {

	[System.Serializable]
	public class GP_TargetArea
	{
		public GameObject[] Enemyies;
		public int killEnemy;
	}
	public GP_TargetArea[] GPTargetArea;
	private int TotalArea;
	private int currentArea;
	void Start()
	{
		TotalArea = GPTargetArea.Length;
		currentArea = 0;

		for (int i = 0; i < TotalArea; i++) {


			for (int j = 0; j < GPTargetArea [i].Enemyies.Length; j++) {

				if (i == 0) {
					GPTargetArea [i].Enemyies [j].SetActive (true);
				} else {
					GPTargetArea [i].Enemyies [j].SetActive (false);
				}

			}
		}
	}

	public void checkClearArea()
	{
		GPTargetArea [currentArea].killEnemy++;
		Debug.Log ("kill enemy  = "+GPTargetArea [currentArea].killEnemy);
		if(GPTargetArea [currentArea].killEnemy>=GPTargetArea [currentArea].Enemyies.Length)
		{
			currentArea++;
			Debug.Log ("currentArea  = "+currentArea);
			for (int j = 0; j < GPTargetArea [currentArea].Enemyies.Length; j++) {


				GPTargetArea [currentArea].Enemyies [j].SetActive (true);
			}

		}
	}

}
