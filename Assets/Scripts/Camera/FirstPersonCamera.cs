using UnityEngine;

public class FirstPersonCamera : MonoBehaviour {
    public float mouseSensitivity = 100f;
    public Transform playerBody;
    public float shakeAmount = 0.1f;
    public float shakeDuration = 0.5f;

    private float xRotation = 0f;
    private Vector3 originalPosition;

    private void Start() {
        Cursor.lockState = CursorLockMode.Locked;
        originalPosition = transform.localPosition;
    }

    private void Update() {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseX);

        if (Input.GetKeyDown(KeyCode.Space)) {
            StartCoroutine(Shake());
        }
    }

    private IEnumerator Shake() {
        float elapsed = 0.0f;
        while (elapsed < shakeDuration) {
            Vector3 newPos = originalPosition + Random.insideUnitSphere * shakeAmount;
            transform.localPosition = newPos;
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = originalPosition;
    }
}