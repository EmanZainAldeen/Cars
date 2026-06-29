using UnityEngine;
using UnityEngine.SceneManagement;

// Button actions for the generated main menu.
public class MainMenu : MonoBehaviour
{
    public void Play() { SceneManager.LoadScene("GameScene"); }
    public void Quit() { Application.Quit(); }
}
