using UnityEngine;

// allows use of the header [ShowIf("condition", <value>)]
public class ShowIfAttribute : PropertyAttribute
{
    private string condition;
    private object value;

    public string Condition => condition;
    public object Value => value;

    public ShowIfAttribute(string condition, object value) : base(true)
    {
        this.condition = condition;
        this.value = value;
    }
}