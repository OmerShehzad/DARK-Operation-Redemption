using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class level1pickup : MonoBehaviour {

	public GameObject LC;


	void OnTriggerEnter(Collider col)
	{
		if (col.gameObject.tag == "Player") 
		{
			LC.gameObject.GetComponent<Level1Controller> ().L2Flag = true;
			LC.gameObject.GetComponent<Level1Controller> ().Pickup.SetActive(false);
			LC.gameObject.GetComponent<Level1Controller> ().Msteriousman.gameObject.GetComponent<MapMarker> ().enabled = true;
			LC.gameObject.GetComponent<Level1Controller> ().Trigger1.SetActive (true);

		}

	}

		 
	


}
