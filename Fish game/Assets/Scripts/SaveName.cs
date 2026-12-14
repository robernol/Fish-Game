using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class SaveName : MonoBehaviour
{
    public TMP_InputField nameInput;
    public void SubmitName()
    {
        if (!string.IsNullOrWhiteSpace(nameInput.text))
        {
            PlayerName.SetName(nameInput.text);
            SceneManager.LoadScene("Confirmation");
        }
        else SceneManager.LoadScene("EnterName");
    }
}
