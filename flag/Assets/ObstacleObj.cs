using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using UnityEngine.SceneManagement;

public class ObstacleObj : MonoBehaviour
{
    public Transform target;
    public GameObject KillPart;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (target != null)
        {
            var distance = Mathf.Sqrt(Mathf.Pow(target.position.x - this.transform.position.x, 2) + Mathf.Pow(target.position.y - this.transform.position.y, 2));
            Debug.Log($"OBBY Distance: {distance:F2}");

            if (distance <= 0.8)
            {
                SceneStart();
            }
            else if (distance <= 2)
            {
                KillPart.GetComponent<Renderer>().material.color = Color.red;
            }
            else
            {
                KillPart.GetComponent<Renderer>().material.color = Color.white;
            }
        }
    }

    public void SceneStart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
