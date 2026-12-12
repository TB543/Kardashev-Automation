using UnityEngine;

// allows use of the header [ShowIf("condition", <value>)]
public class ShowSumAttribute : PropertyAttribute
{
    private string value;
    private string label;

    public string Value => value;
    public string Label => label;

    public ShowSumAttribute(string value, string label) : base(true)
    {
        this.value = value;
        this.label = label;
    }
}