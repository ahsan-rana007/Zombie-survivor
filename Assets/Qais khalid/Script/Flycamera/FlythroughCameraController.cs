using UnityEngine;
using System.Collections;

public class FlythroughCameraController : MonoBehaviour {
	public Transform[] movePath;
	public Transform[] lookPath;
	public Transform lookTarget;
	public float percentage;
	
	private float redPosition = .16f;
	private float bluePosition = .53f;
	private float greenPosition = 1;
	



	public GameObject WaveManger;

	public GameObject FlayingCamera;

	//public GameObject Menu;
	//public GameObject Fire;





	// GAui objects of title text
	//public GAui title;

	private Camera playerCamera;

	void Awake ()
	{


		if(enabled)
		{
			// Set GSui.Instance.m_AutoAnimation to false in Awake() will let you control all GUI Animator elements in the scene via scripts.
			GSui.Instance.m_AutoAnimation = false;
		}
	}

	public float staytimeflycamera = 0.7f;

	void Start(){



		if(GameObject.Find ("Menu_main"))
			GameObject.Find ("Menu_main").SetActive (false);



		if(GameObject.Find ("CF2-Canvas"))
			GameObject.Find ("CF2-Canvas").SetActive (false);

	
		playerCamera = GameObject.Find ("Main Camera").GetComponent<Camera>();
		playerCamera.farClipPlane = 5;
		Invoke ("moveCAmera",staytimeflycamera);

	}
		
	void moveCAmera()
	{
		
		SlideTo (1);
	}

	void OnGUI(){
	//	percentage=GUI.VerticalSlider(new Rect(Screen.width-20,20,15,Screen.height-40),percentage,1,0);
		iTween.PutOnPath(gameObject,movePath,percentage);
		iTween.PutOnPath(lookTarget,lookPath,percentage);
		transform.LookAt(iTween.PointOnPath(lookPath,percentage));
	}
	
	void OnDrawGizmos(){
		iTween.DrawPath(movePath,Color.magenta);
		iTween.DrawPath(lookPath,Color.cyan);
		Gizmos.color=Color.black;
		Gizmos.DrawLine(transform.position,lookTarget.position);
	}
	
	void SlideTo(float position){
		iTween.Stop(gameObject);
		iTween.ValueTo(gameObject,iTween.Hash("from",percentage,"to",position,"time",10,"eassetype",iTween.EaseType.easeInOutCubic,"onupdate","SlidePercentage","onstart","StartAnimation","oncomplete","CompleteAniamtion"));	
	}
	
	void SlidePercentage(float p){
		percentage=p;
	}

	void StartAnimation()
	{
		


	}
	public int cameraFarplan = 500;
	void CompleteAniamtion()
	{


		Invoke ("delay",1.5f);



	}


	public void delay()
	{



		if (GameObject.Find ("FlyingCameraBackground")) {
			GameObject.Find ("FlyingCameraBackground").SetActive (true);
			//GameObject.Find ("FlyingCameraBackground").gameObject.GetComponent <GSui> ().MoveOut(GSui.eGUIMove.Self);
		}


		//title.gameObject.SetActive (true);
		//title.MoveOut(GSui.eGUIMove.Self);
		//Menu.SetActive (true);
		//Fire.SetActive (true);
		//Debug.Log ("End animation");
		playerCamera.farClipPlane = cameraFarplan;
		WaveManger.SetActive (true);
		Destroy (FlayingCamera);



		if (GameObject.Find ("GP_Manager")) {
			GameObject.Find ("GP_Manager").GetComponent <LevelZombieInfo> ().SetEnvironment ();
			Debug.Log ("show canva");
		}



		if(GameObject.Find ("CF2-Canvas"))
			GameObject.Find ("CF2-Canvas").SetActive (true);




	}
}
