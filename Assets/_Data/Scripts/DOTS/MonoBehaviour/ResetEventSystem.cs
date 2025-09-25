using Unity.Entities;

[UpdateInGroup(typeof(LateSimulationSystemGroup))]
partial struct ResetEventSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        foreach (RefRW<Selected> selected in SystemAPI.Query<RefRW<Selected>>().WithPresent<Selected>())
        {
            if (selected.ValueRW.OnSelected)
            {
                selected.ValueRW.OnSelected = false;
            }

            if (selected.ValueRW.OnDeselected)
            {
                selected.ValueRW.OnDeselected = false;
            }
        }
    }
}
