using Unity.Entities;
using UnityEngine;

public class TargetAuthoring : MonoBehaviour
{

    class Baker : Baker<TargetAuthoring>
    {
        public override void Bake(TargetAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.None);
            AddComponent<Target>(entity);
        }
    }
}

public struct Target : IComponentData
{
    public Entity TargetEntity;
}
