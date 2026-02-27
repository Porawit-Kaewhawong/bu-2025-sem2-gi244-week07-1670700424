using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    public float speed = 10f;

    private PlayerController player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Finding a game bject with PlayerController "once" is better than finding every frame
        player = FindFirstObjectByType<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player.isGameOver == true) 
        {
            speed = 0;
        }
        else
        {
            transform.Translate(speed * Vector3.left * Time.deltaTime);
        }
    }
}
