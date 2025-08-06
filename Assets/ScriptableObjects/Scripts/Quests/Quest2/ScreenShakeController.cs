using UnityEngine;
using System.Collections;

public class ScreenShakeController : MonoBehaviour
{
    public Transform background;  // Aquí asigna directamente la imagen de fondo (BG_0)
    public float shakeDuration = 2f;
    public float shakeMagnitude = 0.2f;

    private Vector3 originalPosition;

    private void Awake()
    {
        originalPosition = background.localPosition;
    }

    public void ShakeScreen()
    {
        StartCoroutine(ShakeRoutine());
    }

    private IEnumerator ShakeRoutine()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-shakeMagnitude, shakeMagnitude);
            float y = Random.Range(-shakeMagnitude, shakeMagnitude);

            background.localPosition = originalPosition + new Vector3(x, y, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        background.localPosition = originalPosition;

        MemoryMissionController.Instance.ShowDrBitDialogueAfterShake();
    }
}
