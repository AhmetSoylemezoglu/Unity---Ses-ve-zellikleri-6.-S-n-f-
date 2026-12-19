using UnityEngine;

[CreateAssetMenu(fileName = "YeniDiyalog", menuName = "Diyalog/Sohbet")]
public class DialogueData : ScriptableObject
{
    [TextArea(3, 10)]
    public string[] sentences;
}
