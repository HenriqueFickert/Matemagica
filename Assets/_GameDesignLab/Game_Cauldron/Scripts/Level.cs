using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Level", menuName = "Potion System/Level")]
public class Level : ScriptableObject{
	public Recipe2[] recipes;
}
