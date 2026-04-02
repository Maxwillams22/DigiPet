using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DigimonSelectionController : MonoBehaviour
{
    [SerializeField] private DigimonDefinition[] availableDigimons;
    [SerializeField] private SelectionPreviewSpawner previewSpawner;
    [SerializeField] private Text selectedNameText;
    [SerializeField] private Image selectedIconImage;
    [SerializeField] private string gameplaySceneName = "Principal";
    [SerializeField] private bool clearPreviousSelectionOnStart = true;
    [Header("Transicao")]
    [SerializeField] private UIButtonSound buttonSound;
    [SerializeField] private CanvasGroup transitionCanvasGroup;
    [SerializeField] private float transitionFadeDuration = 0.6f;
    [SerializeField] private float extraDelayAfterConfirmSound = 0.1f;

    private int currentIndex;
    private bool isTransitioning;

    private void Start()
    {
        if (clearPreviousSelectionOnStart)
        {
            DigimonSelectionState.Clear();
        }

        if (availableDigimons == null || availableDigimons.Length == 0)
        {
            Debug.LogWarning("Nenhum DigimonDefinition foi configurado na tela de selecao.");
            RefreshView();
            return;
        }

        PrepareTransitionOverlay();
        currentIndex = 0;
        RefreshView();
    }

    public void NextDigimon()
    {
        if (isTransitioning || !HasAvailableDigimons())
        {
            return;
        }

        currentIndex = (currentIndex + 1) % availableDigimons.Length;
        RefreshView();
    }

    public void PreviousDigimon()
    {
        if (isTransitioning || !HasAvailableDigimons())
        {
            return;
        }

        currentIndex--;
        if (currentIndex < 0)
        {
            currentIndex = availableDigimons.Length - 1;
        }

        RefreshView();
    }

    public void ConfirmSelection()
    {
        if (isTransitioning)
        {
            return;
        }

        DigimonDefinition selected = GetCurrentSelection();
        if (selected == null)
        {
            Debug.LogWarning("Nao ha Digimon selecionado para confirmar.");
            return;
        }

        DigimonSelectionState.SetSelection(selected);
        StartCoroutine(ConfirmSelectionRoutine());
    }

    public void SelectDigimonByIndex(int index)
    {
        if (!HasAvailableDigimons() || index < 0 || index >= availableDigimons.Length)
        {
            return;
        }

        currentIndex = index;
        RefreshView();
    }

    private void RefreshView()
    {
        DigimonDefinition selected = GetCurrentSelection();

        if (selectedNameText != null)
        {
            selectedNameText.text = selected != null ? selected.displayName : "Sem Digimon";
        }

        if (selectedIconImage != null)
        {
            bool hasIcon = selected != null && selected.icon != null;
            selectedIconImage.enabled = hasIcon;
            if (hasIcon)
            {
                selectedIconImage.sprite = selected.icon;
            }
        }

        if (previewSpawner != null)
        {
            previewSpawner.ShowPreview(selected != null ? selected.previewPrefab : null);
        }
    }

    private DigimonDefinition GetCurrentSelection()
    {
        if (!HasAvailableDigimons())
        {
            return null;
        }

        return availableDigimons[currentIndex];
    }

    private bool HasAvailableDigimons()
    {
        return availableDigimons != null && availableDigimons.Length > 0;
    }

    private IEnumerator ConfirmSelectionRoutine()
    {
        isTransitioning = true;

        if (buttonSound != null)
        {
            buttonSound.PlayConfirm();
        }

        float soundDelay = buttonSound != null ? buttonSound.ConfirmSoundDuration : 0f;
        if (soundDelay > 0f || extraDelayAfterConfirmSound > 0f)
        {
            yield return new WaitForSeconds(soundDelay + extraDelayAfterConfirmSound);
        }

        yield return StartCoroutine(FadeInTransitionOverlay());
        SceneManager.LoadScene(gameplaySceneName);
    }

    private void PrepareTransitionOverlay()
    {
        if (transitionCanvasGroup == null)
        {
            return;
        }

        transitionCanvasGroup.alpha = 0f;
        transitionCanvasGroup.gameObject.SetActive(false);
        transitionCanvasGroup.interactable = false;
        transitionCanvasGroup.blocksRaycasts = false;
    }

    private IEnumerator FadeInTransitionOverlay()
    {
        if (transitionCanvasGroup == null)
        {
            yield break;
        }

        transitionCanvasGroup.gameObject.SetActive(true);
        transitionCanvasGroup.blocksRaycasts = true;
        transitionCanvasGroup.interactable = false;
        transitionCanvasGroup.alpha = 0f;

        float elapsed = 0f;
        while (elapsed < transitionFadeDuration)
        {
            elapsed += Time.deltaTime;
            transitionCanvasGroup.alpha = Mathf.Clamp01(elapsed / transitionFadeDuration);
            yield return null;
        }

        transitionCanvasGroup.alpha = 1f;
    }
}
