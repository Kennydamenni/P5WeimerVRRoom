using UnityEngine;

public class Rotation : MonoBehaviour
{
    public float rotationSpeed = 90f; // Degrees per second

    // Update is called once per frame
    void Update()
    {


        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);

    }
  

}
