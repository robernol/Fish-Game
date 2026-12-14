using System.Collections;
using UnityEngine;

public class Day1Controller : MonoBehaviour
{
    public GameObject dialoguePrefab1;
    GameObject t1;
    public Player controller;
    void Start()
    {
        controller.enabled = false;
        StartCoroutine(StartDialogue());
    }

    IEnumerator StartDialogue()
    {
        yield return new WaitForSeconds(2.5f);
        t1 = Instantiate(dialoguePrefab1, Vector3.zero, Quaternion.identity);
        yield return new WaitUntil(() => t1 == null);
        controller.enabled = true;
    }


}
