using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class HealthBar : MonoBehaviour {

	public GameObject HBar;
	public GameObject Player;
	public CharacterDamage CD;
	public int HP;
	void Awake(){
		Player = GameObject.FindWithTag ("Player");
		HBar = this.gameObject;
		CD = this.gameObject.GetComponentInParent<CharacterDamage> ();
	}

	void Start () {
		
	}
	

	void Update () {
//		HP = CD.hitPoints;
		HBar.gameObject.transform.LookAt (Player.transform);
//		HBar.gameObject.GetComponentInChildren<Image>().fillAmount = 
	}
}
