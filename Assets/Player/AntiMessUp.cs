using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AntiMessUp : MonoBehaviour
{
    [SerializeField] public InputActionReference restartKey;
    [SerializeField] private Slider progressSlider;
    [SerializeField] private CustomEventSystem sceneRestart;

    private void Awake()
    {
        restartKey.action.performed += KeyboardRestart;
    }

    private void KeyboardRestart(InputAction.CallbackContext context)
    {
        RestartScene();
    }

    public void RestartScene()
    {
        sceneRestart.Trigger();
        StartCoroutine("LoadAsync");
    }

    IEnumerator LoadAsync ()
    {
        AsyncOperation sceneLoading = SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().name);
        while (!sceneLoading.isDone)
        {
            progressSlider.value = Mathf.Clamp01(sceneLoading.progress);
            yield return null;
        }
    }
}
