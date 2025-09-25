// using Unity.Burst;
// using Unity.Entities;
// using UnityEngine;

// partial struct TestSelectSystem : ISystem
// {
//     [BurstCompile]
//     public void OnUpdate(ref SystemState state)
//     {
//         int unitCount = 0;
//         foreach (
//                 RefRW<Zombie> zombie
//                 in SystemAPI.Query<
//                     RefRW<Zombie>>())
//                     // .WithDisabled<Selected>())   // with the disabled component
//                     // .WithPresent<Selected>())       // with the component
                    
//         {
//             unitCount++;
//         }
//         Debug.Log($"Unit Count: {unitCount}");
//     }
// }
