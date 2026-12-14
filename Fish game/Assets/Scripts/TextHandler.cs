using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;
using UnityEngine.UI;

public class TextHandler : MonoBehaviour
{
    public TextMeshProUGUI textBox, charName;
    public Image portrait;
    public GameObject mc, julian, rickey, harnis, seline0, seline1, seline2, seline3, seline4, seline5, seline6;
    public string[] lines;
    public int[] characters, expressions;
    public float textSpeed;
    int index;

    void Start()
    {
        textBox.text = string.Empty;
        StartDialogue();
        for (int i = 0; i < lines.Length; i++)
        {
            lines[i] = lines[i].Replace("{Player}", PlayerName.Name);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (textBox.text == lines[index])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textBox.text = lines[index];
            }
        }
    }

    void StartDialogue()
    {
        index = 0;
        ChangePortrait(characters[index], expressions[index]);
        StartCoroutine(TypeLine());
        
    }

    IEnumerator TypeLine()
    {
        foreach (char c in lines[index].ToCharArray())
        {
            textBox.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            textBox.text = string.Empty;
            ChangePortrait(characters[index], expressions[index]);
            StartCoroutine (TypeLine());
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void ChangePortrait(int character, int expression)
    {
        Sprite t = mc.GetComponent<PortraitHandler>().GetSprite(0); //default

        switch (character)
        {
            case 0:
                t = mc.GetComponent<PortraitHandler>().GetSprite(expression);
                charName.text = PlayerName.Name.ToString();
                break;
            
            case 1:
                t = julian.GetComponent<PortraitHandler>().GetSprite(expression);
                charName.text = "Julian";
                break;
            case 2:
                t = rickey.GetComponent<PortraitHandler>().GetSprite(expression);
                charName.text = "Rickey";
                break;
            case 3:
                t = harnis.GetComponent<PortraitHandler>().GetSprite(expression);
                charName.text = "Harnis";
                break;

            case 4:
                t = seline0.GetComponent<PortraitHandler>().GetSprite(expression);
                if (expression >= 7)
                {
                    charName.text = "???";
                }
                else { charName.text = "Seline"; }
                break;
            case 5:
                t = seline1.GetComponent<PortraitHandler>().GetSprite(expression);
                charName.text = "Seline";
                break;
            case 6:
                t = seline2.GetComponent<PortraitHandler>().GetSprite(expression);
                charName.text = "Seline";
                break;
            case 7:
                t = seline3.GetComponent<PortraitHandler>().GetSprite(expression);
                charName.text = "Seline";
                break;
            case 8:
                t = seline4.GetComponent<PortraitHandler>().GetSprite(expression);
                charName.text = "Seline";
                break;
            case 9:
                t = seline5.GetComponent<PortraitHandler>().GetSprite(expression);
                charName.text = "Seline";
                break;
            case 10:
                t = seline6.GetComponent<PortraitHandler>().GetSprite(expression);
                charName.text = "Seline";
                break;
        }
        portrait.sprite = t;
        return;
    }
}
