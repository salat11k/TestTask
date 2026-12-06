using UnityEngine;

[CreateAssetMenu(fileName = "InventoryData", menuName = "Game/InventoryData")]
public class InventoryData : ScriptableObject
{
    [field:SerializeField] public int Capacity { get; private set; }
}
