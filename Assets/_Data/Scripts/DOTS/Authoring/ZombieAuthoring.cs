using Unity.Entities;
using UnityEngine;

public class ZombieAuthoring : MonoBehaviour
{
    class Baker : Baker<ZombieAuthoring>
    {
        public override void Bake(ZombieAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent<Zombie>(entity);
        }
    }
}

public struct Zombie : IComponentData
{

}