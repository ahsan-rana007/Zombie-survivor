using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;


public class QuestItem
{
	public int No{ get; set; }
	public int Percentage{ get; set; }
	public int Original_Percentage{ get; set; }
	public int medal{ get; set; }
	public string Task { get; set;}
	
}


public class Quest : MonoBehaviour {

	public List<QuestItem> items = new List<QuestItem>();

	public List<GameObject> quest = new List<GameObject>();
	public List<Text> TxtTarget = new List<Text>();
	private List<int>   percentage_acievement=new List<int>();

	public bool isRestData=true;


	public int[] Percentage_accievemetn;
	public int[] medal;

	public string[] QuestTask;
	public int[] Target;

	int totalquest=0;
	void Start () {




		QuestTask=new string[100];

		/////////////////kill//////////////////////////
		QuestTask [0]  =  "Kill "+Target[0]+ " Zombies";
		QuestTask [10] =  "Kill "+Target[10]+" Zombies";
		QuestTask [20] =  "Kill "+Target[20]+" Zombies";
		QuestTask [30] =  "Kill "+Target[30]+" Zombies";
		QuestTask [40] =  "Kill "+Target[40]+" Zombies";
		QuestTask [50] =  "Kill "+Target[50]+" Zombies";
		QuestTask [60] =  "Kill "+Target[60]+" Zombies";
		QuestTask [70] =  "Kill "+Target[70]+" Zombies";
		QuestTask [80] =  "Kill "+Target[80]+" Zombies";
		QuestTask [90] =  "Kill "+Target[90]+" Zombies";


		QuestTask [1]  =  "Loyalty Bonus  "+Target[1]+ "(MINUTE)";
		QuestTask [11] =  "Loyalty Bonus  "+Target[11]+"(MINUTE)";
		QuestTask [21] =  "Loyalty Bonus  "+Target[21]+"(MINUTE)";
		QuestTask [31] =  "Loyalty Bonus  "+Target[31]+"(MINUTE)";
		QuestTask [41] =  "Loyalty Bonus  "+Target[41]+"(MINUTE)";
		QuestTask [51] =  "Loyalty Bonus  "+Target[51]+"(MINUTE)";
		QuestTask [61] =  "Loyalty Bonus  "+Target[61]+"(MINUTE)";
		QuestTask [71] =  "Loyalty Bonus  "+Target[71]+"(MINUTE)";
		QuestTask [81] =  "Loyalty Bonus  "+Target[81]+"(MINUTE)";
		QuestTask [91] =  "Loyalty Bonus  "+Target[91]+"(MINUTE)";
	



		QuestTask [2] =   "Clear Mission 1";
		QuestTask [12] =  "Clear Mission 2";
		QuestTask [22] =  "Clear Mission 3";
		QuestTask [32] =  "Clear Mission 4";
		QuestTask [42] =  "Clear Mission 5";
		QuestTask [52] =  "Clear Mission 6";
		QuestTask [62] =  "Clear Mission 7";
		QuestTask [72] =  "Clear Mission 8";
		QuestTask [82] =  "Clear Mission 9";
		QuestTask [92] =  "Clear Mission 10";






		QuestTask [3] =   Target[3]+ " HeadShots";
		QuestTask [13] =  Target[13]+" HeadShots";
		QuestTask [23] =  Target[23]+" HeadShots";
		QuestTask [33] =  Target[33]+" HeadShots";
		QuestTask [43] =  Target[43]+" HeadShots";
		QuestTask [53] =  Target[53]+" HeadShots";
		QuestTask [63] =  Target[63]+" HeadShots";
		QuestTask [73] =  Target[73]+" HeadShots";
		QuestTask [83] =  Target[83]+" HeadShots";
		QuestTask [93] =  Target[93]+" HeadShots";



		QuestTask [4] =   "Sniper ["+Target[4]+"] Kills";
		QuestTask [14] =  "Sniper ["+Target[14]+"] Kills";
		QuestTask [24] =  "Sniper ["+Target[24]+"] Kills";
		QuestTask [34] =  "Sniper ["+Target[34]+"] Kills";
		QuestTask [44] =  "Sniper ["+Target[44]+"] Kills";
		QuestTask [54] =  "Sniper ["+Target[54]+"] Kills";
		QuestTask [64] =  "Sniper ["+Target[64]+"] Kills";
		QuestTask [74] =  "Sniper ["+Target[74]+"] Kills";
		QuestTask [84] =  "Sniper ["+Target[84]+"] Kills";
		QuestTask [94] =  "Sniper ["+Target[94]+"] Kills";






		QuestTask [5] =    "ShotGun ["+Target[5]+"] Kills";
		QuestTask [15] =   "ShotGun ["+Target[15]+"] Kills";
		QuestTask [25] =   "ShotGun ["+Target[25]+"] Kills";
		QuestTask [35] =   "ShotGun ["+Target[35]+"] Kills";
		QuestTask [45] =   "ShotGun ["+Target[45]+"] Kills";

		QuestTask [55] =   "M4 ["+Target[55]+"] Kills";
		QuestTask [65] =   "M4 ["+Target[65]+"] Kills";
		QuestTask [75] =   "M4 ["+Target[75]+"] Kills";
		QuestTask [85] =   "M4 ["+Target[85]+"] Kills";
		QuestTask [95] =   "M4 ["+Target[95]+"] Kills";



		QuestTask [6] =     "AK-47 ["+Target[6]+"] Kills";
		QuestTask [16] =    "AK-47 ["+Target[16]+"] Kills";
		QuestTask [26] =    "AK-47 ["+Target[26]+"] Kills";
		QuestTask [36] =    "AK-47 ["+Target[36]+"] Kills";
		QuestTask [46] =    "AK-47 ["+Target[46]+"] Kills";



		QuestTask [56] =     "M9 ["+Target[56]+"] Kills";
		QuestTask [66] =     "M9 ["+Target[66]+"] Kills";
		QuestTask [76] =     "M9 ["+Target[76]+"] Kills";
		QuestTask [86] =     "M9 ["+Target[86]+"] Kills";
		QuestTask [96] =     "M9 ["+Target[96]+"] Kills";



		QuestTask [7] =      "MP5 ["+Target[7]+"] Kills";
		QuestTask [17] =     "MP5 ["+Target[17]+"] Kills";
		QuestTask [27] =     "MP5 ["+Target[27]+"] Kills";
		QuestTask [37] =     "MP5 ["+Target[37]+"] Kills";
		QuestTask [47] =     "MP5 ["+Target[47]+"] Kills";




		QuestTask [57] =     "FNP-90 ["+Target[67]+"] Kills";
		QuestTask [67] =     "FNP-90 ["+Target[67]+"] Kills";
		QuestTask [77] =     "FNP-90 ["+Target[67]+"] Kills";
		QuestTask [87] =     "FNP-90 ["+Target[67]+"] Kills";
		QuestTask [97] =     "FNP-90 ["+Target[67]+"] Kills";











		QuestTask [8] =   "Clear Mission 11";
		QuestTask [18] =  "Clear Mission 12";
		QuestTask [28] =  "Clear Mission 13";
		QuestTask [38] =  "Clear Mission 14";
		QuestTask [48] =  "Clear Mission 15";
		QuestTask [58] =  "Clear Mission 16";
		QuestTask [68] =  "Clear Mission 17";
		QuestTask [78] =  "Clear Mission 18";
		QuestTask [88] =  "Clear Mission 19";
		QuestTask [98] =  "Clear Mission 20";

		QuestTask [9] =    "DISTANCE SHOT "+Target[9]+"(METERS)";
		QuestTask [19] =   "DISTANCE SHOT "+Target[19]+"(METERS)";
		QuestTask [29] =   "DISTANCE SHOT "+Target[29]+"(METERS)";
		QuestTask [39] =   "DISTANCE SHOT "+Target[39]+"(METERS)";
		QuestTask [49] =   "DISTANCE SHOT "+Target[49]+"(METERS)";
		QuestTask [59] =   "DISTANCE SHOT "+Target[59]+"(METERS)";
		QuestTask [69] =   "DISTANCE SHOT "+Target[69]+"(METERS)";
		QuestTask [79] =   "DISTANCE SHOT "+Target[79]+"(METERS)";
		QuestTask [89] =   "DISTANCE SHOT "+Target[89]+"(METERS)";
		QuestTask [99] =   "DISTANCE SHOT "+Target[99]+"(METERS)";













	

	








		int totalkill = PlayerPrefs.GetInt ("Total Enemies Kills In All Missions");
		int totalheadshoot = PlayerPrefs.GetInt ("Total HeadShot");
		float totalTime = PlayerPrefs.GetFloat ("Total Time Played");
		int TotalKillBy_sniper = PlayerPrefs.GetInt ("Total Enemies Kills By Weapon Sniper");
		int TotalKillBy_M4 = PlayerPrefs.GetInt ("Total Enemies Kills By Weapon M4");
		int TotalKillBy_AK47 = PlayerPrefs.GetInt ("Total Enemies Kills By Weapon AK47");
		int TotalKillBy_Shotgun = PlayerPrefs.GetInt ("Total Enemies Kills By Weapon Shotgun");
		int TotalKillBy_M9 = PlayerPrefs.GetInt ("Total Enemies Kills By Weapon M1911");
		int TotalKillBy_MP5 = PlayerPrefs.GetInt ("Total Enemies Kills By Weapon MP5");
		int TotalKillBy_FNP = PlayerPrefs.GetInt ("Total Enemies Kills By Weapon FNP");
		int TotalDistance_shot=PlayerPrefs.GetInt ("Total Distance Shot");
		float minutes = Mathf.Floor(totalTime / 60);
		int percentage1;



	//	totalkill = 500;
	//	totalheadshoot = 1000;
	//	totalTime = 200;

	

		for (int i = 0; i < QuestTask.Length; i++) {


			/////////////for enemies Total kill
			if (i == 0 || i == 10 || i == 20 || i == 30|| i == 40|| i == 50|| i == 60|| i == 70|| i == 80|| i == 90) {



				if (PlayerPrefs.GetInt ("TaskCompleted"+i) == 0) {

					if (Target [i] != 0)
						percentage1 = (int)(totalkill * 100 / Target [i]);
					else
						percentage1 = 0;
					PlayerPrefs.SetInt ("Temp_percentage =" + i, percentage1);



				}

			}


			////////time bonus
			if (i == 1 || i == 11 || i == 21 || i == 31||i == 41||i == 51||i == 61||i == 71||i == 81||i == 91) {


		if (PlayerPrefs.GetInt ("TaskCompleted"+i) == 0) {

					if (Target [i] != 0)
						percentage1 = (int)(minutes * 100 / Target [i]);
					else
						percentage1 = 0;
					
					PlayerPrefs.SetInt ("Temp_percentage =" + i, percentage1);
				


				}

			}


			////////mission 
			if (i == 2 || i == 12|| i == 22 || i == 32||i == 42||i == 52||i == 62||i == 72||i == 82||i == 92) {



				if (PlayerPrefs.GetInt ("TaskCompleted"+i) == 0) {


					int killEnemy=PlayerPrefs.GetInt ("Total Enemies Kill In Mission"+((int)(i/10+1)));
					int targetEnemy = PlayerPrefs.GetInt ("Total Enemy In Mission "+((int)(i/10+1)));

				

					if(targetEnemy!=0)
					{
				     percentage1 = (int)(killEnemy * 100 / targetEnemy);
					int p=PlayerPrefs.GetInt ("Temp_percentage =" + i);


						percentage1=Mathf.Clamp (percentage1,-10,100);

				//	if(p<percentage1)
					    PlayerPrefs.SetInt ("Temp_percentage =" + i, percentage1);

					}

				}

			}
			////////mission 
			if (i == 8 || i == 18|| i == 28 || i == 38||i == 48||i == 58||i == 68||i == 78||i == 88||i == 98) {



				if (PlayerPrefs.GetInt ("TaskCompleted"+i) == 0) {


					int killEnemy=PlayerPrefs.GetInt ("Total Enemies Kill In Mission"+((int)(i/10+1+10)));
					int targetEnemy = PlayerPrefs.GetInt ("Total Enemy In Mission "+((int)(i/10+1+10)));

				

					if(targetEnemy!=0)
					{
						percentage1 = (int)(killEnemy * 100 / targetEnemy);
						int p=PlayerPrefs.GetInt ("Temp_percentage =" + i);


						percentage1=Mathf.Clamp (percentage1,-10,100);

						//	if(p<percentage1)
						PlayerPrefs.SetInt ("Temp_percentage =" + i, percentage1);
					
					}

							}

			}
			if (i == 3 || i == 13 || i == 23 || i == 33||i == 43||i == 53||i == 63||i == 73||i == 83||i == 93) {


				if (PlayerPrefs.GetInt ("TaskCompleted"+i) == 0) {

					if (Target [i] != 0)
						percentage1 = (int)(totalheadshoot * 100 / Target [i]);
					else
						percentage1 = 0;

					PlayerPrefs.SetInt ("Temp_percentage =" + i, percentage1);
				


				}

			}


			if (i == 4 || i == 14 || i == 24 || i == 34||i == 44||i == 54||i == 64||i == 74||i == 84||i == 94) {


				if (PlayerPrefs.GetInt ("TaskCompleted"+i) == 0) {

					if (Target [i] != 0)
						percentage1 = (int)(TotalKillBy_sniper * 100 / Target [i]);
					else
						percentage1 = 0;

					PlayerPrefs.SetInt ("Temp_percentage =" + i, percentage1);



				}

			}



			if (i == 5 || i == 15 || i == 25 || i == 35||i == 45) {
				
				if (PlayerPrefs.GetInt ("TaskCompleted"+i) == 0) {

					if (Target [i] != 0)
						percentage1 = (int)(TotalKillBy_Shotgun * 100 / Target [i]);
					else
						percentage1 = 0;
					PlayerPrefs.SetInt ("Temp_percentage =" + i, percentage1);



				}

			}


			if (i == 55 || i == 65 || i == 75 || i == 85||i == 95) {

				if (PlayerPrefs.GetInt ("TaskCompleted"+i) == 0) {

					if (Target [i] != 0)
						percentage1 = (int)(TotalKillBy_M4 * 100 / Target [i]);
					else
						percentage1 = 0;
					PlayerPrefs.SetInt ("Temp_percentage =" + i, percentage1);



				}

			}


			if (i == 6 || i == 16 || i == 26 || i == 36||i == 46) {

				if (PlayerPrefs.GetInt ("TaskCompleted"+i) == 0) {

					if (Target [i] != 0)
						percentage1 = (int)(TotalKillBy_AK47 * 100 / Target [i]);
					else
						percentage1 = 0;
					PlayerPrefs.SetInt ("Temp_percentage =" + i, percentage1);



				}

			}


			if (i == 56 || i == 66 || i == 76 || i == 86||i == 96) {

				if (PlayerPrefs.GetInt ("TaskCompleted"+i) == 0) {

					if (Target [i] != 0)
						percentage1 = (int)(TotalKillBy_M9 * 100 / Target [i]);
					else
						percentage1 = 0;
					PlayerPrefs.SetInt ("Temp_percentage =" + i, percentage1);
				


				}

			}


			if (i == 7 || i == 17 || i == 27 || i == 37||i == 47) {

				if (PlayerPrefs.GetInt ("TaskCompleted"+i) == 0) {

					if (Target [i] != 0)
						percentage1 = (int)(TotalKillBy_MP5 * 100 / Target [i]);
					else
						percentage1 = 0;
					PlayerPrefs.SetInt ("Temp_percentage =" + i, percentage1);



				}

			}



			if (i == 57 || i == 57 || i == 57 || i == 57||i == 57) {

				if (PlayerPrefs.GetInt ("TaskCompleted"+i) == 0) {

					if (Target [i] != 0)
						percentage1 = (int)(TotalKillBy_FNP* 100 / Target [i]);
					else
						percentage1 = 0;
					PlayerPrefs.SetInt ("Temp_percentage =" + i, percentage1);



				}

			}



			if (i == 9 || i == 19 || i == 29 || i == 39|| i == 49|| i == 59|| i == 69|| i == 79|| i == 89|| i == 99) {



				if (PlayerPrefs.GetInt ("TaskCompleted"+i) == 0) {

					if (Target [i] != 0)
						percentage1 = (int)(TotalDistance_shot * 100 / Target [i]);
					else
						percentage1 = 0;
					PlayerPrefs.SetInt ("Temp_percentage =" + i, percentage1);
				


				}

			}
			//PlayerPrefs.SetInt ("Temp_percentage =" + i, 0);
			//PlayerPrefs.SetInt ("TaskCompleted" + i, 0);
		}


		bool istaskcompleted;
		int percentage;
		totalquest = 0;
		PlayerPref.TotalQuest = 0;
		foreach (Transform prnt in transform) {


			if (prnt.name == "quest1 ("+(totalquest+1)+")") {

				//PlayerPrefs.SetInt("TaskCompleted" + totalquest,0);
				if (PlayerPrefs.GetInt ("TaskCompleted" + totalquest) == 0) {

					percentage=  PlayerPrefs.GetInt("Temp_percentage ="+totalquest);

					if (percentage >= 100)
						PlayerPref.TotalQuest = PlayerPref.TotalQuest + 1;
				} else {

					percentage = PlayerPrefs.GetInt("Temp_percentage ="+totalquest);
				}


				quest.Add (prnt.gameObject);
				//percentage_acievement.Add (Percentage_accievemetn[totalquest]);
				//totalquest++;
				items.Add(new QuestItem {No=totalquest,Percentage = percentage,Task=QuestTask[totalquest],medal=medal[totalquest]});
				//prnt.gameObject.transform.FindChild ("Task").GetComponent<Text> ().text = QuestTask [totalquest];
				//prnt.gameObject.transform.FindChild("slider_percentage").GetComponent<Slider>().value=Percentage_accievemetn[totalquest];
				totalquest++;
			}
		}




		items.RemoveRange (0, items.Count);
		quest.Clear ();
		items = items.OrderByDescending (w => w.Percentage).ToList();
		LogItems("Sorted");


		TextTotalQuest.text = PlayerPref.TotalQuest.ToString("00") + "";
		//SetQuestInDecending ();
	}


