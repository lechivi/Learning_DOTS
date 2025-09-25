using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;

partial struct UnitMoveSystem : ISystem
{
    public static readonly float REACH_TARGET_DISTANCE_SQ = 5f;

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        // WorkOnMainThread(ref state);

        UnitMoveJob unitMoveJob = new UnitMoveJob
        {
            DeltaTime = SystemAPI.Time.DeltaTime
        };
        unitMoveJob.ScheduleParallel();
    }

    private void WorkOnMainThread(ref SystemState state)
    {
        foreach ((
            RefRW<LocalTransform> localTransform,
            RefRO<UnitMover> unitMover,
            RefRW<PhysicsVelocity> physicsVelocity)
            in SystemAPI.Query<
                RefRW<LocalTransform>,
                RefRO<UnitMover>,
                RefRW<PhysicsVelocity>>())
        {
            float3 moveDirection = unitMover.ValueRO.TargetPosition - localTransform.ValueRO.Position;
            if (math.lengthsq(moveDirection) < REACH_TARGET_DISTANCE_SQ)
            {
                physicsVelocity.ValueRW.Linear = float3.zero;
                physicsVelocity.ValueRW.Angular = float3.zero;
                return;
            }

            moveDirection = math.normalize(moveDirection);

            localTransform.ValueRW.Rotation = math.slerp(
                localTransform.ValueRO.Rotation,
                quaternion.LookRotation(moveDirection, math.up()),
                unitMover.ValueRO.RotationSpeed * SystemAPI.Time.DeltaTime);

            physicsVelocity.ValueRW.Linear = moveDirection * unitMover.ValueRO.MoveSpeed;
            physicsVelocity.ValueRW.Angular = float3.zero;
        }
    }
}

[BurstCompile]
public partial struct UnitMoveJob : IJobEntity
{
    public float DeltaTime;

    public void Execute(ref LocalTransform localTransform, in UnitMover unitMover, ref PhysicsVelocity physicsVelocity)
    {
        float3 moveDirection = unitMover.TargetPosition - localTransform.Position;
        if (math.lengthsq(moveDirection) < UnitMoveSystem.REACH_TARGET_DISTANCE_SQ)
        {
            physicsVelocity.Linear = float3.zero;
            physicsVelocity.Angular = float3.zero;
            return;
        }

        moveDirection = math.normalize(moveDirection);

        localTransform.Rotation = math.slerp(
            localTransform.Rotation,
            quaternion.LookRotation(moveDirection, math.up()),
            unitMover.RotationSpeed * DeltaTime);

        physicsVelocity.Linear = moveDirection * unitMover.MoveSpeed;
        physicsVelocity.Angular = float3.zero;
    }
}