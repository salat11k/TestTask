using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreenView : CanvasGroupControlller
{
    [SerializeField] private Slider progressBar;
    [SerializeField] private TMP_Text loadingText;


    public void SetProgress(float progress)
    {
        progressBar.value = progress;
        loadingText.text =
            $"Loading... {(int)(progress * 100)}%";
    }
}
