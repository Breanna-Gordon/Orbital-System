using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioClip ambientLoop;
    public bool audioEnabled = true;
    [Range(0f, 1f)]
    public float masterVolume = 0.5f;
    
    [Header("Reactivity Thresholds")]
    [Range(0f, 1f)]
    public float lowThreshold = 0.3f;
    [Range(0f, 1f)]
    public float mediumThreshold = 0.6f;
    [Range(0f, 1f)]
    public float highThreshold = 0.9f;
    
    private AudioSource audioSource;
    private string currentIntensity = "low";
    
    private float targetPitch = 1f;
    private float targetVolume = 0.5f;
    
    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = ambientLoop;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        
        if (audioEnabled && ambientLoop != null)
        {
            audioSource.volume = masterVolume;
            audioSource.pitch = 1f;
            audioSource.Play();
        }
    }
    
    void Update()
    {
        if (!audioEnabled || audioSource == null)
        {
            audioSource.volume = Mathf.Lerp(audioSource.volume, 0, Time.deltaTime * 3f);
            return;
        }
        
        float intensity = CalculateIntensity();
        ApplyThresholdLogic(intensity);
        
        audioSource.pitch = Mathf.Lerp(audioSource.pitch, targetPitch, Time.deltaTime * 3f);
        audioSource.volume = Mathf.Lerp(audioSource.volume, targetVolume, Time.deltaTime * 3f);
    }
    
    float CalculateIntensity()
    {
        GravityBody[] bodies = FindObjectsOfType<GravityBody>();
        
        if (bodies.Length == 0)
        {
            return 0f;
        }
        
        float countFactor = Mathf.Clamp01(bodies.Length / 10f);
        
        float totalSpeed = 0f;
        foreach (GravityBody body in bodies)
        {
            totalSpeed += body.rb.velocity.magnitude;
        }
        float speedFactor = Mathf.Clamp01(totalSpeed / (bodies.Length * 10f));
        
        float gravityFactor = Mathf.Clamp01((GravitySimulation.gravitationalConstant - 1f) / 49f);
        float timeFactor = Mathf.Clamp01(GravitySimulation.timeScale / 3f);
        
        float intensity = (countFactor * 0.3f) + 
                         (speedFactor * 0.3f) + 
                         (gravityFactor * 0.2f) + 
                         (timeFactor * 0.2f);
        
        return Mathf.Clamp01(intensity);
    }
    
    void ApplyThresholdLogic(float intensity)
    {
        string newIntensity;
        
        if (intensity >= highThreshold)
        {
            newIntensity = "high";
            targetPitch = 1.8f;
            targetVolume = masterVolume * 1.5f;
        }
        else if (intensity >= mediumThreshold)
        {
            newIntensity = "medium";
            targetPitch = 1.3f;
            targetVolume = masterVolume * 1.1f;
        }
        else if (intensity >= lowThreshold)
        {
            newIntensity = "low";
            targetPitch = 0.9f;
            targetVolume = masterVolume * 0.89f;
        }
        else
        {
            newIntensity = "minimal";
            targetPitch = 0.6f;
            targetVolume = masterVolume * 0.5f;
        }
        
        if (newIntensity != currentIntensity)
        {
            currentIntensity = newIntensity;
        }
        
        targetVolume = Mathf.Clamp(targetVolume, 0f, 1f);
        targetPitch = Mathf.Clamp(targetPitch, 0.5f, 2f);
    }
}