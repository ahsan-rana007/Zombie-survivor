using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class ITEM
{
	public string itemName {get; set;}
	public string itemType{get; set;}
	public int startPos { get; set; }
}

public class SortedItems : MonoBehaviour
{
	public List<ITEM> items = new List<ITEM>();

	void Start ()
	{
		items.Add(new ITEM {itemName = "ITEM64", itemType = "ITEMTYPE4", startPos = 4});
		items.Add(new ITEM {itemName = "ITEM75", itemType = "ITEMTYPE1", startPos = 2});
		items.Add(new ITEM {itemName = "ITEM05", itemType = "ITEMTYPE1", startPos = 5});
		items.Add(new ITEM {itemName = "ITEM01", itemType = "ITEMTYPE1", startPos = 1});

		LogItems("Unsorted");

		items = items.OrderBy(w => w.startPos).ToList();

		LogItems("Sorted");
	}


	void LogItems (string title)
	{
		//Debug.Log(title);

		for(int i = 0; i < items.Count; i ++)
		{
//			Debug.Log("ITEM" + i + " = " + items[i].startPos + "  " + items[i].itemName);
		}
	}
}

