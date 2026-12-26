//InputControl.cs by Azuline Studios© All Rights Reserved
//Manages button and axis input to be read by the other scripts.
using UnityEngine;
using System.Collections;

public class InputControl : MonoBehaviour {

	private FPSPlayer FPSPlayerComponent;
	
	//button states that are accessed by the other scripts
	[HideInInspector]
	public bool fireHold;
	[HideInInspector]
	public bool firePress;
	[HideInInspector]
	public bool reloadPress;
	[HideInInspector]
	public bool fireModePress;
	[HideInInspector]
	public bool jumpHold;
	[HideInInspector]
	public bool jumpPress;
	[HideInInspector]
	public bool crouchHold;
	[HideInInspector]
	public bool proneHold;
	[HideInInspector]
	public bool sprintHold;
	[HideInInspector]
	public bool zoomHold;
	[HideInInspector]
	public bool zoomPress;
	[HideInInspector]
	public bool leanLeftHold;
	[HideInInspector]
	public bool leanRightHold;
	[HideInInspector]
	public bool useHold;
	[HideInInspector]
	public bool usePress;
	[HideInInspector]
	public bool usePressUp;
	[HideInInspector]
	public bool toggleCameraHold;
	[HideInInspector]
	public bool toggleCameraDown;
	[HideInInspector]
	public bool grenadeHold;
	[HideInInspector]
	public bool deadzonePress;
	[HideInInspector]
	public bool meleePress;
	[HideInInspector]
	public bool flashlightPress;
	[HideInInspector]
	public bool holsterPress;
	[HideInInspector]
	public bool dropPress;
	[HideInInspector]
	public bool bulletTimePress;
	[HideInInspector]
	public bool moveHold;
	[HideInInspector]
	public bool movePress;
	[HideInInspector]
	public bool throwHold;
	[HideInInspector]
	public bool helpPress;
	[HideInInspector]
	public bool menuPress;
	[HideInInspector]
	public bool pausePress;
	[HideInInspector]
	public bool selectNextPress;
	[HideInInspector]
	public bool selectPrevPress;
	[HideInInspector]
	public bool selectGrenPress;
	[HideInInspector]
	public bool selectWeap1Press;
	[HideInInspector]
	public bool selectWeap2Press;
	[HideInInspector]
	public bool selectWeap3Press;
	[HideInInspector]
	public bool selectWeap4Press;
	[HideInInspector]
	public bool selectWeap5Press;
	[HideInInspector]
	public bool selectWeap6Press;
	[HideInInspector]
	public bool selectWeap7Press;
	[HideInInspector]
	public bool selectWeap8Press;
	[HideInInspector]
	public bool selectWeap9Press;
	[HideInInspector]
	public bool selectWeap0Press;
	
	[HideInInspector]
	public float mouseWheel;
	
	[HideInInspector]
	public bool leftHold;
	[HideInInspector]
	public bool rightHold;
	[HideInInspector]
	public bool forwardHold;
	[HideInInspector]
	public bool backHold;
	[HideInInspector]
	public float moveXButton;
	[HideInInspector]
	public float moveYButton;
	
	//gamepad input axes
	[HideInInspector]
	public float deadzone = 0.15f;
	private Vector2 moveInput;
	private Vector2 lookInput;
	
	//combined button and axis inputs for moving
	[HideInInspector]
	public float moveX;
	[HideInInspector]
	public float moveY;
	//combined button and axis inputs for looking
	[HideInInspector]
	public float lookX;
	[HideInInspector]
	public float lookY;
	
	//Xbox 360 dpad controls (button held)
	[HideInInspector]
	public bool xboxDpadLeftHold;
	[HideInInspector]
	public bool xboxDpadRightHold;
	[HideInInspector]
	public bool xboxDpadUpHold;
	[HideInInspector]
	public bool xboxDpadDownHold;
	
	//Xbox 360 dpad controls (button press)
	[HideInInspector]
	public bool xboxDpadLeftPress;
	[HideInInspector]
	public bool xboxDpadRightPress;
	[HideInInspector]
	public bool xboxDpadUpPress;
	[HideInInspector]
	public bool xboxDpadDownPress;
	
