using Unity.Entities;
using UnityEngine;

public class FindTargetAuthoring : MonoBehaviour
{
    [SerializeField] private float _range = 5f;
    [SerializeField] private Factory _targetFactory;
    [SerializeField] private float _timerMax = 0.3f;

    class Baker : Baker<FindTargetAuthoring>
    {
        public override void Bake(FindTargetAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.None);
            AddComponent(entity, new FindTarget
            {
                Range = authoring._range,
                TargetFactory = authoring._targetFactory,
                TimerMax = authoring._timerMax,
            });
        }
    }
}

public struct FindTarget : IComponentData
{
    public float Range;
    public Factory TargetFactory;
    public float TimerMax;
    public float Timer;
}
