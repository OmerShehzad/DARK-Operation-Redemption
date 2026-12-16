using UnityEngine;
using System.Collections;
using UnityEngine.UI;
public class TimeCounter : MonoBehaviour {
	public Level1Controller LC;
	public Text TimerText;
	public float Minutes;
	public float Seconds;
	bool flag=true;
	void SetTimerForEachLevel(){
		if (LC.gameObject.GetComponent<Level1Controller> ().LevelNumber == 1) {
			Minutes = 3.0f;
			Seconds = 30.0f;
		}
				if (LC.gameObject.GetComponent<Level1Controller> ().LevelNumber == 2) {
			Minutes = 7.0f;
			Seconds = 0.0f;
		}
		if (LC.gameObject.GetComponent<Level1Controller> ().LevelNumber == 3) {
			Minutes = 5.0f;
			Seconds = 30.0f;
		}
		if (LC.gameObject.GetComponent<Level1Controller> ().LevelNumber == 5) {
			Minutes = 5.0f;
			Seconds = 30.0f;
		}
		if (LC.gameObject.GetComponent<Level1Controller> ().LevelNumber == 4) {
			Minutes = 5.0f;
			Seconds = 35.0f;
		}
//		if (GPC.gameObject.GetComponent<GamePlayController> ().LevelNumber == 5) {
//			Minutes = 3.0f;
//			Seconds = 40.0f;
//		}
//		if (GPC.gameObject.GetComponent<GamePlayController> ().LevelNumber == 6) {
//			Minutes = 3.0f;
//			Seconds = 0.0f;
//		}
//		if (GPC.gameObject.GetComponent<GamePlayController> ().LevelNumber == 7) {
//			Minutes = 3.0f;
//			Seconds = 10.0f;
//		}
//		if (GPC.gameObject.GetComponent<GamePlayController> ().LevelNumber == 8) {
//			Minutes = 3.0f;
//			Seconds = 0.0f;
//		}
//		if (GPC.gameObject.GetComponent<GamePlayController> ().LevelNumber == 9) {
//			Minutes = 3.0f;
//			Seconds = 25.0f;
//		}
//		if (GPC.gameObject.GetComponent<GamePlayController> ().LevelNumber == 10) {
//			Minutes = 3.0f;
//			Seconds = 30.0f;
//		}
	}
	bool FlagforLevels = true;
	void Start()
	{
		if (FlagforLevels == true) {
			SetTimerForEachLevel ();
			FlagforLevels = false;
		}
		StartCoroutine(Wait());
	}
	void Update()
	{
		if(Seconds < 10)
		{
			TimerText.text = (Minutes + ":0" + Seconds);
		}
		if(Seconds > 9)
		{
			TimerText.text = (Minutes + ":" + Seconds);
		}

	}
	public bool LevelFailedOnCounter = false;
	public void CountDown()
	{
		if(Seconds <= 0)
		{
			MinusMinute();
			Seconds = 60;
		}
		if(Minutes >= 0)
		{
			MinusSeconds();
		}
		if(Minutes <= 0 && Seconds <= 0)
		{
			if (LC.gameObject.GetComponent<Level1Controller> ().LevelNumber == 1) {
				StopTimer();
				LevelFailedOnCounter = true;
			}
			if (LC.gameObject.GetComponent<Level1Controller> ().LevelNumber == 2) {
				StopTimer();
				LevelFailedOnCounter = true;
			}
			if (LC.gameObject.GetComponent<Level1Controller>().LevelNumber == 3) {
				StopTimer();
				LevelFailedOnCounter = true;
			}
			if (LC.gameObject.GetComponent<Level1Controller>().LevelNumber == 5) {
       		      StopTimer();
	             LevelFailedOnCounter = true;
	   }
			if (LC.gameObject.GetComponent<Level1Controller> ().LevelNumber == 4) {
				StopTimer();
				LevelFailedOnCounter = true;
			}
//			if (GPC.gameObject.GetComponent<GamePlayController> ().LevelNumber == 6) {
//				StopTimer();
//				LevelFailedOnCounter = true;
//			}
//			if (GPC.gameObject.GetComponent<GamePlayController> ().LevelNumber == 7) {
//				StopTimer();
//				LevelFailedOnCounter = true;
//			}
//			if (GPC.gameObject.GetComponent<GamePlayController> ().LevelNumber == 8) {
//				StopTimer();
//				LevelFailedOnCounter = true;
//			}
//			if (GPC.gameObject.GetComponent<GamePlayController> ().LevelNumber == 9) {
//				StopTimer();
//				LevelFailedOnCounter = true;
//			}
//			if (GPC.gameObject.GetComponent<GamePlayController> ().LevelNumber == 10) {
//				StopTimer();
//				LevelFailedOnCounter = true;
////			}
		}
		else
		{
			Start ();
		}
		if ((Minutes==3) && (Seconds<=30) && flag) {
				flag = false;
				
		}
	}
	public void MinusMinute()
	{
		Minutes -= 1;
	}
	public void MinusSeconds()
	{
		Seconds -= 1;
	}
	public IEnumerator Wait()
	{
		yield return new WaitForSeconds(1);
		CountDown();
	}
	public void StopTimer()
	{
		Seconds = 0;
		Minutes = 0;
	}
}	