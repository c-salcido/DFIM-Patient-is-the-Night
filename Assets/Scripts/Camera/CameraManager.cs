using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

//this script was made using this Camera Switching tutorial https://www.youtube.com/watch?v=wmTCWMcjIzo

//this script goes on the main camera in the scene

public class CameraManager : MonoBehaviour
{
    static List<CinemachineVirtualCamera> cameras = new List<CinemachineVirtualCamera>();
    public static CinemachineVirtualCamera ActiveCamera = null;

    // Static fields can carry over between Play sessions in the editor, so start every run clean
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetList()
    {
        cameras = new List<CinemachineVirtualCamera>();
        ActiveCamera = null;
    }

    public static bool IsActiveCamera(CinemachineVirtualCamera camera)
    {
        return camera == ActiveCamera;
    }

    public static void SwitchCamera(CinemachineVirtualCamera newCamera)
    {
        // Safety net: drop any camera that was destroyed by a scene change
        cameras.RemoveAll(cam => cam == null);

        newCamera.Priority = 10;
        ActiveCamera = newCamera;

        foreach (CinemachineVirtualCamera cam in cameras)
        {
            if (cam != newCamera)
                cam.Priority = 0;
        }
    }

    public static void Register(CinemachineVirtualCamera camera)
    {
        if (camera != null && !cameras.Contains(camera))
            cameras.Add(camera);
    }

    public static void Unregister(CinemachineVirtualCamera camera)
    {
        cameras.Remove(camera);
    }

    // Used when a saved game loads: the player is placed inside a room without walking through its exit,
    // so no SwitchCam trigger fires. This finds the room the player is in and makes its camera live.
    public static void SwitchToRoomAt(Vector2 point, Transform player)
    {
        cameras.RemoveAll(cam => cam == null);

        // Rooms with a confiner: check if the point is inside the room's shape
        foreach (CinemachineVirtualCamera cam in cameras)
        {
            CinemachineConfiner2D confiner = cam.GetComponent<CinemachineConfiner2D>();
            if (confiner != null && confiner.m_BoundingShape2D != null && confiner.m_BoundingShape2D.OverlapPoint(point))
            {
                SwitchCamera(cam);
                cam.Follow = player;
                return;
            }
        }

        // Rooms without a confiner: fall back to the player standing inside one of the room's exit triggers
        foreach (SwitchCam exit in FindObjectsOfType<SwitchCam>())
        {
            foreach (Collider2D col in exit.GetComponents<Collider2D>())
            {
                if (col.OverlapPoint(point))
                {
                    SwitchCamera(exit.thisCamera);
                    exit.thisCamera.Follow = player;
                    return;
                }
            }
        }
    }
}