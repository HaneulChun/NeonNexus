using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public class SetGammaValue : SetSliderValue
{
    [SerializeField] private VolumeProfile _profile;

    protected override void SetValue(float value)
    {
        Debug.Log("Set Gamma Value to " + value + "");
        base.SetValue(value);

        if (_profile.TryGet(out LiftGammaGain liftGammaGain))
        {
            float gammaValue = SliderValueToOutputValue(value);
            liftGammaGain.gamma.value = Vector4.one * gammaValue;
        }
        else
        {
            Debug.LogWarning("No LiftGammaGain found on volume!", _profile);
        }
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if (_profile.TryGet(out LiftGammaGain liftGammaGain))
        {
            float currentGamma = liftGammaGain.gamma.value.x;
            float sliderValue = OutputValueToSliderValue(currentGamma);
            
            //set slider value (without triggering unity event)
            _slider.SetValueWithoutNotify(sliderValue);
        }
    }
}
