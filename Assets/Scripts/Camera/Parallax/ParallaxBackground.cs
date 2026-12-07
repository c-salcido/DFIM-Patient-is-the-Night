using System.Collections.Generic;
using UnityEngine;

//this script was made using this tutorial https://www.youtube.com/watch?v=MEy-kIGE-lI

[ExecuteInEditMode]
public class ParallaxBackground : MonoBehaviour
{
    public ParallaxCamera parallaxCamera;
    List<ParallaxLayer> parallaxLayers = new List<ParallaxLayer>();

    // The camera x position the layers currently line up with
    private float lastCameraX;

    void Start()
    {
        SetLayers();

        if (parallaxCamera == null)
            parallaxCamera = FindObjectOfType<ParallaxCamera>();

        if (parallaxCamera != null)
        {
            lastCameraX = parallaxCamera.transform.position.x;
            parallaxCamera.onCameraTranslate += Move;
        }
    }

    void Update()
    {
        // When the player arrives from another level, this scene's own camera rig is destroyed (the old one is kept),
        // so if the camera we were listening to is gone, switch to the one that survived
        if (parallaxCamera == null)
        {
            ParallaxCamera survivor = FindObjectOfType<ParallaxCamera>();
            if (survivor != null)
                Subscribe(survivor);
        }
    }

    private void Subscribe(ParallaxCamera cam)
    {
        parallaxCamera = cam;
        // Catch the layers up to wherever this camera already is, as if they'd been following it all along
        Move(lastCameraX - cam.transform.position.x);
        cam.onCameraTranslate += Move;
    }

    void SetLayers()
    {
        parallaxLayers.Clear();

        for (int i = 0; i < transform.childCount; i++)
        {
            ParallaxLayer layer = transform.GetChild(i).GetComponent<ParallaxLayer>();

            if (layer != null)
            {
                layer.name = "Layer-" + i;
                parallaxLayers.Add(layer);
            }
        }
    }

    void Move(float delta)
    {
        // delta is old x minus new x, so this keeps lastCameraX in step with the camera
        lastCameraX -= delta;

        foreach (ParallaxLayer layer in parallaxLayers)
        {
            layer.Move(delta);
        }
    }

    void OnDestroy()
    {
        // The parallax camera survives scene changes, so stop it calling into this background once it's gone
        if (parallaxCamera != null)
            parallaxCamera.onCameraTranslate -= Move;
    }
}