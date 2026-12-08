using System.Collections;
using TMPro;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using UnityEngine.XR;

public class NPCinteration : MonoBehaviour
{
    private Camera cam;
    private Quaternion originalRotation;
    [SerializeField] private GameObject test;
    [SerializeField] private GameObject textBox;
    [SerializeField] private TextMeshProUGUI text;
    private MinigameCrates minigameCrates;
    void Start()
    {
         minigameCrates = FindFirstObjectByType<MinigameCrates>();
         cam = Camera.main;
         originalRotation = transform.rotation;
    }
    void Update()
    {
        if (cam != null)
        {
            LookAtPlayer();
        }
    }
    private void LookAtPlayer()
    {
        test.transform.LookAt(cam.transform.position);
        bool allow = false;
        float TestY = test.transform.rotation.y* 120;
        if (TestY < 40+ originalRotation.y&& TestY > -40 + originalRotation.y)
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
        Talking();
    }
    private void Talking()
    {
        float dist = Vector3.Distance(transform.position, cam.transform.position);
        if(dist < 5)
        {
            textBox.SetActive(true);
            if (minigameCrates.miniGameWon)
            {
                StartCoroutine(NextMinigame());
            }
        }
        else
        {
            textBox.SetActive(false);
        }
        if (minigameCrates.miniGameWon)
        {
            WinCrateGame();
        }else 
        {
            ChangeText();
        }
    }
    private void ChangeText()
    {
        text.text = "Put "+ minigameCrates.cratesNeeded.ToString() + " crates on the highlighted area on the ship";
    }
    private void WinCrateGame()
    {
        text.text = "You finally did something in this line of work";
    }
    private IEnumerator NextMinigame()
    {
        yield return new WaitForSeconds(5);
        SceneManager.LoadScene("start");
    }
}
