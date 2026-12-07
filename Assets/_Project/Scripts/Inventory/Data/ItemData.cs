using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Game/ItemData")]
public class ItemData : ScriptableObject
{
    [field: SerializeField] public string ID { get; private set; }
    [field: SerializeField] public string Name { get; private set; }
    [field:SerializeField] public string Description { get; private set; }
    [field: SerializeField] public Sprite ObjectSprite { get; private set; }  
}
