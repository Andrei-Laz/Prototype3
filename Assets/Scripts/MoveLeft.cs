using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    public float speed = 30f;
    private PlayerMovement _playerMovementScript;

    private float _leftBound = -15;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _playerMovementScript = GameObject.Find("Player").GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!_playerMovementScript.gameOver) {
            transform.Translate(Vector3.left * Time.deltaTime* speed);
        }

        if (transform.position.x < _leftBound && gameObject.CompareTag("Obstacle")) {
            Destroy(gameObject);
        }
    }
}