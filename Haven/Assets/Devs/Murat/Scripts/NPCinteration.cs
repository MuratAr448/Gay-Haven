using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using UnityEngine.XR;

public class NPCInteration : MonoBehaviour
{
    private Camera cam;
    private Quaternion originalRotation;
    [SerializeField] private GameObject test;
    [SerializeField] private GameObject textBox;
    [SerializeField] private TextMeshProUGUI text;
    private MinigameCrates minigameCrates;
    private CleaningMinigame minigameCleaning;
    private MinigameZeepokken minigameZeepokken;
    [SerializeField] private float fieldOfView = 40;
    private int step = 0;
    void Start()
    {
        minigameCrates = FindFirstObjectByType<MinigameCrates>();
        minigameCleaning = FindFirstObjectByType<CleaningMinigame>();
        minigameZeepokken = FindFirstObjectByType<MinigameZeepokken>();
        cam = Camera.main;
        originalRotation = transform.rotation;
    }
    void Update()
    {
        if (cam != null)
        {
            LookAtPlayer();
            TextBox();
            TextSpeek();
        }
    }
    private void LookAtPlayer()
    {
        test.transform.LookAt(cam.transform.position);
        bool allow = false;
        float TestY = test.transform.rotation.y* 120;
        if (TestY < fieldOfView + originalRotation.y&& TestY > -fieldOfView + originalRotation.y)
        {
            allow = true;
        }
        float dist = Vector3.Distance(transform.position, cam.transform.position);
        if (dist<5&& allow)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, test.transform.rotation, 1);
        }
        else
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, originalRotation,1);
        }
    }
    private void TextBox()
    {
        float dist = Vector3.Distance(transform.position, cam.transform.position);
        if(dist < 5)
        {
            textBox.SetActive(true);
        }
        else
        {
            textBox.SetActive(false);
        }
    }
    private void TextSpeek()
    {
        /*
        first diolog: do the crate minigame
        Second diolog: well done
        after a few seconds
        therd diolog: do the second minigame 
        forth diolog: well done
        */

        switch (step)
        {
            case 0:
                if (!minigameCrates.miniGameWon)
                {
                    //do crate minigame
                    ConditionsMinigameCrate();
                }
                else if (minigameCrates.miniGameWon)
                {
                    WinCrateGame();
                }
                break;
            case 1:
                if (!minigameCleaning.miniGameWon)
                {
                    ConditionsMinigameClean();
                }
                else if (minigameCleaning.miniGameWon)
                {
                    WinCleanGame();
                }
                break; 
            case 2:
                if (!minigameZeepokken.miniGameWon)
                {
                    ConditionsMinigameZeepokken();
                }
                else if (minigameZeepokken.miniGameWon)
                {
                    WinZeepokkenGame();
                }
                break;
            case 3:
                //end talk
                break;
            default:
                break;
        }

    }
    private void ConditionsMinigameCrate()
    {
        text.text = "Put "+ minigameCrates.cratesNeeded.ToString() + " crates on the highlighted area on the ship";
    }
    private void WinCrateGame()
    {
        text.text = "You finally did something in this line of work";
        StartCoroutine(NextMinigame());
    }
    private void ConditionsMinigameClean()
    {
        text.text = "Put " + minigameCrates.cratesNeeded.ToString() + " crates on the highlighted area on the ship";
    }
    private void WinCleanGame()
    {
        text.text = "You finally did something in this line of work";
        StartCoroutine(NextMinigame());
    }
    private void ConditionsMinigameZeepokken()
    {
        text.text = "Put " + minigameCrates.cratesNeeded.ToString() + " crates on the highlighted area on the ship";
    }
    private void WinZeepokkenGame()
    {
        text.text = "You finally did something in this line of work";
        StartCoroutine(NextMinigame());
    }
    private IEnumerator NextMinigame()
    {
        yield return new WaitForSeconds(5);
        step = 1;
    }
}
