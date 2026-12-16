using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level1Trigger : MonoBehaviour {
	public GameObject DummyPlayer;
	public GameObject CameraL1;
	public GameObject LC;

	public GameObject VB;
	public GameObject MainCamera;


	void Awake()
	{
		
	}
	void OnTriggerEnter(Collider col){
		if (col.gameObject.tag == "Player") {
			CameraL1.SetActive (true);
			DummyPlayer.SetActive (true);
			VB.SetActive (false);
			MainCamera.SetActive (false);
			LC.gameObject.GetComponent<Level1Controller> ().L1Flag = true;

		}
	}
}
