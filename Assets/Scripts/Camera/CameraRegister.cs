using UnityEngine;
using Cinemachine;

//this script was made using this Camera Switching tutorial https://www.youtube.com/watch?v=wmTCWMcjIzo

//this script goes on individual virtual cameras

public class CameraRegister : MonoBehaviour
{
    // Grabbed once in Awake: GetComponent can return null in OnDisable while the object is being destroyed,
    // which used to leave dead cameras in the CameraManager list
    private CinemachineVirtualCamera vcam;

    private void Awake() => vcam = GetComponent<CinemachineVirtualCamera>();

    private void OnEnable() => CameraManager.Register(vcam);

    private void OnDisable() => CameraManager.Unregister(vcam);
}