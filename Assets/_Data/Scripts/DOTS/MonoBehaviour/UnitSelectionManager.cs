using System;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;

public class UnitSelectionManager : MonoSingleton<UnitSelectionManager>
{
    public event EventHandler OnSelectionAreaStart;
    public event EventHandler OnSelectionAreaEnd;

    [Header("SETTINGS")]
    [SerializeField] private float _multipleSelectionAreaSizeMin = 1000f;
    [SerializeField] private float _ringSize = 10f;

    [Header("DEBUG")]
    [SerializeField] private bool _isLog = false;

    private Vector2 _selectionStartPosition;
    private Camera _mainCamera;

    private void Start()
    {
        _mainCamera = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Log("Selection started", gameObject);
            _selectionStartPosition = Input.mousePosition;
            OnSelectionAreaStart?.Invoke(this, EventArgs.Empty);
        }

        if (Input.GetMouseButtonUp(0))
        {
            Log("Selection ended", gameObject);
            Vector2 selectionEndPosition = Input.mousePosition;

            EntityManager entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;

            // Deselect all selected units
            EntityQuery entityQuery = new EntityQueryBuilder(Allocator.Temp)
                .WithAll<Selected>().Build(entityManager);
            NativeArray<Entity> entityArray = entityQuery.ToEntityArray(Allocator.Temp);
            NativeArray<Selected> selectedArray = entityQuery.ToComponentDataArray<Selected>(Allocator.Temp);

            for (int i = 0; i < entityArray.Length; i++)
            {
                entityManager.SetComponentEnabled<Selected>(entityArray[i], false);
                Selected selected = selectedArray[i];
                selected.OnDeselected = true;
                entityManager.SetComponentData(entityArray[i], selected);
            }

            Rect selectionAreaRect = GetSelectionAreaRect();
            float selectionAreaSize = selectionAreaRect.width * selectionAreaRect.height;
            bool isMultipleSelection = selectionAreaSize >= _multipleSelectionAreaSizeMin;
            if (isMultipleSelection)
            {
                // Select units within the selection area
                entityQuery = new EntityQueryBuilder(Allocator.Temp)
                    .WithAll<LocalTransform, Unit>().WithPresent<Selected>().Build(entityManager);
                entityArray = entityQuery.ToEntityArray(Allocator.Temp);

                NativeArray<LocalTransform> localTransformArray = entityQuery.ToComponentDataArray<LocalTransform>(Allocator.Temp);
                for (int i = 0; i < entityArray.Length; i++)
                {
                    LocalTransform localTransform = localTransformArray[i];
                    Vector2 unitScreenPosition = _mainCamera.WorldToScreenPoint(localTransform.Position);
                    if (selectionAreaRect.Contains(unitScreenPosition))
                    {
                        entityManager.SetComponentEnabled<Selected>(entityArray[i], true);
                        Selected selected = entityManager.GetComponentData<Selected>(entityArray[i]);
                        selected.OnSelected = true;
                        entityManager.SetComponentData(entityArray[i], selected);
                    }
                }
            }
            else
            {
                // Single selection
                entityQuery = entityManager.CreateEntityQuery(typeof(PhysicsWorldSingleton));
                PhysicsWorldSingleton physicsWorldSingleton = entityQuery.GetSingleton<PhysicsWorldSingleton>();
                CollisionWorld collisionWorld = physicsWorldSingleton.CollisionWorld;
                UnityEngine.Ray cameraRay = _mainCamera.ScreenPointToRay(selectionEndPosition);
                RaycastInput raycastInput = new RaycastInput
                {
                    Start = cameraRay.GetPoint(0f),
                    End = cameraRay.GetPoint(9999f),
                    Filter = new CollisionFilter
                    {
                        BelongsTo = ~0u,
                        CollidesWith = 1u << GameAssets.LAYER_UNIT,
                        GroupIndex = 0
                    }
                };
                if (collisionWorld.CastRay(raycastInput, out Unity.Physics.RaycastHit raycastHit))
                {
                    if (entityManager.HasComponent<Unit>(raycastHit.Entity) && entityManager.HasComponent<Selected>(raycastHit.Entity))
                    {
                        // Hit the unit, select it
                        entityManager.SetComponentEnabled<Selected>(raycastHit.Entity, true);
                        Selected selected = entityManager.GetComponentData<Selected>(raycastHit.Entity);
                        selected.OnSelected = true;
                        entityManager.SetComponentData(raycastHit.Entity, selected);
                    }
                }
            }


            OnSelectionAreaEnd?.Invoke(this, EventArgs.Empty);
        }

