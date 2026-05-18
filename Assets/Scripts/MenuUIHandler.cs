using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuUIHandler : MonoBehaviour
{
    public TMP_InputField nameInput;

    public void StartNew()
    {
        MenuManager.Instance.playerName = nameInput.text;

        SceneManager.LoadScene(1);
    }
}