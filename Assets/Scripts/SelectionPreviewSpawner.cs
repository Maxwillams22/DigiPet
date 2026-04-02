using UnityEngine;

public class SelectionPreviewSpawner : MonoBehaviour
{
    [SerializeField] private Transform previewAnchor;
    [SerializeField] private Vector3 previewRotationEuler;
    [SerializeField] private Vector3 previewScaleMultiplier = Vector3.one;
    [SerializeField] private float rotationSpeedDegreesPerSecond = 25f;

    private GameObject currentPreviewInstance;

    public void ShowPreview(GameObject previewPrefab)
    {
        ClearPreview();

        if (previewPrefab == null || previewAnchor == null)
        {
            return;
        }

        currentPreviewInstance = Instantiate(
            previewPrefab,
            previewAnchor.position,
            Quaternion.Euler(previewRotationEuler),
            previewAnchor
        );

        // Preserve the prefab scale and use the configured multiplier only as an optional adjustment.
        Vector3 prefabScale = currentPreviewInstance.transform.localScale;
        currentPreviewInstance.transform.localScale = Vector3.Scale(prefabScale, previewScaleMultiplier);
    }

    private void Update()
    {
        if (currentPreviewInstance == null || rotationSpeedDegreesPerSecond == 0f)
        {
            return;
        }

        currentPreviewInstance.transform.Rotate(
            0f,
            0f,
            rotationSpeedDegreesPerSecond * Time.deltaTime,
            Space.Self
        );
    }

    public void ClearPreview()
    {
        if (currentPreviewInstance != null)
        {
            Destroy(currentPreviewInstance);
            currentPreviewInstance = null;
        }
    }
}
