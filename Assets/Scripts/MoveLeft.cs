using System;
using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    private float speed = 30;
    private float leftBound = -15;
    //private PlayerController playerControllerScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{
    //    playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
    //}

    // Update is called once per frame
    private void OnEnable()
    {
        PlayerController.OnDashStateChanged += HandleDashChange;
    }

    private void OnDisable()
    {
        PlayerController.OnDashStateChanged -= HandleDashChange;
    }

    private void HandleDashChange(bool isDashing)
    {
        speed = isDashing ? 50 : 30;
    }

    void Update()
    {
        if (GameManager.Instance.isGameOver == false)
        {
            transform.Translate(Vector3.left * (Time.deltaTime * speed));
        }

        if (transform.position.x < leftBound && gameObject.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log($"Player has been hit {other.gameObject.name}");
        }
    }
}
