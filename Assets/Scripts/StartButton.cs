using System.Collections;
using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartButton : MonoBehaviour
{
    [Header("Loading UI")]
    [SerializeField] private GameObject loadingScreenPanel;
    [SerializeField] private Slider progressBar;
    [SerializeField] private TMP_Text progressText;

    [Header("Scene Settings")]
    [SerializeField] private int gameSceneIndex = 1;
    [SerializeField] private float minimumLoadTime = 0.5f;

    private bool isLoading;

    private void Awake()
    {
        if (loadingScreenPanel != null)
        {
            loadingScreenPanel.SetActive(false);
        }
    }

    public void StartGame()
    {
        if (isLoading) return;

        isLoading = true;
        StartCoroutine(LoadGameAsync());
    }

    private IEnumerator LoadGameAsync()
    {
        if (loadingScreenPanel != null)
        {
            loadingScreenPanel.SetActive(true);
        }

        AsyncOperation operation = SceneManager.LoadSceneAsync(gameSceneIndex);
        operation.allowSceneActivation = false;

        float elapsed = 0f;

        while (!operation.isDone)
        {
            elapsed += Time.deltaTime;

            // Unity caps AsyncOperation.progress at 0.9f until scene activation
            float rawProgress = Mathf.Clamp01(operation.progress / 0.9f);
            float timeProgress = minimumLoadTime > 0f ? Mathf.Clamp01(elapsed / minimumLoadTime) : 1f;
            float displayProgress = Mathf.Min(rawProgress, timeProgress);

            if (progressBar != null)
            {
                progressBar.value = displayProgress;
            }

            if (progressText != null)
            {
                progressText.text = $"{Mathf.RoundToInt(displayProgress * 100f)}%";
            }

            // Scene is loaded at 0.9f; wait for minimumLoadTime if set, then activate
            if (operation.progress >= 0.9f && elapsed >= minimumLoadTime)
            {
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}