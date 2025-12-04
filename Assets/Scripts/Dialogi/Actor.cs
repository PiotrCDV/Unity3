using UnityEngine;

[CreateAssetMenu(fileName = "Actor", menuName = "Scriptable Objects/Actor")]
public class Actor : ScriptableObject
{
    [field : SerializeField] public string Name {  get; private set; }
    [field : SerializeField] public Sprite Sprite {  get; private set; }

}
