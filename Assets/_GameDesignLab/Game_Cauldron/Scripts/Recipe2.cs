using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Recipe2", menuName = "Potion System/Recipe2")]
public class Recipe2 : ScriptableObject{

	[Header("Target Element")]
	public ShelfElement target;

	[Header("Shelf Override")]
	[Range(2, 9)] public int ShelfElementNo = 2;
	public int actionPoints = 2;
	
	[Tooltip("Should the elements be shuffled on the shelf?")] public bool randomize = true;
	[Tooltip("Should blank positions be filled with randoms?")] public bool fillWithRandom = false;

	public ShelfElement[] elements;

}
