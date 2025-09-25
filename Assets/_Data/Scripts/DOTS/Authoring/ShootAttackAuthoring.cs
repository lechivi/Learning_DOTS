using Unity.Entities;
using UnityEngine;

public class ShootAttackAuthoring : MonoBehaviour
{
    [SerializeField] private float _timerMax = 0.3f;

    class Baker : Baker<ShootAttackAuthoring>
    {
        public override void Bake(ShootAttackAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.None);
            AddComponent(entity, new ShootAttack
            {
                TimerMax = authoring._timerMax
            });
        }
    }
}

public struct ShootAttack : IComponentData
{
    public float TimerMax;
    public float Timer;
}

