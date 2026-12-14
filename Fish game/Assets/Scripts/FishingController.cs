using System.Collections;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class FishingController : MonoBehaviour
{
    public GameObject fishDisplay;
    public FadeOut fadeScreen;
    public Animator anim;
    public string returnScene;
    bool cast, biting;
    public bool canMove;
    public float biteChancePerSecond, minWaitTime;
    float biteTimer, minWaitTimer;

    void Start()
    {
        cast = false;
        biting = false;
        canMove = true;
    }


    void Update()
    {
        anim.SetBool("Cast", cast);
        anim.SetBool("Reel", biting);

        if (canMove)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                fadeScreen.TriggerFade(true);
                StartCoroutine(Wait(1.1f));

            }

            if (Input.GetMouseButtonDown(0))
            {
                if (!cast)
                {
                    cast = true;
                    minWaitTimer = Time.time + minWaitTime;
                    //bobber.enabled = true;
                    //hook.enabled = false;
                }
                else if (biting)
                {
                    cast = false;
                    biting = false;
                    //bobber.enabled = false;
                    //hook.enabled = true;
                    fishDisplay.GetComponent<Fishing>().CatchFish();

                }
                else
                {
                    cast = false;
                    //bobber.enabled = false;
                    //hook.enabled = true;
                }
            }

            if (cast)
            {
                if (Time.time > minWaitTimer) { CastCheck(); }
            }

            if (biting)
            {
                if (Time.time > biteTimer)
                {
                    biting = false;
                    //bobber.enabled = true;
                }
            }

            if (!cast)
            {
                TrackMouse();
            }
        }
    }

    void TrackMouse()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = -1f;
        if (mousePos.y > -0.5f)
        {
            mousePos.y = -0.5f;
        }

        transform.position = mousePos;
    }

    void CastCheck()
    {
        float frameChance = 1f - Mathf.Pow(1f - biteChancePerSecond, Time.deltaTime);

        if (Random.value < frameChance)
        {
            biting = true;
            //bobber.enabled = false;
            biteTimer = Time.time + 1.5f;
        }
    }

    IEnumerator Wait(float duration)
    {
        float timeToWait = Time.time + duration;
        yield return new WaitUntil(() => Time.time > timeToWait);
        SceneManager.LoadScene(returnScene);
    }
}
