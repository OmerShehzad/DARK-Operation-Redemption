using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour {

	public GameObject ExitDialogue;
	public GameObject levelselection;
	public GameObject settingpanel;
	public GameObject Helppanel;
	public GameObject volumepanel;
	public Slider slider;
	public AudioSource soundSource;
	public AudioClip clickSound, hoverSound;

	void start()
	{
		slider.value = PlayerPrefs.GetFloat ("volume");
		OnSliderBarValueChange ();
	}

	public void  OnSliderBarValueChange ()
	{
		AudioListener.volume = slider.value;
		PlayerPrefs.SetFloat ("volume", slider.value);
	}
	public void onclicksound()
	{
		soundSource.PlayOneShot (clickSound);
	}
	public void onclickhoversound()
	{
		//soundSource.PlayOneShot (havorSound);
	}

	public void Play()
	{
		onclicksound ();
		SceneManager.LoadScene (1);
	}
	public void Exit()
	{
		onclicksound ();
		ExitDialogue.SetActive (true);
	}

	public void setting()
	{
		onclicksound ();
		settingpanel.SetActive (true);
		levelselection.SetActive (false);
	}
	public void help()
	{
		onclicksound ();
		Helppanel.SetActive (true);
		levelselection.SetActive (false);
	}

	public void back()
	{
		onclicksound ();
		levelselection.SetActive (true);
		settingpanel.SetActive (false);
	}
	public void ok()
	{
		onclicksound ();
		levelselection.SetActive (true);
		Helppanel.SetActive (false);
		volumepanel.SetActive (false);
	}

	public void Onvulome()
	{
		onclicksound ();
		volumepanel.SetActive (true);
		settingpanel.SetActive (false);

		
	}
	public void MoreApps()
	{
		Application.OpenURL ("");
	}
	public void RateUs()
	{
		Application.OpenURL ("");
	}
	public void ExitYes()
	{
		onclicksound ();
		Application.Quit ();
	}
	public void ExitNo()
	{
		onclicksound ();
		ExitDialogue.SetActive (false);
	}
}
