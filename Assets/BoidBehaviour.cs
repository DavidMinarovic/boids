using System.Collections.Generic;
using UnityEngine;

public class BoidsBehaviour : MonoBehaviour
{
    [Header("Susedia")]
    [Tooltip("Polomer okolia, v ktorom boid hlada susedov.")]
    public float radius = 3f;
    public bool logNeighbours = false;

    [Header("Pohyb a akceleracia")]
    public float acceleration = 5f;
    public float maxSpeed = 6f;

    [Header("Vahy pravidiel (Boids)")]
    [Range(0f, 3f)]
    [Tooltip("Ako velmi sa boid snazi vyrovnat smer so susedmi.")]
    public float alignmentWeight = 1f;

    [Range(0f, 3f)]
    [Tooltip("Ako velmi sa boid drzi pri strede skupiny (centroid).")]
    public float cohesionWeight = 1f;

    [Range(0f, 3f)]
    [Tooltip("Ako velmi sa boid vyhyba blizkym susedom.")]
    public float separationWeight = 1.5f;

    [Header("Rotacia")]
    [Tooltip("Ak je zapnute, pouzije Rigidbody2D.SetRotation namiesto priameho nastavovania transform.up.")]
    public bool usePhysicsRotation = false;

    private Rigidbody2D[] boids;

    private void Start()
    {
        // Nacitaj Rigidbody2D zo vsetkych priamych deti (boidov)
        List<Rigidbody2D> foundBoids = new List<Rigidbody2D>();

        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (child.TryGetComponent(out Rigidbody2D rb))
            {
                foundBoids.Add(rb);
            }
            else
            {
                Debug.LogWarning($"Dieta '{child.name}' nema Rigidbody2D a bolo preskocene.");
            }
        }

        boids = foundBoids.ToArray();
    }

    private void FixedUpdate()
    {
        if (boids == null || boids.Length == 0)
            return;

        float dt = Time.fixedDeltaTime;

        for (int i = 0; i < boids.Length; i++)
        {
            Rigidbody2D currentBoid = boids[i];
            if (currentBoid == null)
                continue;

            Vector2 currentPos = currentBoid.position;
            Vector2 currentUp = currentBoid.transform.up;

            // Akumulatory pre Alignment, Cohesion a Separation
            Vector2 accumulatedDir = currentUp;
            Vector2 accumulatedPos = currentPos;
            Vector2 directionAwayFromOthers = Vector2.zero;
            int neighboursCount = 0;

            // Prehladaj vsetkych ostatnych boidov a najdi susedov v okruhu radius
            for (int j = 0; j < boids.Length; j++)
            {
                if (i == j)
                    continue;

                Rigidbody2D otherBoid = boids[j];
                if (otherBoid == null)
                    continue;

                Vector2 otherPos = otherBoid.position;
                Vector2 offsetFromAtoB = otherPos - currentPos;
                float distance = offsetFromAtoB.magnitude;

                if (distance <= radius)
                {
                    if (logNeighbours)
                    {
                        Debug.Log($"Ja som boid {currentBoid.transform.name}, moj sused je {otherBoid.transform.name}, vzdialenost je {distance}");
                    }

                    // Alignment: pripocitaj smer suseda
                    accumulatedDir += (Vector2)otherBoid.transform.up;

                    // Cohesion: pripocitaj poziciu suseda
                    accumulatedPos += otherPos;

                    // Separation: normalizovany smer prec od suseda
                    if (distance > 0.0001f)
                    {
                        Vector2 awayDir = (offsetFromAtoB * -1f).normalized;
                        directionAwayFromOthers += awayDir;
                    }

                    neighboursCount++;
                }
            }

            // 1. ALIGNMENT - priemerny smer a sila
            int totalCount = neighboursCount + 1;
            Vector2 averageDir = accumulatedDir / totalCount;
            Vector2 alignmentForce = averageDir.sqrMagnitude > 0.0001f
                ? averageDir.normalized * (acceleration * dt)
                : Vector2.zero;

            // 2. COHESION - centroid (priemerna pozicia) a sila smerom k nemu
            Vector2 centroid = accumulatedPos / totalCount;
            Vector2 offsetToCentroid = centroid - currentPos;
            Vector2 cohesionForce = offsetToCentroid.sqrMagnitude > 0.0001f
                ? offsetToCentroid.normalized * (acceleration * dt)
                : Vector2.zero;

            // 3. SEPARATION - spriemerovanie smerov prec od susedov a sila
            Vector2 separationForce = Vector2.zero;
            if (neighboursCount > 0)
            {
                directionAwayFromOthers /= neighboursCount;
                separationForce = directionAwayFromOthers * (acceleration * dt);
            }

            // Zakladna akceleracia vpred + vazene sily
            Vector2 currentAccel = currentUp * (acceleration * dt);
            Vector2 wishVelocity = currentBoid.linearVelocity
                                   + currentAccel
                                   + alignmentForce * alignmentWeight
                                   + cohesionForce * cohesionWeight
                                   + separationForce * separationWeight;

            // Clampnutie na maximalnu rychlost
            Vector2 clampedVelocity = Vector3.ClampMagnitude(wishVelocity, maxSpeed);
            currentBoid.linearVelocity = clampedVelocity;

            // Uloha 4: otocenie do smeru pohybu
            if (clampedVelocity.sqrMagnitude > 0.0001f)
            {
                if (usePhysicsRotation)
                {
                    float angle = Mathf.Atan2(clampedVelocity.y, clampedVelocity.x) * Mathf.Rad2Deg - 90f;
                    currentBoid.SetRotation(angle);
                }
                else
                {
                    currentBoid.transform.up = clampedVelocity;
                }
            }
        }
    }
}