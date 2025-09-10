using UnityEngine;

public class MoveMan : MonoBehaviour
{
    public Transform ThatGuy;
    public float charVel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        charVel = 0.02f;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            ThatGuy.Translate(0, charVel, 0);
        }
        if (Input.GetKey(KeyCode.A))
        {
            ThatGuy.Translate(-charVel, 0, 0);
        }
        if (Input.GetKey(KeyCode.S))
        {
            ThatGuy.Translate(0, -charVel, 0);
        }
        if (Input.GetKey(KeyCode.D))
        {
            ThatGuy.Translate(charVel, 0, 0);
        }
    }
}
