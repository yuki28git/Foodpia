// SceneLoader.cs
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadLobbyScene()
    {
        Time.timeScale = 1f;   // ← ここが重要
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.sceneLoaded -= OnSceneLoadedForLobbyCursor;
        SceneManager.sceneLoaded += OnSceneLoadedForLobbyCursor;

        SceneManager.LoadScene("LobbyScene");
    }

    private void OnSceneLoadedForLobbyCursor(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "LobbyScene")
            return;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.sceneLoaded -= OnSceneLoadedForLobbyCursor;
    }

    public void LoadCollectionScene()
    {
        SceneManager.LoadScene("CollectionScene");
    }

    public void LoadGachaScene()
    {
        SceneManager.LoadScene("GachaScene");
    }

    public void LoadGacharesult()
    {
        SceneManager.LoadScene("GachaResult");
    }

    public void LoadGacharesult10()
    {
        SceneManager.LoadScene("GachaResult10");
    }

    public void LoadMAP1()
    {
        LoadMapScene("MAP1");
    }

    public void LoadMAP2()
    {
        LoadMapScene("MAP2");
    }

    public void LoadMAP3()
    {
        LoadMapScene("MAP3");
    }

    private void LoadMapScene(string sceneName)
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        SceneManager.sceneLoaded -= OnSceneLoadedForMapCursor;
        SceneManager.sceneLoaded += OnSceneLoadedForMapCursor;
        SceneManager.LoadScene(sceneName);
    }

    private void OnSceneLoadedForMapCursor(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MAP1" ||
            scene.name == "MAP2" ||
            scene.name == "MAP3")
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        SceneManager.sceneLoaded -= OnSceneLoadedForMapCursor;
    }
}