	private bool xbdpLstate;
	private bool xbdpRstate;
	private bool xbdpUstate;
	private bool xbdpDstate;
	private GP_manager Ob_GPmanaer=null;
	public int range;
	void Start () {
		FPSPlayerComponent = GetComponent<FPSPlayer>();

		if (PlayerPref.is_apply_chang) {
			Ob_GPmanaer = GameObject.Find ("GP_Manager").GetComponent<GP_manager> ();
		}
	}
	
	void Update () {
		PlayerPref.Range_AutoFire = range;
		if(FPSPlayerComponent && !FPSPlayerComponent.restarting){
		
			//player movement buttons
			leftHold = ControlFreak2.CF2Input.GetButton("Left");
			rightHold = ControlFreak2.CF2Input.GetButton("Right");
			forwardHold = ControlFreak2.CF2Input.GetButton("Forward");
			backHold = ControlFreak2.CF2Input.GetButton("Back");
			
			//cancel player movement if opposite buttons are held at the same time
			if(leftHold && !rightHold){
				moveXButton = -1.0f;
			}else if(rightHold && !leftHold){
				moveXButton = 1.0f;	
			}else{
				moveXButton = 0.0f;	
			}
			
			if(forwardHold && !backHold){
				moveYButton = 1.0f;
			}else if(backHold && !forwardHold){
				moveYButton = -1.0f;	
			}else{
				moveYButton = 0.0f;	
			}
			
			//scaled radial deadzone for joysticks for smooth player movement ramp from deadzone
			moveInput = new Vector2(ControlFreak2.CF2Input.GetAxis("Joystick Move X"), ControlFreak2.CF2Input.GetAxis("Joystick Move Y"));
			if(moveInput.magnitude < deadzone){
				moveInput = Vector2.zero;
			}else{
				moveInput = moveInput.normalized * ((moveInput.magnitude - deadzone) / (1 - deadzone));
			}
			//moveInput = moveInput * 5;

			moveInput = moveInput * 5;
			if (moveInput.magnitude >= 4.8f) {

				sprintHold = true;
			}
			else
				sprintHold = false;


			if (moveInput.magnitude > 0.8f) {
			}
			lookInput = new Vector2(ControlFreak2.CF2Input.GetAxis("Joystick Look X"), ControlFreak2.CF2Input.GetAxis("Joystick Look Y"));
			if(lookInput.magnitude < deadzone){
				lookInput = Vector2.zero;
			}else{
				lookInput = lookInput.normalized * ((lookInput.magnitude - deadzone) / (1 - deadzone));
			}
			
			//combine button and axis input for player movement
			moveX = Mathf.Clamp(moveXButton + moveInput.x, -1.0f, 1.0f);
			moveY = Mathf.Clamp(moveYButton + moveInput.y, -1.0f, 1.0f);
			
			//combine mouse and axis input for player looking (accelerate axis input)
			lookX = ControlFreak2.CF2Input.GetAxisRaw("Mouse X") + AccelerateInput(lookInput.x);
			lookY = ControlFreak2.CF2Input.GetAxisRaw("Mouse Y") + AccelerateInput(lookInput.y);



//			if (PlayerPref.IsZoom) {
//
//
//
//				//if(lookInput.magnitude!=0)
//				if (Ob_GPmanaer != null) {
//
//					Ob_GPmanaer.Zoom_out ();
//				}
//			}



			//manage zoom and fire inputs and determine if xbox 360 triggers have been pressed or held
			if(ControlFreak2.CF2Input.GetAxisRaw("Xbox R Trigger") > 0.1f || ControlFreak2.CF2Input.GetButton("Fire")){
				fireHold = true;
			}else{
				fireHold = false;	
			}
			
			if(ControlFreak2.CF2Input.GetAxisRaw("Xbox L Trigger") > 0.1f || ControlFreak2.CF2Input.GetButton("Zoom")){
				zoomHold = true;
			}else{
				zoomHold = false;	
			}
					
			//determine if the Xbox 360 dpad buttons have been pressed or held
			if(ControlFreak2.CF2Input.GetAxis("Xbox Dpad X") > 0.0f){
				xboxDpadRightHold = true;
				xboxDpadLeftHold = false;
				xbdpLstate = false;
				if(!xbdpRstate){
					xboxDpadRightPress = true;
					xbdpRstate = true;
				}else{
					xboxDpadRightPress = false;
				}
			}else if(ControlFreak2.CF2Input.GetAxis("Xbox Dpad X") < 0.0f){
				xboxDpadRightHold = false;
				xboxDpadLeftHold = true;
				xbdpRstate = false;
				if(!xbdpLstate){
					xboxDpadLeftPress = true;
					xbdpLstate = true;
				}else{
					xboxDpadLeftPress = false;
				}
			}else{
				xboxDpadRightHold = false;
				xboxDpadLeftHold = false;
				xboxDpadRightPress = false;
				xboxDpadLeftPress = false;
				xbdpLstate = false;
				xbdpRstate = false;
			}
			
			if(ControlFreak2.CF2Input.GetAxis("Xbox Dpad Y") > 0.0f){
				xboxDpadUpHold = true;
				xboxDpadDownHold = false;
				xbdpDstate = false;
				if(!xbdpUstate){
					xboxDpadUpPress = true;
					xbdpUstate = true;
				}else{
					xboxDpadUpPress = false;
				}
			}else if(ControlFreak2.CF2Input.GetAxis("Xbox Dpad Y") < 0.0f){
				xboxDpadUpHold = false;
				xboxDpadDownHold = true;
				xbdpUstate = false;
				if(!xbdpDstate){
					xboxDpadDownPress = true;
					xbdpDstate = true;
				}else{
					xboxDpadDownPress = false;
				}
			}else{
				xboxDpadUpHold = false;
				xboxDpadDownHold = false;
				xboxDpadUpPress = false;
				xboxDpadDownPress = false;
				xbdpUstate = false;
				xbdpDstate = false;
			}
			
			//read button input and set the button state vars for use by the other scripts
			mouseWheel = ControlFreak2.CF2Input.GetAxis("Mouse Scroll Wheel");
			
			firePress = ControlFreak2.CF2Input.GetButtonDown("Fire");
			zoomPress = ControlFreak2.CF2Input.GetButtonDown("Zoom");



			if (ControlFreak2.CF2Input.GetButtonDown ("Zoom")&&zoomHold==false) {
			}
			reloadPress = ControlFreak2.CF2Input.GetButtonDown("Reload");
			fireModePress = ControlFreak2.CF2Input.GetButtonDown("Fire Mode");
			jumpHold = ControlFreak2.CF2Input.GetButton("Jump");
			jumpPress = ControlFreak2.CF2Input.GetButtonDown("Jump");
			crouchHold = ControlFreak2.CF2Input.GetButton("Crouch");
			proneHold = ControlFreak2.CF2Input.GetButton("Prone");
			//sprintHold = ControlFreak2.CF2Input.GetButton("Sprint");
			leanLeftHold = ControlFreak2.CF2Input.GetButton("Lean Left");
			leanRightHold = ControlFreak2.CF2Input.GetButton("Lean Right");

//			if(!PlayerPref.is_apply_chang){
	//		useHold = ControlFreak2.CF2Input.GetButton("Use");
	//		usePress = ControlFreak2.CF2Input.GetButtonDown("Use");
		//    usePressUp = ControlFreak2.CF2Input.GetButtonUp("Use");
//				//Debug.Log (PlayerPref.is_apply_chang+"ssssssssssssss");
//			}
			toggleCameraHold = ControlFreak2.CF2Input.GetButton("Toggle Camera");
			toggleCameraDown = ControlFreak2.CF2Input.GetButtonDown("Toggle Camera");


			if (PlayerPref.TotalGrenade>=1) {
							if (ControlFreak2.CF2Input.GetButtonDown ("Throw Grenade")) {
				
					      grenadeHold = true;
					       Invoke("grenadethrougDelay",0.1f);
		
							}

		}

			meleePress = ControlFreak2.CF2Input.GetButtonDown("Melee Attack");
			flashlightPress = ControlFreak2.CF2Input.GetButtonDown("Toggle Flashlight");
			holsterPress = ControlFreak2.CF2Input.GetButtonDown("Holster Weapon");
			dropPress = ControlFreak2.CF2Input.GetButtonDown("Drop Weapon");
			bulletTimePress = ControlFreak2.CF2Input.GetButtonDown("Bullet Time");
			deadzonePress = ControlFreak2.CF2Input.GetButtonDown("Toggle Deadzone Aiming");
			helpPress = ControlFreak2.CF2Input.GetButtonDown("Help");
			menuPress = ControlFreak2.CF2Input.GetButtonDown("Main Menu");
			pausePress = ControlFreak2.CF2Input.GetButtonDown("Pause");
			selectNextPress = ControlFreak2.CF2Input.GetButtonDown("Select Next Weapon");
			selectPrevPress = ControlFreak2.CF2Input.GetButtonDown("Select Previous Weapon");
			selectGrenPress = ControlFreak2.CF2Input.GetButtonDown("Select Next Grenade");
			selectWeap1Press = ControlFreak2.CF2Input.GetButtonDown("Select Weapon 1");
			selectWeap2Press = ControlFreak2.CF2Input.GetButtonDown("Select Weapon 2");
			selectWeap3Press = ControlFreak2.CF2Input.GetButtonDown("Select Weapon 3");
			selectWeap4Press = ControlFreak2.CF2Input.GetButtonDown("Select Weapon 4");
			selectWeap5Press = ControlFreak2.CF2Input.GetButtonDown("Select Weapon 5");
			selectWeap6Press = ControlFreak2.CF2Input.GetButtonDown("Select Weapon 6");
			selectWeap7Press = ControlFreak2.CF2Input.GetButtonDown("Select Weapon 7");
			selectWeap8Press = ControlFreak2.CF2Input.GetButtonDown("Select Weapon 8");
			selectWeap9Press = ControlFreak2.CF2Input.GetButtonDown("Select Weapon 9");
			selectWeap0Press = ControlFreak2.CF2Input.GetButtonDown("Select Weapon 0");

		}else{
			fireHold = false;//stop shooting if level is restarting
		}





//			RaycastHit hit;
//			if (Physics.Raycast (mainCamera.transform.position, mainCamera.transform.forward, out hit,PlayerPref.Range_AutoFire)) {
//			//Debug.Log (PlayerPref.CurrentWeaponName);
//
//
//
//			if (hit.transform.root.name == "Enemy"||hit.transform.root.name == "MachineGun"||hit.transform.root.name == "Suicider") {
//
//				if (PlayerPref.CurrentWeaponName != "Sniper"&&PlayerPref.AutoFire&&PlayerPref.CurrentWeaponName != "Knife") {
//
//
//
//
//						fireHold = true;
//						firePress = true;
//					if (PlayerPref.CurrentWeaponName == "M9") {
//						//PlayerPref.CurrentGun.gameObject.GetComponent<WeaponBehavior> ().fireModeSelectable = true;
//						//PlayerPref.CurrentGun.gameObject.GetComponent<WeaponBehavior> ().semiAuto = false;
//						//PlayerPref.CurrentGun.gameObject.GetComponent<WeaponBehavior> ().burstFire = false;
//					}
//	
//					}
//
//					if (Ob_GPmanaer != null)
//						Ob_GPmanaer.CrossHairColer_red();
//				} else {
//					if (Ob_GPmanaer != null)
//						Ob_GPmanaer.CrossHairColer_white();
//				}
//			}







	
	}


	private void delyfiretrue()
	{
		fireHold = false;
		firePress = false;
	}
	private void delayfirefalse()
	{
		fireHold = true;
		firePress = true;

	}

	public Camera mainCamera;
	//accelerate axis input for easier control and reduction of axis drift (deadzone improvement)
	float AccelerateInput(float input){
		float inputAccel;
		inputAccel = ((1.0f/8.0f) * input * (Mathf.Abs(input)*8.0f)) * Time.smoothDeltaTime * 60.0f;
		return inputAccel;
	}



	public void pickup()
	{

		if (wait) {
			usePress = true;
			useHold = true;
			Invoke ("smalldelay", 0.07002f);
		}
		//Invoke ("smalldelay",0.1f);
	}
	private  bool wait=true;
	private void smalldelay()
	{


		usePressUp = true;
		usePress = false;
		useHold = false;
		wait = false;

		Invoke ("ordalay",1f);

	}

	private void ordalay()
	{
		wait = true;
	}


	private void grenadethrougDelay()
	{
		grenadeHold=false;
	}


	
}