	public Text TextTotalQuest;
	public void resetQuest()
	{

		items.RemoveRange (0, items.Count);
		quest.Clear ();




		bool istaskcompleted;
		int percentage;
		totalquest = 0;
		foreach (Transform prnt in transform) {


			if (prnt.name == "quest1 ("+(totalquest+1)+")") {


				if (PlayerPrefs.GetInt ("TaskCompleted" + totalquest) == 0) {
					
					percentage=  PlayerPrefs.GetInt("Temp_percentage ="+totalquest);
					//if (percentage >= 100)
					//	PlayerPref.TotalQuest = PlayerPref.TotalQuest + 1;
				} else {
					
					percentage = -10;
				}


				quest.Add (prnt.gameObject);

				items.Add(new QuestItem {No=totalquest,Percentage = percentage,Task=QuestTask[totalquest],medal=medal[totalquest]});
				totalquest++;
			}
		}



		items = items.OrderByDescending (w => w.Percentage).ToList();
		LogItems("Sorted");
		TextTotalQuest.text = PlayerPref.TotalQuest.ToString("00")+ "";
	}



	void LogItems (string title)
	{


		Transform tempNo;
		for(int i = 0; i < items.Count; i ++)
		{
			

			quest [i].gameObject.transform.Find ("slider_percentage").gameObject.SetActive (true);
			quest [i].gameObject.transform.Find ("Txt_percent").gameObject.SetActive (true);
			quest [i].gameObject.transform.Find ("Completed").gameObject.SetActive (false);
			quest [i].gameObject.transform.Find ("GOOD").gameObject.SetActive (false);
			quest [i].gameObject.transform.Find ("Text_medal").gameObject.SetActive (true);
			quest [i].gameObject.transform.Find ("Claim").gameObject.SetActive (false);



			quest[i].gameObject.transform.Find("Txt_percent").GetComponent<Text>().text=items[i].Percentage+"%";
			quest[i].gameObject.transform.Find("Text_medal").GetComponent<Text>().text="+"+items[i].medal;
			tempNo = quest [i].gameObject.transform.Find ("Claim");
			tempNo.gameObject.transform.Find ("No").GetComponent<Slider> ().value = items [i].No;

			tempNo = quest [i].gameObject.transform.Find ("Claim");
			tempNo.gameObject.transform.Find ("Price").GetComponent<Slider> ().value = items[i].medal;
			quest[i].gameObject.transform.Find("slider_percentage").GetComponent<Slider>().value=items[i].Percentage;
			quest [i].gameObject.transform.Find ("Task").GetComponent<Text> ().text = items [i].Task;
			if (items [i].Percentage >= 100) {


				quest [i].gameObject.transform.Find ("slider_percentage").gameObject.SetActive (false);
				quest [i].gameObject.transform.Find ("Txt_percent").gameObject.SetActive (false);
				quest [i].gameObject.transform.Find ("Claim").gameObject.SetActive (true);

			} else {





				if (items [i].Percentage >= 0) {

					quest [i].gameObject.transform.Find ("Completed").gameObject.SetActive (false);
					quest [i].gameObject.transform.Find ("slider_percentage").gameObject.SetActive (true);
					quest [i].gameObject.transform.Find ("Txt_percent").gameObject.SetActive (true);


				} else {

					quest [i].gameObject.transform.Find ("slider_percentage").gameObject.SetActive (false);
					quest [i].gameObject.transform.Find ("Txt_percent").gameObject.SetActive (false);
					quest [i].gameObject.transform.Find ("Completed").gameObject.SetActive (true);
					quest [i].gameObject.transform.Find ("GOOD").gameObject.SetActive (true);
					quest [i].gameObject.transform.Find ("Text_medal").gameObject.SetActive (false);
			
				}





			}


		}
	}







}
