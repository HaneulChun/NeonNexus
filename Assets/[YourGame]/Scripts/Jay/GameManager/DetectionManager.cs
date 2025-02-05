using UnityEngine;
using UnityEngine.UI;

public class DetectionManager : MonoBehaviour
{
    public float sliderAmount;
    public Slider slider;
    public Image fillImage;
    public float drainSpeed = 0.5f;
    
    void Update()
    {
        if (sliderAmount > 0)
        {
            sliderAmount -= drainSpeed * Time.deltaTime;
        }
        
        // Update the slider when the player is spotted
        if (slider != null) slider.value = sliderAmount;
        
        // Change color based on the fill
        if (fillImage != null)
        {
            if (sliderAmount >= 0.75)
            {
                fillImage.color = Color.red;  
            }
            else if (sliderAmount >= 0.50)
            {
                fillImage.color = Color.yellow;  
            }
            else if (sliderAmount >= 0.25)
            {
                fillImage.color = Color.green;
            }
            else
            {
                fillImage.color = Color.white;  
            }
        }
        
        slider.value = sliderAmount;
        
    }
}
