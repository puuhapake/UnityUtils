using System.Collections;
using UnityEngine.Events;
using UnityEngine;


/// <summary>
/// 
/// </summary>
[RequireComponent(typeof(Camera), typeof(AudioListener))]
public class LerpCamera : MonoBehaviour
{
    public UnityEvent onMovedToTarget;
    public UnityEvent onMovedBack;
    public UnityEvent onMoveStarted;

    [SerializeField] private Controller player;
    [SerializeField] private float duration = 1f;

    private Camera lerpCamera;
    private AudioListener listener;
    private Camera playerCamera;
    
    private float fov;


    private void Awake()
    {
        lerpCamera = GetComponent<Camera>();
        listener = GetComponent<AudioListener>();
        SetCameraActive(false);

        playerCamera = player.GetComponentInChildren<Camera>();
    }

    public void LerpIn() => StartCoroutine(Move(1));
    public void LerpBack() => StartCoroutine(Move(-1));

    private IEnumerator Move(int direction)
    {
        if (direction == 0)
        {
            yield break;
        }

        float t = 0f;
        playerCamera.gameObject.SetActive(true);
        SetCameraActive(false);

        onMoveStarted?.Invoke();

        if (direction > 0)
        {
            player.SetEnabled(false);
            fov = playerCamera.fieldOfView;

            playerCamera.transform.GetPositionAndRotation(
                out Vector3 pos, out Quaternion rot
            );

            while (t < duration)
            {
                t += Time.deltaTime;
                float factor = Mathf.SmoothStep(0f, 1f, t / duration);

                playerCamera.transform.SetPositionAndRotation(
                    Vector3.Lerp(pos, transform.position, factor),
                    Quaternion.Slerp(rot, transform.rotation, factor)
                );
                playerCamera.fieldOfView = Mathf.Lerp(fov, lerpCamera.fieldOfView, factor);
                yield return null;
            }

            playerCamera.fieldOfView = lerpCamera.fieldOfView;
            playerCamera.transform.SetPositionAndRotation(
                transform.position, transform.rotation
            );

            SetCameraActive(true);
            playerCamera.gameObject.SetActive(false);
            onMovedToTarget?.Invoke();
        }
        else
        {
            playerCamera.transform.SetPositionAndRotation(
                transform.position, transform.rotation
            );

            playerCamera.transform.GetLocalPositionAndRotation(
                out Vector3 pos, out Quaternion rot
            );

            while (t < duration)
            {
                t += Time.deltaTime;
                float factor = Mathf.SmoothStep(0f, 1f, t / duration);

                playerCamera.transform.SetLocalPositionAndRotation(
                    Vector3.Lerp(pos, Vector3.zero, factor),
                    Quaternion.Slerp(rot, Quaternion.identity, factor)
                );
                playerCamera.fieldOfView = Mathf.Lerp(lerpCamera.fieldOfView, fov, factor);
                yield return null;
            }

            playerCamera.fieldOfView = fov;
            playerCamera.transform.SetLocalPositionAndRotation(
                Vector3.zero, Quaternion.identity
            );

            player.SetEnabled(true);
            onMovedBack?.Invoke();
        }
    }

    private void SetCameraActive(bool enable) => lerpCamera.enabled = listener.enabled = enable;
}