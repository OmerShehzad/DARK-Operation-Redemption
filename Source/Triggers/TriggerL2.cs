using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerL2 : MonoBehaviour {

	public GameObject DummyPlayer;
	public GameObject CameraL1;
	public GameObject LC;
	public GameObject MM;
	public GameObject VB;
	public GameObject MainCamera;
	public GameObject M4;
	public GameObject Psitol;
	public GameObject shotgun;



	void OnTriggerEnter(Collider col){
		if (col.gameObject.tag == "Player") {
			if (LC.gameObject.GetComponent<Level1Controller> ().CountDeath == 6) 
			{
				LC.gameObject.GetComponent<Level1Controller> ().Ll2Flag = true;
				CameraL1.SetActive (true);
				DummyPlayer.SetActive (true);
				MM.SetActive (true);
				VB.SetActive (false);
				MainCamera.SetActive (false);
				M4.SetActive (false);
				Psitol.SetActive (false);
				shotgun.SetActive (false);
				print("his");


			}
		}
	}
}
