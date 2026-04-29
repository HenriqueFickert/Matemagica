using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable] public enum ColorEnum {red, blue, yellow, orange, green, violet, invalid};

[System.Serializable]
public struct ElementColor{
	public ColorEnum color;
	public Sprite potionSprite;
	public Sprite highPotionSprite;
	public Sprite powderSprite;
	public Sprite highPowderSprite;
	public Sprite assist;
	public List<string> askTexts;
	public List<string> positiveFeedbacks;
	public List<string> negativeFeedbacks;
}


