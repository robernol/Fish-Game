using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public GameObject rock, rod, stairs, fadeScreen, rockDialogue, rodDialogue, stairsDialogue;
    public string fishingSceneName, rockSceneName, stairsSceneName;
    public SpriteRenderer rockIndicator, rodIndicator, stairsIndicator;
    public bool canMove, rockInteractable, rodInteractable, stairsInteractable;
    public float timer, speed;
    Animator anim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        canMove = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (canMove)
        {
            GetComponent<BoxCollider2D>().enabled = true;
        }
        else
        {
            GetComponent<BoxCollider2D>().enabled = false;
        }


        if (canMove)
        {
            PlayerMovement();
        }

    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject == rod)
        {
            rodIndicator.enabled = true;
        }
        if (collision.gameObject == stairs)
        {
            stairsIndicator.enabled = true;
        }
        if (collision.gameObject == rock)
        {
            rockIndicator.enabled = true;
        }

        if ((collision.gameObject == rod) && (Input.GetKey(KeyCode.E)))
        {
            if (!rodInteractable)
            {
                StartCoroutine(WaitforDialogue(rodDialogue));
            }
            else
            {
                Debug.Log("Fishing");
                fadeScreen.GetComponent<FadeOut>().TriggerFade(true);
                canMove = false;

                StartCoroutine(WaitThenChangeScene(1.1f, fishingSceneName));
                //SceneManager.LoadScene("Rock", LoadSceneMode.Additive);
                //canMove = false;
            }

        }

        if ((collision.gameObject == rock) && (Input.GetKey(KeyCode.E)))
        {
            if (!rockInteractable)
            {
                StartCoroutine(WaitforDialogue(rockDialogue));
            }
            else
            {
                Debug.Log("Rock");
                SceneManager.LoadScene(rockSceneName);
                //SceneManager.LoadScene("Rock", LoadSceneMode.Additive);
                //canMove = false;
            }

        }

        if ((collision.gameObject == stairs) && (Input.GetKey(KeyCode.E)))
        {
            if (!stairsInteractable)
            {
                StartCoroutine(WaitforDialogue(stairsDialogue));
            }
            else 
            {
                Debug.Log("Bye Bye");
                fadeScreen.GetComponent<FadeOut>().TriggerFade(true);
                StartCoroutine(WaitThenChangeScene(1.1f, stairsSceneName));
            }
            
        }
    }

    //private void OnTriggerEnter2D(Collider2D collision)
    //{
    //    if ((collision.gameObject == rod) && canMove)
    //    {
    //        rodIndicator.enabled = true;
    //    }

    //    if ((collision.gameObject == rock) && canMove)
    //    {
    //        rockIndicator.enabled = true;
    //    }

    //    if ((collision.gameObject == stairs) && canMove)
    //    {
    //        stairsIndicator.enabled = true;
    //    }

    //}
    private void OnTriggerExit2D(Collider2D collision)
    {
        if ((collision.gameObject == rod))
        {
            rodIndicator.enabled = false;
        }

        if ((collision.gameObject == rock))
        {
            rockIndicator.enabled = false;
        }

        if ((collision.gameObject == stairs))
        {
            stairsIndicator.enabled = false;
        }
    }

    void PlayerMovement()
    {
        if (Input.GetKey(KeyCode.A))
        {
            GetComponent<SpriteRenderer>().flipX = true;
            transform.position += Vector3.left * speed * Time.deltaTime;
            if (transform.position.x < -4)
            {
                Vector3 temp = transform.position;
                temp.x = -4;
                transform.position = temp;
            }
            anim.SetBool("IsWalking", true);
        }
        if (Input.GetKey(KeyCode.D))
        {
            GetComponent<SpriteRenderer>().flipX = false;
            transform.position += Vector3.right * speed * Time.deltaTime;
            if (transform.position.x > 3.5)
            {
                Vector3 temp = transform.position;
                temp.x = 3.5f;
                transform.position = temp;
            }
            anim.SetBool("IsWalking", true);
        }
        if (!(Input.GetKey(KeyCode.A)) && !(Input.GetKey(KeyCode.D)))
        {
            anim.SetBool("IsWalking", false);
        }

    }

    IEnumerator WaitThenChangeScene(float duration, string sceneName)
    {
        float timeToWait = Time.time + duration;
        yield return new WaitUntil(() => Time.time > timeToWait);
        SceneManager.LoadScene(sceneName);
    }

    IEnumerator WaitforDialogue (GameObject dialogue)
    {
        canMove = false;
        GameObject t = Instantiate(dialogue, Vector3.zero, Quaternion.identity);
        yield return new WaitUntil(() => t == null);
        canMove = true;
    }
}
