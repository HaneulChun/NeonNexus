using UnityEngine;
using FMOD;
using FMODUnity;

using Debug = UnityEngine.Debug;

public class SetFMODValue : SetSliderValue
{
    [SerializeField] private string _parameterName = "Volume";

    protected override void SetValue(float value)
    {
        base.SetValue(value);

        float remappedValue = SliderValueToOutputValue(value);
        
        RESULT result = RuntimeManager.StudioSystem.setParameterByName(_parameterName, remappedValue);
        if (result != RESULT.OK)
        {
            Debug.LogWarning($"FMOD parameter {_parameterName} set fail: {result}");
        }
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        RESULT result = RuntimeManager.StudioSystem.getParameterByName(_parameterName, out float value);
        if (result == RESULT.OK)
        {
            float sliderValue = OutputValueToSliderValue(value);
            
            //set slider value (without triggering unity event)
            _slider.SetValueWithoutNotify(sliderValue);
        }
    }
}
