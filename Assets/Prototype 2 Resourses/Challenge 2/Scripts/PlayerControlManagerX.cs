using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControlManagerX : MonoBehaviour
{
    public GameObject dogPrefab;

    // Update is called once per frame
    void Update()
    {
        // On spacebar press, send dog
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(dogPrefab, transform.position, transform.rotation);
        }
    }
}
