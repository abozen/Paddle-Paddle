using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
{
    [Header("Menu Buttons")]
    public Button continueButton;
    public Button newGameButton;
    public Button settingsButton;

    void Start()
    {
        // Continue butonunun durumunu kontrol et
        CheckContinueButtonState();
        
        // Buton eventlerini bağla
        if (continueButton != null)
            continueButton.onClick.AddListener(ContinueGame);
            
        if (newGameButton != null)
            newGameButton.onClick.AddListener(NewGame);
            
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OpenSettings);
    }

    void CheckContinueButtonState()
    {
        if (continueButton != null)
        {
            int lastCheckpoint = PlayerPrefs.GetInt("LastCheckpoint", 0);
            
            if (lastCheckpoint == 0)
            {
                // Continue butonu şeffaf yap
                var colors = continueButton.colors;
                colors.normalColor = new Color(colors.normalColor.r, colors.normalColor.g, colors.normalColor.b, 0.5f);
                colors.highlightedColor = new Color(colors.highlightedColor.r, colors.highlightedColor.g, colors.highlightedColor.b, 0.5f);
                continueButton.colors = colors;
                
                // Buton text'ini de şeffaf yap
                var buttonText = continueButton.GetComponentInChildren<Text>();
                if (buttonText != null)
                {
                    var textColor = buttonText.color;
                    textColor.a = 0.5f;
                    buttonText.color = textColor;
                }
                
                // Butonu etkileşimsiz yap
                continueButton.interactable = false;
            }
        }
    }

    public void ContinueGame()
    {
        int lastCheckpoint = PlayerPrefs.GetInt("LastCheckpoint", 0);
        
        if (lastCheckpoint != 0)
        {
            SceneManager.LoadScene("PaddleScene");
        }
    }

    public void NewGame()
    {
        // LastCheckpoint'i sıfırla
        PlayerPrefs.SetInt("LastCheckpoint", 0);
        
        // Current session stats'ları da temizle
        PlayerPrefs.DeleteKey("CurrentSessionTime");
        PlayerPrefs.DeleteKey("CurrentSessionDeaths");
        
        PlayerPrefs.Save();
        
        // PaddleGame sahnesini yükle
        SceneManager.LoadScene("PaddleScene");
    }

    public void OpenSettings()
    {
        // Settings fonksiyonu - şimdilik boş
        Debug.Log("Settings button clicked - functionality to be implemented");
    }
}
