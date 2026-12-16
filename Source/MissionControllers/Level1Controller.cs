using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class Level1Controller : MonoBehaviour {
    //work---------------------------------------
    public GameObject PistolObj;
    public GameObject ShotGunObj;
    public GameObject M4Obj;
    public Text PistolBulleteText;
    public Text ShotGunBulleteText;
    public Text M4BulleteText;
    public int CountDeath = 0;
    public bool Death=false;
    public GameObject TriggerL2;
    public GameObject Triggerl5;
    public GameObject MM2;
    public GameObject MM4;
    public GameObject MM5;

    //--------------------------------------------
    public GameObject Env1;
    public GameObject Env2;
    public GameObject Env3;
    public GameObject Env4;
    public GameObject Env5;
    public int LevelNumber ;
    public GameObject Player;

    public GameObject[] PlayerPosition;
    public bool L1Flag = false;
    public bool L2Flag = false;
    public bool L3Flag = false;
    public bool Ll2Flag = false;
    public bool Ll3Flag = false;
    public bool Ll4Flag = false;
    public bool Ll5Flag = false;
    public GameObject[] LevelObjects;
    public GameObject[] Dialogs;
    public GameObject[] CanvasObjects ;
    public GameObject Msteriousman;
    public GameObject Pickup;
    public GameObject LT;
    public GameObject Trigger1;
    public GameObject Trigger2;
    public GameObject trigger5;
    public GameObject Timer;
    public GameObject LT3;
    public GameObject LT4;
    public GameObject LevelFailDialog;
    public GameObject LevelcompleteDialog;
    public GameObject PauseDialog;

    public bool PlayerDeath= false;
    public GameObject SL1;
    public GameObject SL2;
    public GameObject SL3;
    public GameObject SL4;
    public GameObject Pause;
    public GameObject Minimap;
    public GameObject SL41;
    public GameObject SL42;
    public GameObject SL43;
    public GameObject SL44;
    public GameObject SL45;
    public GameObject Stage6;
    void Awake()
    {
        //------------------------------
        if (LevelNumber == 2) {
            PistolObj.gameObject.GetComponent<WeaponBehavior> ().maxAmmo = 3;
            ShotGunObj.gameObject.GetComponent<WeaponBehavior> ().maxAmmo = 3;
            M4Obj.gameObject.GetComponent<WeaponBehavior> ().maxAmmo = 3;
        }
        if (LevelNumber == 3) {
            PistolObj.gameObject.GetComponent<WeaponBehavior> ().maxAmmo = 4;
            ShotGunObj.gameObject.GetComponent<WeaponBehavior> ().maxAmmo = 4;
            M4Obj.gameObject.GetComponent<WeaponBehavior> ().maxAmmo = 4;
        }
        if (LevelNumber == 4) {
            PistolObj.gameObject.GetComponent<WeaponBehavior> ().maxAmmo = 4;
            ShotGunObj.gameObject.GetComponent<WeaponBehavior> ().maxAmmo = 4;
            M4Obj.gameObject.GetComponent<WeaponBehavior> ().maxAmmo = 4;
        }
        if (LevelNumber == 5) {
            PistolObj.gameObject.GetComponent<WeaponBehavior> ().maxAmmo = 4;
            ShotGunObj.gameObject.GetComponent<WeaponBehavior> ().maxAmmo = 4;
            M4Obj.gameObject.GetComponent<WeaponBehavior> ().maxAmmo = 4;
        }
        //-------------------------------
        Player.gameObject.SetActive (true);
        Timer.SetActive (true);
        Pause.SetActive (true);
        LevelNumber = PlayerPrefs.GetInt ("LevelNumber");
        // Deactivate all stage-specific objects before loading the selected stage.
        for (int i = 0; i < LevelObjects.Length; i++)
        {
            if (LevelObjects[i] != null)
            {
                LevelObjects[i].SetActive(false);
            }
        }
        CanvasObjects [0].SetActive (true);
        CanvasObjects [1].SetActive (true);
        CanvasObjects [2].SetActive (true);
        CanvasObjects [3].SetActive (true);
        CanvasObjects [8].SetActive (true);

        if (LevelNumber == 1) {
            Instantiate (Env1);
            LevelObjects [0].SetActive (true);
        }
        if (LevelNumber == 2)
        {
            Instantiate (Env2);
            LevelObjects [1].SetActive (true);
            CanvasObjects [4].SetActive (true);
            CanvasObjects [5].SetActive (true);
            CanvasObjects [6].SetActive (true);
            //CanvasObjects [7].SetActive (true);
            CanvasObjects [9].SetActive (true);
            CanvasObjects [10].SetActive (true);
            CanvasObjects [11].SetActive (true);
            CanvasObjects [12].SetActive (true);
            CanvasObjects [13].SetActive (true);
            CanvasObjects [14].SetActive (true);

        }
        if (LevelNumber == 3) {

            Instantiate (Env3);

            LevelObjects [2].SetActive (true);
            // Hide the final mission objective initially.
            LT3.SetActive(false);
            LT3.GetComponent<triggerl3>().MM.SetActive(false);

            // Enable the four enemy radar markers.
            SL1.GetComponent<MapMarker>().enabled = true;
            SL2.GetComponent<MapMarker>().enabled = true;
            SL3.GetComponent<MapMarker>().enabled = true;
            SL4.GetComponent<MapMarker>().enabled = true;
            CanvasObjects [4].SetActive (true);
            CanvasObjects [5].SetActive (true);
            CanvasObjects [6].SetActive (true);
            //CanvasObjects [7].SetActive (true);
            CanvasObjects [9].SetActive (true);
            CanvasObjects [10].SetActive (true);
            CanvasObjects [11].SetActive (true);
            CanvasObjects [12].SetActive (true);
            CanvasObjects [13].SetActive (true);
            CanvasObjects [14].SetActive (true);
        }
        if (LevelNumber == 4) {

            Instantiate (Env4);

            LevelObjects [3].SetActive (true);
            CanvasObjects [4].SetActive (true);
            CanvasObjects [5].SetActive (true);
            CanvasObjects [6].SetActive (true);
            //CanvasObjects [7].SetActive (true);
            CanvasObjects [9].SetActive (true);
            CanvasObjects [10].SetActive (true);
            CanvasObjects [11].SetActive (true);
            CanvasObjects [12].SetActive (true);
            CanvasObjects [13].SetActive (true);
            CanvasObjects [14].SetActive (true);
            Stage6.SetActive (true);
        }
        if (LevelNumber == 5) {

            Env5.SetActive(true);

            LevelObjects [4].SetActive (true);
            CanvasObjects [4].SetActive (true);
            CanvasObjects [5].SetActive (true);
            CanvasObjects [6].SetActive (true);
            //CanvasObjects [7].SetActive (true);
            CanvasObjects [9].SetActive (true);
            CanvasObjects [10].SetActive (true);
            CanvasObjects [11].SetActive (true);
            CanvasObjects [12].SetActive (true);
            CanvasObjects [13].SetActive (true);
            CanvasObjects [14].SetActive (true);
        }
    }

    void Start(){

        if (LevelNumber == 1) {

            Player.gameObject.transform.position = PlayerPosition[0].gameObject.transform.position;
        }
        if (LevelNumber == 2) {
            Player.gameObject.transform.position = PlayerPosition[1].gameObject.transform.position;

        }
        if (LevelNumber == 3)
        {
            Player.gameObject.transform.position = PlayerPosition [2].gameObject.transform.position;
        }
        if (LevelNumber == 4)
        {
            Player.gameObject.transform.position = PlayerPosition [3].gameObject.transform.position;
        }
        if (LevelNumber == 5)
        {
            Player.gameObject.transform.position = PlayerPosition [4].gameObject.transform.position;
        }
    }

    void Update(){
        //---------------------------------------------------------
        if (LevelNumber == 2) {
            PistolBulleteText.gameObject.GetComponent<Text> ().text = "Pistol: " + PistolObj.gameObject.GetComponent<WeaponBehavior> ().bulletsLeft.ToString () + "/12";
            ShotGunBulleteText.gameObject.GetComponent<Text> ().text = "ShotGun: " + ShotGunObj.gameObject.GetComponent<WeaponBehavior> ().bulletsLeft.ToString () + "/7";
            M4BulleteText.gameObject.GetComponent<Text> ().text = "M4: " + M4Obj.gameObject.GetComponent<WeaponBehavior> ().bulletsLeft.ToString () + "/30";
        }
        if (LevelNumber == 3) {
            PistolBulleteText.gameObject.GetComponent<Text> ().text = "Pistol: " + PistolObj.gameObject.GetComponent<WeaponBehavior> ().bulletsLeft.ToString () + "/13";
            ShotGunBulleteText.gameObject.GetComponent<Text> ().text = "ShotGun: " + ShotGunObj.gameObject.GetComponent<WeaponBehavior> ().bulletsLeft.ToString () + "/8";
            M4BulleteText.gameObject.GetComponent<Text> ().text = "M4: " + M4Obj.gameObject.GetComponent<WeaponBehavior> ().bulletsLeft.ToString () + "/31";
        }
        if (LevelNumber == 4) {
            PistolBulleteText.gameObject.GetComponent<Text> ().text = "Pistol: " + PistolObj.gameObject.GetComponent<WeaponBehavior> ().bulletsLeft.ToString () + "/13";
            ShotGunBulleteText.gameObject.GetComponent<Text> ().text = "ShotGun: " + ShotGunObj.gameObject.GetComponent<WeaponBehavior> ().bulletsLeft.ToString () + "/8";
            M4BulleteText.gameObject.GetComponent<Text> ().text = "M4: " + M4Obj.gameObject.GetComponent<WeaponBehavior> ().bulletsLeft.ToString () + "/31";
        }
        if (LevelNumber == 5) {
            PistolBulleteText.gameObject.GetComponent<Text> ().text = "Pistol: " + PistolObj.gameObject.GetComponent<WeaponBehavior> ().bulletsLeft.ToString () + "/13";
            ShotGunBulleteText.gameObject.GetComponent<Text> ().text = "ShotGun: " + ShotGunObj.gameObject.GetComponent<WeaponBehavior> ().bulletsLeft.ToString () + "/8";
            M4BulleteText.gameObject.GetComponent<Text> ().text = "M4: " + M4Obj.gameObject.GetComponent<WeaponBehavior> ().bulletsLeft.ToString () + "/31";
        }
        if (Death == true)
        {
            Death = false;
            CountDeath = CountDeath + 1;
            print ("Player Died: " + CountDeath);
        }
        if (LevelNumber == 2) {
            Minimap.gameObject.GetComponent<MapCanvasController> ().radarDistance = 300;
            if (CountDeath == 6) {
                TriggerL2.SetActive (true);
                MM2.SetActive (true);
                //				CountDeath = 7;

            }
        }
        if (LevelNumber == 3) {
            if (CountDeath == 4) {
                LT3.SetActive(true);
                LT3.GetComponent<MapMarker>().enabled = true;
                LT3.GetComponent<triggerl3>().MM.SetActive(true);
                CountDeath = 5;
            }
            else if (PlayerDeath == true) {
                Time.timeScale = 0;
                LevelFailDialog.SetActive (true);
            }
        }
        if (LevelNumber == 4) {
            Minimap.gameObject.GetComponent<MapCanvasController> ().radarDistance = 200;
            //MM4.SetActive (true);
            if (CountDeath == 4) {
                Time.timeScale = 0;
                LevelcompleteDialog.SetActive (true);
                CountDeath = 5;
            }
            else if (PlayerDeath == true) {
                Time.timeScale = 0;
                LevelFailDialog.SetActive (true);
            }
        }
        if (LevelNumber == 5) {
            Minimap.gameObject.GetComponent<MapCanvasController> ().radarDistance = 200;
            if (CountDeath >= 4) {
                //Time.timeScale = 0;
                trigger5.SetActive (true);
                MM5.SetActive (true);
                //print("hel");
                //LevelcompleteDialog.SetActive (true);
                //CountDeath = 5;
            }
            else if (PlayerDeath == true) {
                Time.timeScale = 0;
                LevelFailDialog.SetActive (true);
            }
        }
        //----------------------------------------------------------
        if (LevelNumber == 1) {
            if (Timer.gameObject.GetComponent<TimeCounter> ().LevelFailedOnCounter == true) {
                Time.timeScale = 0;
                LevelFailDialog.SetActive (true);
                //LevelcompleteDialog.SetActive (true);
            }


        }
        if (LevelNumber == 2) {
            if (Timer.gameObject.GetComponent<TimeCounter> ().LevelFailedOnCounter == true) {
                Time.timeScale = 0;
                LevelFailDialog.SetActive (true);
            }
            if (PlayerDeath == true) {
                Time.timeScale = 0;
                LevelFailDialog.SetActive (true);
            }
            if (LevelNumber == 3)
            {
                if (Timer.gameObject.GetComponent<TimeCounter> ().LevelFailedOnCounter == true) {
                    Time.timeScale = 0;
                    LevelFailDialog.SetActive (true);
                }

                if (PlayerDeath == true) {
                    Time.timeScale = 0;
                    LevelFailDialog.SetActive (true);
                }
            }

            if (LevelNumber == 4)
            {
                if (Timer.gameObject.GetComponent<TimeCounter> ().LevelFailedOnCounter == true) {
                    Time.timeScale = 0;
                    LevelFailDialog.SetActive (true);
                }
                if (PlayerDeath == true) {
                    Time.timeScale = 0;
                    LevelFailDialog.SetActive (true);
                }
            }
            if (LevelNumber == 5)
            {
                if (Timer.gameObject.GetComponent<TimeCounter> ().LevelFailedOnCounter == true) {
                    Time.timeScale = 0;
                    LevelFailDialog.SetActive (true);
                }
                if (PlayerDeath == true) {
                    Time.timeScale = 0;
                    LevelFailDialog.SetActive (true);
                }
            }
        }
        if (L1Flag == true) {

            StartCoroutine("Dlg1");
            L1Flag = false;

        }

        if (Ll2Flag == true)
        {
            StartCoroutine ("DLgl2");

        }
        if (L3Flag == true)
        {

            StartCoroutine ("Dlg2");

        }
        if (Ll3Flag == true)
        {
            StartCoroutine ("Dlgl3");
            Ll3Flag = false;
        }
        if (Ll5Flag == true)
        {
            StartCoroutine ("DLgl2");

        }
    }
    IEnumerator Dlg1(){
        Msteriousman.gameObject.GetComponent<MapMarker> ().enabled = false;
        CanvasObjects [0].SetActive (false);
        CanvasObjects [1].SetActive (false);
        CanvasObjects [2].SetActive (false);
        CanvasObjects [3].SetActive (false);
        CanvasObjects [8].SetActive (false);
        Dialogs [0].SetActive (true);
        yield return new WaitForSeconds (5);
        Dialogs [1].SetActive (true);
        yield return new WaitForSeconds (5);
        Dialogs [0].SetActive (false);
        Dialogs [1].SetActive (false);
        yield return new WaitForSeconds (3);
        Dialogs [2].SetActive (true);
        yield return new WaitForSeconds (5);
        Dialogs [3].SetActive (true);
        yield return new WaitForSeconds (5);
        Dialogs [2].SetActive (false);
        Dialogs [3].SetActive (false);
        yield return new WaitForSeconds (3);
        Dialogs [4].SetActive (true);
        yield return new WaitForSeconds (5);
        Dialogs [5].SetActive (true);
        yield return new WaitForSeconds (5);
        Dialogs [4].SetActive (false);
        Dialogs [5].SetActive (false);
        yield return new WaitForSeconds (3);
        L1Flag = false;
        Pickup.SetActive (true);
        LT.gameObject.GetComponent<Level1Trigger> ().CameraL1.SetActive (false);
        LT.gameObject.GetComponent<Level1Trigger> ().DummyPlayer.SetActive (false);
        LT.gameObject.GetComponent<Level1Trigger> ().VB.SetActive (true);
        LT.gameObject.GetComponent<Level1Trigger> ().MainCamera.SetActive (true);
        Pickup.gameObject.GetComponent<MapMarker> ().enabled = true;
        CanvasObjects [0].SetActive (true);
        CanvasObjects [1].SetActive (true);
        CanvasObjects [2].SetActive (true);
        CanvasObjects [3].SetActive (true);
        CanvasObjects [8].SetActive (true);
        Trigger2.SetActive (false);
    }
    //	IEnumerator Dlg3()
    //	{
    //		Dialogs [8].SetActive (true);
    //		yield return new WaitForSeconds (5);
    //	}
    IEnumerator Dlg2()
    {
        CanvasObjects [0].SetActive (false);
        CanvasObjects [1].SetActive (false);
        CanvasObjects [2].SetActive (false);
        CanvasObjects [3].SetActive (false);
        CanvasObjects [8].SetActive (false);
        LT.gameObject.GetComponent<Level1Trigger> ().CameraL1.SetActive (true);
        LT.gameObject.GetComponent<Level1Trigger> ().DummyPlayer.SetActive (true);
        LT.gameObject.GetComponent<Level1Trigger> ().VB.SetActive (false);
        LT.gameObject.GetComponent<Level1Trigger> ().MainCamera.SetActive (false);

        yield return new WaitForSeconds (2);
        Dialogs [6].SetActive (true);
        yield return new WaitForSeconds (5);
        Dialogs [7].SetActive (true);
        yield return new WaitForSeconds (5);
        Dialogs [6].SetActive (false);
        Dialogs [7].SetActive (false);
        yield return new WaitForSeconds (2);
        LT.gameObject.GetComponent<Level1Trigger> ().CameraL1.SetActive (false);
        LT.gameObject.GetComponent<Level1Trigger> ().DummyPlayer.SetActive (false);
        //LT.gameObject.GetComponent<Level1Trigger> ().VB.SetActive (true);
        //LT.gameObject.GetComponent<Level1Trigger> ().MainCamera.SetActive (true);

        Time.timeScale = 0;
        //	yield return new WaitForSeconds (2);
        LevelcompleteDialog.SetActive (true);

    }

    IEnumerator DLgl2()
    {

        CanvasObjects [0].SetActive (false);
        CanvasObjects [1].SetActive (false);
        CanvasObjects [2].SetActive (false);
        CanvasObjects [3].SetActive (false);
        CanvasObjects [4].SetActive (false);
        CanvasObjects [5].SetActive (false);
        CanvasObjects [6].SetActive (false);
        //	CanvasObjects [7].SetActive (false);
        CanvasObjects [8].SetActive (false);
        CanvasObjects [9].SetActive (false);
        CanvasObjects [10].SetActive (false);
        CanvasObjects [11].SetActive (false);
        CanvasObjects [12].SetActive (false);
        CanvasObjects [13].SetActive (false);
        CanvasObjects [14].SetActive (false);

        Dialogs [9].SetActive (true);
        yield return new WaitForSeconds (5);
        Dialogs [10].SetActive (true);
        yield return new WaitForSeconds (5);
        Dialogs [9].SetActive (false);
        Dialogs [10].SetActive (false);
        yield return new WaitForSeconds (2);
        Dialogs [11].SetActive (true);
        yield return new WaitForSeconds (5);
        Dialogs [11].SetActive (false);
        yield return new WaitForSeconds (2);
        Time.timeScale = 0;
        LevelcompleteDialog.SetActive (true);
    }
    IEnumerator Dlgl3()
    {
        CanvasObjects [0].SetActive (false);
        CanvasObjects [1].SetActive (false);
        CanvasObjects [2].SetActive (false);
        CanvasObjects [3].SetActive (false);
        CanvasObjects [4].SetActive (false);
        CanvasObjects [5].SetActive (false);
        CanvasObjects [6].SetActive (false);
        //CanvasObjects [7].SetActive (false);
        CanvasObjects [8].SetActive (false);
        CanvasObjects [9].SetActive (false);
        CanvasObjects [10].SetActive (false);
        CanvasObjects [11].SetActive (false);
        CanvasObjects [12].SetActive (false);
        CanvasObjects [13].SetActive (false);
        CanvasObjects [14].SetActive (false);
        Dialogs [12].SetActive (true);
        yield return new WaitForSeconds (5);
        Dialogs [13].SetActive (true);
        yield return new WaitForSeconds (5);
        Dialogs [12].SetActive (false);
        Dialogs [13].SetActive (false);
        yield return new WaitForSeconds (2);
        LT3.SetActive (false);
        LT3.gameObject.GetComponent<MapMarker> ().enabled = false;
        LT3.gameObject.GetComponent<triggerl3> ().DummyPlayer.SetActive (false);
        LT3.gameObject.GetComponent<triggerl3> ().MM.SetActive (false);
        LT3.gameObject.GetComponent<triggerl3>().MainCamera.SetActive(true);
        LT3.gameObject.GetComponent<triggerl3> ().CameraL1.SetActive (false);
        // SL1.gameObject.GetComponent<MapMarker> ().enabled = true;
        // SL2.gameObject.GetComponent<MapMarker> ().enabled = true;
        // SL3.gameObject.GetComponent<MapMarker> ().enabled = true;
        // SL4.gameObject.GetComponent<MapMarker> ().enabled = true;
        CanvasObjects [0].SetActive (true);
        CanvasObjects [1].SetActive (true);
        CanvasObjects [2].SetActive (true);
        CanvasObjects [3].SetActive (true);
        CanvasObjects [4].SetActive (true);
        CanvasObjects [5].SetActive (true);
        CanvasObjects [6].SetActive (true);
        //CanvasObjects [7].SetActive (true);
        CanvasObjects [8].SetActive (true);
        CanvasObjects [9].SetActive (true);
        CanvasObjects [10].SetActive (true);
        CanvasObjects [11].SetActive (true);
        CanvasObjects [12].SetActive (true);
        CanvasObjects [13].SetActive (true);
        CanvasObjects [14].SetActive (true);
        LT3.gameObject.GetComponent<triggerl3> ().VB.SetActive (true);
        LT3.gameObject.GetComponent<triggerl3> ().MainCamera.SetActive (true);

        LevelcompleteDialog.SetActive(true);
        Time.timeScale = 0;

        ////		LT3.gameObject.GetComponent<triggerl3> ().M4.SetActive (true);
        //		LT3.gameObject.GetComponent<triggerl3> ().Psitol.SetActive (true);
        //		LT3.gameObject.GetComponent<triggerl3> ().shotgun.SetActive (true);
    }
    IEnumerator DLgL4()
    {
        CanvasObjects [0].SetActive (false);
        CanvasObjects [1].SetActive (false);
        CanvasObjects [2].SetActive (false);
        CanvasObjects [3].SetActive (false);
        CanvasObjects [4].SetActive (false);
        CanvasObjects [5].SetActive (false);
        CanvasObjects [6].SetActive (false);
        //CanvasObjects [7].SetActive (false);
        CanvasObjects [8].SetActive (false);
        CanvasObjects [9].SetActive (false);
        CanvasObjects [10].SetActive (false);
        CanvasObjects [11].SetActive (false);
        CanvasObjects [12].SetActive (false);
        CanvasObjects [13].SetActive (false);
        CanvasObjects [14].SetActive (false);
        yield return new WaitForSeconds (5);
        Dialogs [14].SetActive (true);
        yield return new WaitForSeconds (5);
        Dialogs [15].SetActive (false);
        yield return new WaitForSeconds (5);
        Dialogs [16].SetActive (true);
        yield return new WaitForSeconds (5);
        Dialogs [14].SetActive (false);
        Dialogs [15].SetActive (false);
        Dialogs [16].SetActive (false);
        yield return new WaitForSeconds (2);
        LT4.SetActive (false);
        LT3.gameObject.GetComponent<MapMarker> ().enabled = false;
        LT3.gameObject.GetComponent<triggerl3> ().DummyPlayer.SetActive (false);
        LT3.gameObject.GetComponent<triggerl3> ().MM.SetActive (false);
        LT3.gameObject.GetComponent<triggerl3> ().CameraL1.SetActive (false);
        SL41.SetActive (true);
        SL42.SetActive (true);
        SL43.SetActive (true);
        SL44.SetActive (true);
        SL45.SetActive (true);
        CanvasObjects [0].SetActive (true);
        CanvasObjects [1].SetActive (true);
        CanvasObjects [2].SetActive (true);
        CanvasObjects [3].SetActive (true);
        CanvasObjects [4].SetActive (true);
        CanvasObjects [5].SetActive (true);
        CanvasObjects [6].SetActive (true);
        //CanvasObjects [7].SetActive (true);
        CanvasObjects [8].SetActive (true);
        CanvasObjects [9].SetActive (true);
        CanvasObjects [10].SetActive (true);
        CanvasObjects [11].SetActive (true);
        CanvasObjects [12].SetActive (true);
        CanvasObjects [13].SetActive (true);
        CanvasObjects [14].SetActive (true);
        LT3.gameObject.GetComponent<triggerl3> ().VB.SetActive (true);
        LT3.gameObject.GetComponent<triggerl3> ().MainCamera.SetActive (true);
    }

    public void back()
    {
        if (LevelcompleteDialog != null && LevelcompleteDialog.activeInHierarchy)
        {
            DarkCampaignProgress.CompleteMission(LevelNumber);
        }
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }
    public void Home()
    {
        if (LevelcompleteDialog != null && LevelcompleteDialog.activeInHierarchy)
        {
            DarkCampaignProgress.CompleteMission(LevelNumber);
        }
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
    public void Next()
    {
        if (LevelcompleteDialog == null || !LevelcompleteDialog.activeInHierarchy)
        return;
        DarkCampaignProgress.CompleteMission(LevelNumber);
        if (!DarkCampaignProgress.IsCompleted(LevelNumber))
        return;
        Time.timeScale = 1f;
        if (LevelNumber < 5)
        {
            PlayerPrefs.SetInt("LevelNumber", LevelNumber + 1);
            PlayerPrefs.Save();
            SceneManager.LoadScene(2);
        }
        else
        {
            PlayerPrefs.Save();
            SceneManager.LoadScene(1);
        }
    }
    public void Restart()
    {
        SceneManager.LoadScene (2);
    }
    public void Resume()
    {
        Time.timeScale = 1;
        PauseDialog.SetActive (false);
    }
    public void Pausee()
    {
        Time.timeScale = 0;
        PauseDialog.SetActive (true);
    }
}
