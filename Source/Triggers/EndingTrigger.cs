using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndingTrigger : MonoBehaviour {
	
	public GameObject LC;


	void OnTriggerEnter(Collider col)
	{
		if (col.gameObject.tag == "Player")
		{
//			LT.gameObject.GetComponent<Level1Trigger>().CameraL1.SetActive (true);
//			LT.gameObject.GetComponent<Level1Trigger>().DummyPlayer.SetActive (true);
//			LT.gameObject.GetComponent<Level1Trigger>().VB.SetActive (false);
//			LT.gameObject.GetComponent<Level1Trigger>().MainCamera.SetActive (false);
			LC.gameObject.GetComponent<Level1Controller> ().L3Flag=true;
		}
			
	}
}
