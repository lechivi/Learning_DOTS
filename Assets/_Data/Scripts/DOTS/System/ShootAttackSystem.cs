using Unity.Burst;
using Unity.Entities;
using UnityEngine;

partial struct ShootAttackSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        foreach ((
            RefRW<ShootAttack> shootAttack,
            RefRO<Target> target) 
            in SystemAPI.Query<
                RefRW<ShootAttack>,
                RefRO<Target>>())
        {
            if (target.ValueRO.TargetEntity == Entity.Null)
            {
                continue;
            }

            shootAttack.ValueRW.Timer -= SystemAPI.Time.DeltaTime;
            if (shootAttack.ValueRO.Timer > 0)
            {
                continue;
            }
            shootAttack.ValueRW.Timer = shootAttack.ValueRO.TimerMax;

            // Shoot the target
            // Do something with the targetEntity
            Debug.Log("Shoot the target");
        }
    }
}
