using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public float fallLimit = -5;

    private Vector3 startPosition;
    private CharacterController characterController;

    private void Start()
    {
        startPosition = transform.position;
        characterController = GetComponent<CharacterController>();
        Debug.Log("Ustanowiono pozycję startową gracza na: " + startPosition);
    }

    private void Update()
    {
        if (transform.position.y < fallLimit)
        {
            Respawn();
        }
    }

    public void Respawn()
    {
        if (characterController != null) characterController.enabled = false;
        transform.position = startPosition;
        if (characterController != null) characterController.enabled = true;

        Debug.Log("Respawn");
    }
}