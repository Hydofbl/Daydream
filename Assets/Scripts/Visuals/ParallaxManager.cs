using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxManager : MonoBehaviour
{
    public Transform[] backgrounds;
    private float[] parallaxScales;
    public float smoothing = 1f;

    private Transform camTransform;
    private Vector3 previousCamPos;

    private void Awake()
    {
        camTransform = Camera.main.transform;
    }

    private void Start()
    {
        previousCamPos = camTransform.position;

        parallaxScales = new float[backgrounds.Length];

        for (int i = 0; i < backgrounds.Length; i++)
        {
            parallaxScales[i] = backgrounds[i].transform.position.z * -1;
        }
    }

    private void Update()
    {
        for(int i = 0; i < backgrounds.Length; i++)
        {
            Vector3 parallax = (previousCamPos - camTransform.position) * parallaxScales[i];

            // Fixed fraction of the camera's move, so the depth looks the same at any frame rate
            // (the old Lerp by smoothing * deltaTime gave this strength only at 60 FPS)
            backgrounds[i].position += new Vector3(parallax.x, parallax.y, 0f) * (smoothing / 60f);
        }

        previousCamPos = camTransform.position;
    }
}
