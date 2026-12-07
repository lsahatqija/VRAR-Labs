using UnityEngine;

[CreateAssetMenu(menuName = "AR Exhibit/Exhibit Data")]
public sealed class ExhibitData : ScriptableObject
{
    public string title;
    [TextArea] public string description;
}
