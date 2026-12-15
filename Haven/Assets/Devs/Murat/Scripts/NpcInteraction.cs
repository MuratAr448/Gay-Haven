using System.Collections;
using TMPro;
using UnityEngine;

public class NpcInteraction : MonoBehaviour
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
        originalRotation = transform.parent.transform.rotation;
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
        float TestY = test.transform.rotation.eulerAngles.y;
        if (TestY < fieldOfView + originalRotation.eulerAngles.y && TestY > -fieldOfView + originalRotation.eulerAngles.y)
        {
            allow = true;
        }
        float dist = Vector3.Distance(transform.position, cam.transform.position);
        if (dist < 5 && allow)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, test.transform.rotation, 1);
        }
        else
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, originalRotation, 1);
        }
    }
    private void TextBox()
    {
        float dist = Vector3.Distance(transform.position, cam.transform.position);
        if (dist < 5)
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
        text.text = "Put at least " + minigameCrates.cratesNeeded.ToString() + " crates on the highlighted area on the ship";
    }
    private void WinCrateGame()
    {
        text.text = "You finally did something in this line of work";
        StartCoroutine(NextMinigame());
    }
    private void ConditionsMinigameClean()
    {
        text.text = "Clean at least " + minigameCleaning.dirtySpots.ToString() + " Dirty spots on the ship";
    }
    private void WinCleanGame()
    {
        text.text = "You finally cleaned something in this line of work";
        StartCoroutine(NextMinigame());
    }
    private void ConditionsMinigameZeepokken()
    {
        text.text = "Get rid of at least " + minigameZeepokken.zeepokNedded.ToString() + " barnacles on the sides of the ship";
    }
    private void WinZeepokkenGame()
    {
        text.text = "You finally got rid of something in this line of work";
        StartCoroutine(NextMinigame());
    }
    private IEnumerator NextMinigame()
    {
        yield return new WaitForSeconds(5);
        int Step = 0;
        if (minigameCrates.miniGameWon)
        {
            Step++;
        }
        if (minigameCleaning.miniGameWon)
        {
            Step++;
        }
        if (minigameZeepokken.miniGameWon)
        {
            Step++;
        }
        step = Step;
    }
}
