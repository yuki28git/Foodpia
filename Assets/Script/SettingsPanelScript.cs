using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SettingsUI : MonoBehaviour
{
    public GameObject settingsPanel;
    public GameObject playSelectPanel;
    public GameObject playSearchSelectMapPanel;

    private bool isPaused;
    public static bool IsSettingsOpen { get; private set; }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ToggleSettings();
        }
    }

    public void ToggleSettings()
    {
        if (settingsPanel == null)
            return;

        bool shouldOpen = !settingsPanel.activeSelf;
        ApplyPauseState(shouldOpen);
    }

    private void ApplyPauseState(bool paused)
    {
        isPaused = paused;
        IsSettingsOpen = paused;

        if (settingsPanel != null)
            settingsPanel.SetActive(paused);

        if (playSelectPanel != null)
            playSelectPanel.SetActive(false);

        if (playSearchSelectMapPanel != null)
            playSearchSelectMapPanel.SetActive(false);

        Time.timeScale = paused ? 0f : 1f;

        if (paused)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            if (IsMapScene(SceneManager.GetActiveScene().name))
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            else
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
    }

    private bool IsMapScene(string sceneName)
    {
        return sceneName == "MAP1" || sceneName == "MAP2" || sceneName == "MAP3";
    }

    public void OpenSettings()
    {
        ApplyPauseState(true);
    }

    public void CloseSettings()
    {
        ApplyPauseState(false);
    }

    public void OpenPlaySelect()
    {
        if (playSelectPanel != null)
            playSelectPanel.SetActive(true);
    }

    public void ClosePlaySelect()
    {
        if (playSelectPanel != null)
            playSelectPanel.SetActive(false);
    }

    public void OpenPlaySearchSelectMap()
    {
        if (playSearchSelectMapPanel != null)
            playSearchSelectMapPanel.SetActive(true);
    }

    public void ClosePlaySearchSelectMap()
    {
        if (playSearchSelectMapPanel != null)
            playSearchSelectMapPanel.SetActive(false);
    }

    public void OnClickPlayButton()
    {
        OpenPlaySelect();
    }

    public void OnClickSearchButton()
    {
        ClosePlaySelect();
        OpenPlaySearchSelectMap();
    }

    private void OnDisable()
    {
        if (!Application.isPlaying)
            return;

        isPaused = false;
        IsSettingsOpen = false;
        Time.timeScale = 1f;
    }
}