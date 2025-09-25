using Unity.Entities;
using UnityEngine;

class UnitAuthoring : MonoBehaviour
{
    [SerializeField] private Factory _factory;

    class Baker : Baker<UnitAuthoring>
    {
        public override void Bake(UnitAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new Unit
            {
                Factory = authoring._factory
            });
        }
    }
}

public struct Unit : IComponentData
{
    public Factory Factory;
}

