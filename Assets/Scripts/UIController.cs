using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIController : MonoBehaviour
{
    public Slider gravitySlider;
    public Slider timeScaleSlider;
    public Slider massSlider;
    public Button clearButton;
    
    public TextMeshProUGUI gravityText;
    public TextMeshProUGUI timeScaleText;
    public TextMeshProUGUI massText;
    
    private GravitySimulation simulation;
    
    void Start()
    {
        simulation = FindObjectOfType<GravitySimulation>();
        
        if (gravitySlider != null)
        {
            gravitySlider.value = GravitySimulation.gravitationalConstant;
            gravitySlider.onValueChanged.AddListener(OnGravityChanged);
        }
        
        if (timeScaleSlider != null)
        {
            timeScaleSlider.value = 1f;
            timeScaleSlider.onValueChanged.AddListener(OnTimeScaleChanged);
        }
        
        if (massSlider != null)
        {
            massSlider.value = 1f;
            massSlider.onValueChanged.AddListener(OnMassChanged);
        }
        
        if (clearButton != null)
        {
            clearButton.onClick.AddListener(OnClearClicked);
        }
        
        UpdateUI();
    }
    
    void OnGravityChanged(float value)
    {
        GravitySimulation.gravitationalConstant = value;
        UpdateUI();
    }
    
    void OnTimeScaleChanged(float value)
    {
        GravitySimulation.timeScale = value;
        UpdateUI();
    }
    
    void OnMassChanged(float value)
    {
        if (simulation != null)
        {
            simulation.defaultMass = value;
        }
        UpdateUI();
    }
    
    void OnClearClicked()
    {
        if (simulation != null)
        {
            simulation.ClearAllBodies();
        }
    }
    
    void UpdateUI()
    {
        if (gravityText != null)
        {
            gravityText.text = $"Gravity: {GravitySimulation.gravitationalConstant:F1}";
        }
        
        if (timeScaleText != null)
        {
            timeScaleText.text = $"Time Scale: {GravitySimulation.timeScale:F1}x";
        }
        
        if (massText != null && simulation != null)
        {
            massText.text = $"Mass: {simulation.defaultMass:F1}";
        }
    }
}