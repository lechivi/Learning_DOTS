using Unity.Entities;
using UnityEngine;

public class SelectedAuthoring : MonoBehaviour
{
    [SerializeField] private GameObject _visualObject;
    [SerializeField] private float _showScale = 2f;
    
    class Baker : Baker<SelectedAuthoring>
    {
        public override void Bake(SelectedAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new Selected
            {
                VisualEntity = GetEntity(authoring._visualObject, TransformUsageFlags.Dynamic),
                ShowScale = authoring._showScale
            });
            SetComponentEnabled<Selected>(entity, false);
        }
    }
}

public struct Selected : IComponentData, IEnableableComponent
{
    public Entity VisualEntity;
    public float ShowScale;

    public bool OnSelected;
    public bool OnDeselected;
}

