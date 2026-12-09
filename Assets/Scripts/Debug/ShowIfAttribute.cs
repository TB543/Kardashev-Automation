using UnityEngine;

// allows use of the header [ShowIf("type", NoiseGenerator.PostProcessingType.Contrast)]
public class ShowIfAttribute : PropertyAttribute
{
    public string condition;
    public object value;

    public ShowIfAttribute(string condition, object value)
    {
        this.condition = condition;
        this.value = value;
    }
}