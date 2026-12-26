using UnityEngine;
using System.Collections;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class GUIText_Color : MonoBehaviour
{
	public Color labelColor;
	void Awake()
	{
		this.GetComponent<Text>().material.color = labelColor;
	}
}
