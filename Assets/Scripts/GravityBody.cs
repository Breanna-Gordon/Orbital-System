using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GravityBody : MonoBehaviour
{
    public float mass = 1f;
    public Rigidbody rb;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.mass = mass;
        }
    }
    
    void FixedUpdate()
    {
        GravityBody[] allBodies = FindObjectsOfType<GravityBody>();
        
        foreach (GravityBody other in allBodies)
        {
            if (other != null && other != this && other.rb != null)
            {
                ApplyGravity(other);
            }
        }
    }
    
    void ApplyGravity(GravityBody other)
    {
        if (other == null || other.rb == null || rb == null) return;
        if (!other.gameObject.activeInHierarchy) return;
        
        Vector3 direction = other.transform.position - transform.position;
        float distance = direction.magnitude;
        
        if (distance < 0.1f) return;
        
        float forceMagnitude = GravitySimulation.gravitationalConstant * 
                              (mass * other.mass) / (distance * distance);
        
        Vector3 force = direction.normalized * forceMagnitude;
        rb.AddForce(force);
    }
    
    public void SetMass(float newMass)
    {
        mass = newMass;
        if (rb != null)
        {
            rb.mass = newMass;
        }
        
        float scale = Mathf.Pow(mass, 0.33f);
        transform.localScale = Vector3.one * scale;
    }
}