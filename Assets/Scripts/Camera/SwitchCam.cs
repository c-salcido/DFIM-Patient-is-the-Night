using UnityEngine;
using Cinemachine;

//this was made with help from this tutorial https://www.youtube.com/watch?v=wmTCWMcjIzo&t=1s
public class SwitchCam : MonoBehaviour
{
    //this goes on the cameras trigger

    public CinemachineVirtualCamera thisCamera;

    // The room's confiner shape, used to tell which side of the doorway the player ended up on
    private Collider2D roomShape;

    private void Awake()
    {
        if (thisCamera == null)
            return;

        Transform cam = thisCamera.transform;

        // In the Static room prefab the exits (and in some rooms the confiner) are children of the virtual camera.
        // The camera moves when it follows the player and dragged them along, so the exits left the doorway
        // and the room bounds moved with the camera. Move them up next to the camera so they stay where they were placed.
        if (transform.IsChildOf(cam))
            transform.SetParent(cam.parent, true);

        CinemachineConfiner2D confiner = thisCamera.GetComponent<CinemachineConfiner2D>();
        if (confiner != null)
        {
            roomShape = confiner.m_BoundingShape2D;
            if (roomShape != null && roomShape.transform.IsChildOf(cam))
            {
                roomShape.transform.SetParent(cam.parent, true);
                confiner.InvalidateCache();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            Switch(other);
    }

    // Entering alone isn't enough: in a doorway the player can touch two rooms' exits at once and turn back
    // without ever leaving this one, so no new "enter" fires. When they step out into this room, make sure its camera is live.
    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || roomShape == null)
            return;

        if (!CameraManager.IsActiveCamera(thisCamera) && roomShape.OverlapPoint(other.bounds.center))
            Switch(other);
    }

    private void Switch(Collider2D player)
    {
        CameraManager.SwitchCamera(thisCamera);
        thisCamera.Follow = player.transform;
    }
}