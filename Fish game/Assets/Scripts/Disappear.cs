using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Disappear : MonoBehaviour
{
    public float duration;
    float timer;
    public TMP_Text x;
    public GameObject dialogue;
    GameObject t;
    bool dialogueStarted;
    void Start()
    {
        timer = Time.time + duration;
        StartCoroutine(StartDialogue());
        dialogueStarted = false;
    }

    void Update()
    {
        float d = ((timer - Time.time) / duration);
        Color c = x.color;
        c.a = d;
        x.color = c;

        if (dialogueStarted)
        {
            if (t == null)
            {
                SceneManager.LoadScene("Day0");
            }
        }
        
    }

    IEnumerator StartDialogue()
    {
        yield return new WaitUntil(() => Time.time > timer + 1);
        t = Instantiate(dialogue, Vector3.zero, Quaternion.identity);
        dialogueStarted = true;
    }
}
