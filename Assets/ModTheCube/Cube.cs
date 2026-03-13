using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cube : MonoBehaviour
{
    public MeshRenderer cubeRenderer;

    private Vector3 randomRotation;

    void Start()
    {
        // Random Position
        transform.position = new Vector3(
            Random.Range(-5f, 5f),
            Random.Range(1f, 5f),
            Random.Range(-5f, 5f)
        );

        // Random Scale
        float randomScale = Random.Range(1f, 4f);
        transform.localScale = Vector3.one * randomScale;

        // Random Color
        Material material = cubeRenderer.material;
        material.color = Random.ColorHSV();

        // Random Rotation Speed
        randomRotation = new Vector3(
            Random.Range(-100f, 100f),
            Random.Range(-100f, 100f),
            Random.Range(-100f, 100f)
        );
    }

    void Update()
    {
        // Rotate randomly
        transform.Rotate(randomRotation * Time.deltaTime);
    }
}