        if (Input.GetMouseButtonDown(1))
        {
            Vector3 mouseWorldPosition = MouseWorldPosition.Instance.GetMouseWorldPosition();

            // Get the EntityManager and create a query for all UnitMover entities
            EntityManager entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
            EntityQuery entityQuery = new EntityQueryBuilder(Allocator.Temp)
                .WithAll<UnitMover, Selected>().Build(entityManager);

            // Get the entities and their UnitMover components
            NativeArray<Entity> entityArray = entityQuery.ToEntityArray(Allocator.Temp);
            NativeArray<UnitMover> unitMoverArray = entityQuery.ToComponentDataArray<UnitMover>(Allocator.Temp);
            NativeArray<float3> movePositionArray = GenerateMovePositionArray(mouseWorldPosition, entityArray.Length);

            for (int i = 0; i < entityArray.Length; i++)
            {
                UnitMover unitMover = unitMoverArray[i];
                unitMover.TargetPosition = movePositionArray[i];

                unitMoverArray[i] = unitMover;
            }

            // Apply the modified UnitMover components back to the entities
            entityQuery.CopyFromComponentDataArray(unitMoverArray);
        }

    }

    public Rect GetSelectionAreaRect()
    {
        Vector2 selectionEndPosition = Input.mousePosition;

        Vector2 lowerLeft = new Vector2(
            Mathf.Min(_selectionStartPosition.x, selectionEndPosition.x),
            Mathf.Min(_selectionStartPosition.y, selectionEndPosition.y));

        Vector2 upperRight = new Vector2(
            Mathf.Max(_selectionStartPosition.x, selectionEndPosition.x),
            Mathf.Max(_selectionStartPosition.y, selectionEndPosition.y));

        return new Rect(
            lowerLeft.x,
            lowerLeft.y,
            upperRight.x - lowerLeft.x,
            upperRight.y - lowerLeft.y
        );
    }

    private NativeArray<float3> GenerateMovePositionArray(float3 targetPosition, int count)
    {
        NativeArray<float3> positionArray = new NativeArray<float3>(count, Allocator.Temp);
        if (count == 0)
        {
            return positionArray;
        }

        positionArray[0] = targetPosition;
        if (count == 1)
        {
            return positionArray;
        }

        int ring = 0;
        int positionIndex = 1;
        while (positionIndex < count)
        {
            int ringPositionCount = 3 + ring * 4;

            for (int i = 0; i < ringPositionCount && positionIndex < count; i++)
            {
                float angle = i * math.PI2 / ringPositionCount;
                float radius = _ringSize * (ring + 1);
                // float3 positionOffset = new float3(
                //     math.cos(angle) * radius,
                //     0f,
                //     math.sin(angle) * radius
                // );
                // positionArray[positionIndex] = targetPosition + positionOffset;

                float3 ringVector = math.rotate(quaternion.RotateY(angle), new float3(radius, 0f, 0f));
                positionArray[positionIndex] = targetPosition + ringVector;
                positionIndex++;
            }
            ring++;
        }

        return positionArray;
    }

    private void Log(string message, UnityEngine.Object context = null)
    {
        if (_isLog)
            Debug.Log(message, context);
    }
}