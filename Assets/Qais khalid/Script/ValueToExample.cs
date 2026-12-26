using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class ValueToExample : MonoBehaviour {
	public int score = 0;
	public int bonus = 15;
	public Color initialColor;
	public Vector3 initialScale;
	public Text scoreDisplay;
	public AudioSource ads;
	
	void Awake(){
		initialColor = GetComponent<Renderer>().material.color;
		initialScale = new Vector3(transform.localScale.x,transform.localScale.y,transform.localScale.z);
	}
	
	void OnMouseDown(){
		//iTween will ignore additional calls on a gameObject that have all of the same properties so we need to interrupt current iTweens:
		//Remember: iTween follows the "Doesn't Destroy Duplicates" approach.
		iTween.Stop(gameObject);
		//ads.pitch = 1;
		//increment the score:
		iTween.ValueTo(gameObject,iTween.Hash("from",score,"to",score+bonus,"time",1,"onUpdate","UpdateScoreDisplay","onComplete","stop_audio"));
		score+=bonus;
	}	
	
	void OnMouseUp(){
		//reset:
		GetComponent<Renderer>().material.color = initialColor;
		transform.localScale = initialScale;
		
		//visual feedback:
		iTween.ColorFrom(gameObject,new Color(1f,1f,.1f),.3f);
		iTween.ScaleFrom(gameObject,new Vector3(1.5f,initialScale.y,1.5f),.5f);
	}	
	
	void UpdateScoreDisplay(int newScore){
		scoreDisplay.text = "High Score: " + newScore.ToString();
		if (ads.isPlaying == false) {
			ads.Play ();
		}
	}

	void stop_audio()
	{
		ads.Stop ();
	}
}