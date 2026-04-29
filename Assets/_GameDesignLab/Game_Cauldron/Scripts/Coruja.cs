using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Coruja : MonoBehaviour{

	public GameObject container;

	void Start(){
		//container.SetActive(false);
	}
	
	public void BringToIndex(int layer){
		transform.SetSiblingIndex(layer);
	}

	public void SetHint(int set){
		print("setando ativo");
		container.SetActive(set == 1);
	}

	public void HideAndBack(){
		BringToIndex(1);
		SetHint(0);
	}

}
