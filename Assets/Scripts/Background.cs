using UnityEngine;

public class Background : MonoBehaviour
{
    [SerializeField]
    private float MoveSpeed = 3f;

    private bool isMoving = true;

    private void Update()
    {
        if (!isMoving){
            return;
        }

        transform.position += Vector3.left * MoveSpeed * Time.deltaTime;
    }

    public void StopMoving() {
        isMoving = false;
    }
}