using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float horizontalInput;
    public float speed = 10.0f;
    public float leftBoundary = -10.0f;
    public float rightBoundary = 10.0f;
    public GameObject projectilePrefab;

    // Update is called once per frame
    void Update()
    {
        // Keep the player in bounds
        if (transform.position.x < leftBoundary)
        {
            transform.position = new Vector3(leftBoundary, transform.position.y, transform.position.z);
        }
        if (transform.position.x > rightBoundary)
        {
            transform.position = new Vector3(rightBoundary, transform.position.y, transform.position.z);
        }

        // Get player input and move horizontally
        horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * horizontalInput * Time.deltaTime * speed);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Launch a projectile from player
            Instantiate(projectilePrefab, transform.position, projectilePrefab.transform.rotation);
        }
    }
}
