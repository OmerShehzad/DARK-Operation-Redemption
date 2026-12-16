using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class trigger5 : MonoBehaviour {

public GameObject DummyPlayer1;
public GameObject CameraL11;
public GameObject LC;
public GameObject MMm;
public GameObject VB;
public GameObject MainCamera;
public GameObject M4;
public GameObject Psitol;
public GameObject shotgun;



void OnTriggerEnter(Collider col){
	if (col.gameObject.tag == "Player") {
			if (LC.gameObject.GetComponent<Level1Controller> ().CountDeath == 4) {
				LC.gameObject.GetComponent<Level1Controller> ().Ll2Flag = true;
				CameraL11.SetActive (true);
				DummyPlayer1.SetActive (true);
				MMm.SetActive (true);
				VB.SetActive (false);
				MainCamera.SetActive (false);
				M4.SetActive (false);
				Psitol.SetActive (false);
				shotgun.SetActive (false);
				//print("his");

			}
		}
	}
}
