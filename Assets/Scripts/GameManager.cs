using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Controls the race timer, health, win/lose states, and HUD text.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public float timeRemaining = 30f;
    public int health = 100;
    public Text timeText, healthText, speedText, centerMessageText;
    public AudioSource musicSource, collectSound, crashSound;
    public CarController playerCar;
    private bool gameEnded;

    void Awake() { Instance = this; }

    void Update()
    {
        if (gameEnded) return;
        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f) Lose();
        UpdateHud();
    }

    public void AddTime(float seconds)
    {
        if (gameEnded) return;
        timeRemaining += seconds;
        if (collectSound) collectSound.Play();
        UpdateHud();
    }

    public void Damage(int amount)
    {
        if (gameEnded) return;
        health = Mathf.Max(0, health - amount);
        if (crashSound) crashSound.Play();
        if (health <= 0) Lose();
        UpdateHud();
    }

    public void Win()
    {
        if (gameEnded) return;
        gameEnded = true;
        ShowCenterMessage("لقد فزت!");
        if (playerCar) playerCar.enabled = false;
    }

    public void Lose()
    {
        if (gameEnded) return;
        gameEnded = true;
        timeRemaining = Mathf.Max(0, timeRemaining);
        ShowCenterMessage("لقد خسرت!");
        if (playerCar) playerCar.enabled = false;
    }

    void UpdateHud()
    {
        if (timeText) timeText.text = "Time: " + Mathf.CeilToInt(timeRemaining);
        if (healthText) healthText.text = "Health: " + health;
        if (speedText && playerCar) speedText.text = "Speed: " + Mathf.RoundToInt(playerCar.CurrentSpeedKmh) + " km/h";
    }

    void ShowCenterMessage(string message)
    {
        if (centerMessageText) centerMessageText.text = message;
    }

    public void BackToMenu() { SceneManager.LoadScene("MainMenu"); }
}
