using Unity.Collections;
using Unity.Entities;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;

partial struct FindTargetSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        PhysicsWorldSingleton physicsWorldSingleton = SystemAPI.GetSingleton<PhysicsWorldSingleton>();
        CollisionWorld collisionWorld = physicsWorldSingleton.CollisionWorld;
        NativeList<DistanceHit> distantHitList = new NativeList<DistanceHit>(Allocator.Temp);

        foreach ((
            RefRO<LocalTransform> localTransform,
            RefRW<FindTarget> findTarget,
            RefRW<Target> target)
            in SystemAPI.Query<
                RefRO<LocalTransform>,
                RefRW<FindTarget>,
                RefRW<Target>>())
        {
            findTarget.ValueRW.Timer -= SystemAPI.Time.DeltaTime;
            if (findTarget.ValueRO.Timer > 0)
            {
                continue;
            }
            findTarget.ValueRW.Timer = findTarget.ValueRO.TimerMax;

            distantHitList.Clear();
            CollisionFilter collisionFilter = new CollisionFilter
            {
                BelongsTo = ~0u,
                CollidesWith = 1u << GameAssets.LAYER_UNIT,
                GroupIndex = 0
            };
            if (collisionWorld.OverlapSphere(
                    localTransform.ValueRO.Position,
                    findTarget.ValueRO.Range,
                    ref distantHitList,
                    collisionFilter))
            {
                Entity targetEntity = Entity.Null;
                foreach (DistanceHit distanceHit in distantHitList)
                {
                    Entity hitEntity = distanceHit.Entity;
                    if (state.EntityManager.HasComponent<Unit>(hitEntity))
                    {
                        Unit targetUnit = state.EntityManager.GetComponentData<Unit>(hitEntity);
                        if (targetUnit.Factory == findTarget.ValueRO.TargetFactory)
                        {
                            // Found the target
                            // Do something with the targetEntity
                            targetEntity = hitEntity;
                            break;
                        }
                    }
                }

                if (targetEntity == Entity.Null)
                {
                    target.ValueRW.TargetEntity = Entity.Null;
                }
                else
                {
                    target.ValueRW.TargetEntity = targetEntity;
                }
            }

        }
    }

}