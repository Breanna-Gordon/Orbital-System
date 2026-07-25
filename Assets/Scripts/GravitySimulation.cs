using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

public class GravitySimulation : MonoBehaviour
{
    public static float gravitationalConstant = 10f;
    public static float timeScale = 1f;
    
    public GameObject celestialBodyPrefab;
    public float defaultMass = 1f;
    public float spawnDistance = 5f;  // REDUCED - spawn closer!
    
    private Vector3 spawnPosition;
    private Vector3 initialVelocity;
    private bool isDragging = false;
    private LineRenderer trajectoryLine;
    
    private List<GameObject> recentlySpawned = new List<GameObject>();
    private float spawnProtectionTime = 3f;  // INCREASED - protect longer!
    
    void Start()
    {
        GameObject lineObj = new GameObject("TrajectoryLine");
        trajectoryLine = lineObj.AddComponent<LineRenderer>();
        trajectoryLine.startWidth = 0.15f;
        trajectoryLine.endWidth = 0.05f;
        trajectoryLine.positionCount = 0;
        trajectoryLine.material = new Material(Shader.Find("Sprites/Default"));
        trajectoryLine.numCornerVertices = 5;
        trajectoryLine.numCapVertices = 5;
        
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { 
                new GradientColorKey(Color.yellow, 0.0f),
                new GradientColorKey(new Color(1f, 0.5f, 0f), 0.5f),
                new GradientColorKey(Color.red, 1.0f)
            },
            new GradientAlphaKey[] { 
                new GradientAlphaKey(1f, 0.0f),
                new GradientAlphaKey(0.8f, 1.0f)
            }
        );
        trajectoryLine.colorGradient = gradient;
    }
    
    void Update()
    {
        Time.timeScale = timeScale;
        HandleSpawning();
        CleanupDistantBodies();
    }
    
    void HandleSpawning()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            if (isDragging)
            {
                isDragging = false;
                trajectoryLine.positionCount = 0;
            }
            return;
        }
        
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            spawnPosition = ray.origin + ray.direction * spawnDistance;
            isDragging = true;
            Debug.Log($"Spawn position: {spawnPosition}, Distance from origin: {spawnPosition.magnitude}");
        }
        
        if (isDragging && Input.GetMouseButton(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            Vector3 currentPos = ray.origin + ray.direction * spawnDistance;
            
            Vector3 toCenter = -spawnPosition;
            Vector3 radial = toCenter.normalized;
            Vector3 tangent = Vector3.Cross(radial, Vector3.up).normalized;
            
            Vector3 dragDirection = (currentPos - spawnPosition).normalized;
            float dragLength = Vector3.Distance(currentPos, spawnPosition);
            
            initialVelocity = (tangent * dragLength * 0.3f + dragDirection * dragLength * 0.1f);
            initialVelocity.y = Mathf.Max(-0.5f, initialVelocity.y);
            
            int segments = 15;
            trajectoryLine.positionCount = segments;
            
            for (int i = 0; i < segments; i++)
            {
                float t = i / (float)(segments - 1);
                Vector3 point = Vector3.Lerp(spawnPosition, currentPos, t);
                trajectoryLine.SetPosition(i, point);
            }
        }
        
        if (isDragging && Input.GetMouseButtonUp(0))
        {
            SpawnBody(spawnPosition, initialVelocity);
            isDragging = false;
            trajectoryLine.positionCount = 0;
        }
    }
    
    void CleanupDistantBodies()
    {
        // Clean up null entries
        recentlySpawned.RemoveAll(obj => obj == null);
        
        GravityBody[] bodies = FindObjectsOfType<GravityBody>();
        
        foreach (GravityBody body in bodies)
        {
            if (body == null || body.gameObject == null) continue;
            
            // CRITICAL: Skip protected objects!
            if (recentlySpawned.Contains(body.gameObject))
            {
                Debug.Log($"Skipping protected body: {body.name} at {body.transform.position.magnitude}");
                continue;
            }
            
            float distance = body.transform.position.magnitude;
            
            // INCREASED distance threshold
            if (distance > 200f)
            {
                Debug.Log($"Destroying distant body at: {distance}");
                Destroy(body.gameObject);
            }
        }
    }
    
    void SpawnBody(Vector3 position, Vector3 velocity)
    {
        if (celestialBodyPrefab == null)
        {
            Debug.LogError("Prefab not assigned!");
            return;
        }
        
        Debug.Log($"Spawning at {position}, distance from origin: {position.magnitude}");
        
        GameObject body = Instantiate(celestialBodyPrefab, position, Quaternion.identity);
        
        if (body == null)
        {
            Debug.LogError("Instantiate failed!");
            return;
        }
        
        Debug.Log($"Body created: {body.name}");
        
        // Add to protection list IMMEDIATELY
        recentlySpawned.Add(body);
        StartCoroutine(RemoveFromProtectionAfterDelay(body, spawnProtectionTime));
        
        GravityBody gravBody = body.GetComponent<GravityBody>();
        if (gravBody == null)
        {
            Debug.LogError("No GravityBody component!");
            Destroy(body);
            return;
        }
        
        gravBody.SetMass(defaultMass);
        
        if (gravBody.rb != null)
        {
            gravBody.rb.useGravity = false;
            gravBody.rb.velocity = velocity;
        }
        
        Renderer renderer = body.GetComponent<Renderer>();
        if (renderer != null)
        {
            Color planetColor = Random.ColorHSV(0f, 1f, 0.5f, 1f, 0.8f, 1f);
            renderer.material.color = planetColor;
            
            TrailRenderer trail = body.GetComponent<TrailRenderer>();
            if (trail != null)
            {
                SetupTrail(trail, planetColor);
            }
        }
        
        Debug.Log($"Spawn complete! Protected for {spawnProtectionTime} seconds");
    }
    
    private IEnumerator RemoveFromProtectionAfterDelay(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        
        if (obj != null)
        {
            recentlySpawned.Remove(obj);
            Debug.Log($"Protection removed from: {obj.name}");
        }
    }
    
    void SetupTrail(TrailRenderer trail, Color planetColor)
    {
        trail.time = 8f;
        trail.minVertexDistance = 0.15f;
        trail.numCornerVertices = 0;
        trail.numCapVertices = 5;
        trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        
        AnimationCurve widthCurve = new AnimationCurve();
        widthCurve.AddKey(0.0f, 0.25f);
        widthCurve.AddKey(0.05f, 0.3f);
        widthCurve.AddKey(0.1f, 0.2f);
        widthCurve.AddKey(0.15f, 0.28f);
        widthCurve.AddKey(0.2f, 0.22f);
        widthCurve.AddKey(0.3f, 0.26f);
        widthCurve.AddKey(0.5f, 0.24f);
        widthCurve.AddKey(0.7f, 0.2f);
        widthCurve.AddKey(0.85f, 0.12f);
        widthCurve.AddKey(1.0f, 0.0f);
        trail.widthCurve = widthCurve;
        
        Color bright = planetColor * 3f;
        Color medium = planetColor * 1.5f;
        Color dim = planetColor * 0.6f;
        
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { 
                new GradientColorKey(bright, 0.0f),
                new GradientColorKey(bright, 0.1f),
                new GradientColorKey(medium, 0.25f),
                new GradientColorKey(planetColor, 0.4f),
                new GradientColorKey(dim, 0.6f),
                new GradientColorKey(dim, 0.8f),
                new GradientColorKey(Color.black, 1.0f)
            },
            new GradientAlphaKey[] { 
                new GradientAlphaKey(1f, 0.0f),
                new GradientAlphaKey(0.95f, 0.2f),
                new GradientAlphaKey(0.8f, 0.4f),
                new GradientAlphaKey(0.5f, 0.6f),
                new GradientAlphaKey(0.2f, 0.85f),
                new GradientAlphaKey(0.0f, 1.0f)
            }
        );
        trail.colorGradient = gradient;
        
        Material trailMat = new Material(Shader.Find("Particles/Standard Unlit"));
        trailMat.SetColor("_Color", planetColor);
        trailMat.SetColor("_EmissionColor", bright);
        trailMat.EnableKeyword("_EMISSION");
        trail.material = trailMat;
    }
    
    public void ClearAllBodies()
    {
        recentlySpawned.Clear();
        
        GravityBody[] bodies = FindObjectsOfType<GravityBody>();
        
        foreach (GravityBody body in bodies)
        {
            if (body != null && body.gameObject != null)
            {
                Destroy(body.gameObject);
            }
        }
    }
}