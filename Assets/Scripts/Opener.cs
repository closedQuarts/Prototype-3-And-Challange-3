using UnityEngine;
using UnityEngine.SceneManagement;

public class Opener : MonoBehaviour
{
    // Prototype 3 sahnesini açacak fonksiyon
    public void OpenPrototype()
    {
        SceneManager.LoadScene("Prototype 3");
    }

    // Challenge 3 sahnesini açacak fonksiyon
    public void OpenChallenge()
    {
        SceneManager.LoadScene("Challenge 3");
    }

    void Update()
    {
        // Esc tuşuna basıldığında menüye dön
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("Menu"); 
        }
    }
}
