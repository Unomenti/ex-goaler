using UnityEngine;

public class TargetGoal : MonoBehaviour
{
    public Transform target;
    public GameObject winText;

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
            Debug.Log($"GOAL Distance: {distance:F2}");

            if (distance <= 1)
            {
                winText.SetActive(true);
            }
            else
            {
                winText.SetActive(false);
            }
        }
    }
}
