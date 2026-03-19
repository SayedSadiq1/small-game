using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 8f;
    public float limitX = 7f;

    void Update()
    {
        if (GameManager.instance != null && GameManager.instance.gameOver)
            return;

        float move = Input.GetAxisRaw("Horizontal");
        transform.Translate(Vector2.right * move * speed * Time.deltaTime);

        float clampedX = Mathf.Clamp(transform.position.x, -limitX, limitX);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }
}