using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class l4trigger : MonoBehaviour {

	public GameObject DummyPlayer;
	public GameObject CameraL1;
	public GameObject LC;

	public GameObject VB;
	public GameObject MainCamera;
	public GameObject M4;
	public GameObject Psitol;
	public GameObject shotgun;
//	public GameObject MM;


	void OnTriggerEnter(Collider col){
		if (col.gameObject.tag == "Player") {

			LC.gameObject.GetComponent<Level1Controller> ().Ll4Flag = true;
			CameraL1.SetActive (true);
			DummyPlayer.SetActive (true);
		//	MM.SetActive (true);
			VB.SetActive (false);
			MainCamera.SetActive (false);
			M4.SetActive (false);
			Psitol.SetActive (false);
			shotgun.SetActive (false);




		}
	}
}
