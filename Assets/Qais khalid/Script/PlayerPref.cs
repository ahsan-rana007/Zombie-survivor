using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public sealed class PlayerPref {

	public static int    Fov=1;
	public static int    Score;
	public static int    Health;
	public static int    Remaining_Bullet;
	public static int    Range_AutoFire=500;
	public static int    TotalEnemy=10;
	public static int    KillEnemy=0;
	public static int    BulletLeft;
	public static int    Ammo;
	public static int    LevelNo;
	public static int    TotalDoller;
	public static int    TotalMedal;
	public static int    TotalGrenade;
	public static int    TotalArmor;
	public static int    MissionNo=1;
	public static int    TotalEnemyKills;
	public static int    HeadShoot;
	public static int    TotalHeadShoot;
	public static int    TotalQuest=0;
	public static int    primarygun=0;
	public static int    secondarygun=2;
	public static int    CurrentGunIndex = 0;
	public static int    RewardedBonus;
	public static int    DefuseBombTime;
	public static int    ExtraTask_achivement;
	public static int    TotalExtraTask;
	public static int    Total_Enemy_Instantitale=0;



	public static float  TotalTimePlayed;
	public static float  Sensitivity;

	public static bool   is_apply_chang=true;
	public static bool   Use_AutoFire=true;
	public static bool   AutoFire=true;
	public static bool   IsGameOver = false;
	public static bool   IsGamePause = false;
	public static bool   IsSoundOn=true;
	public static bool   IsMusicOn = true;
	public static bool   IsQualityLow=true;
	public static bool   IsZoom = false;
	public static bool   IsPickArmor = false;
	public static bool   IsStartArmor = false;
	public static bool   IsComeFromMenu=true;
	public static bool   IsReplayGame=false;
	public static bool   isGarnadeThrough=false;
	public static bool   isMinesTextShow=false;
	public static bool   isExtraItemPick=false;
	public static bool   isSkipCamera=false;


	public static Slider Menu_Loading;

	public static GameObject CurrentGun=null;









	public static string CurrentWeaponName="Sniper";
	public static string RewardedBonusType="Cash";
	public static string MissionTask = "Eleminate all Enemies in the first mission";
	public static string MissionName="SuicideFactory";

}
