/*
 * ObjectRotator
 * Rotates an object continuously on each axis. Useful for decorative or animated props.
 * Usage: add it to any object and set the rotation speed in degrees per second per axis.
 */
using UnityEngine;

public class ObjectRotator : MonoBehaviour
{
    public Vector3 rotationSpeed = new Vector3(0f, 0f, 100f);

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}
