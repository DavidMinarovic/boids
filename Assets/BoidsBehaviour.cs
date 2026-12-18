/*
using UnityEngine;

public class BoidsBehaviour : MonoBehaviour
{
    public float radius;
    public Rigidbody2D[] boids;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boids = new Rigidbody2D[transform.childCount];


        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            boids[i] = child.GetComponent<Rigidbody2D>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    
    void FixedUpdate()
    {
        for (int i = 0; i < boids.Length; i++)
        {
            Rigidbody2D currentboid = boids[i];


            for (int j = 0; j < boids.Length; j++)
            {
                if (i == j)
                {
                    continue;
                }

                Rigidbody2D otherBoid = boids[j];

                float distance = Vector2.Distance(currentboid.position, otherBoid.position);

                if ( distance <= radius)
                {
                    Debug.Log($"ja som boid {currentboid.transform.name}, moj sused je {otherBoid.transform.name}, vzdialenost je {distance}");
                }
            }
        }
    }

}
*/