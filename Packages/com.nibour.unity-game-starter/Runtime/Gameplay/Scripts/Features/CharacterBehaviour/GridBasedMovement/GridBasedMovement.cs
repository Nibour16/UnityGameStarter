using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityGameStarter.CommonData;
using UnityGameStarter.Gameplay.GridSystem;

namespace UnityGameStarter.Gameplay.CharacterMovement
{
    /// <summary>
    /// A module for movement handling in an actual grid, communicated with <see cref="SnappableGridManager"/>
    /// </summary>
    public sealed class GridBasedMovement
    {
        private readonly GameObject _owner;

        #region Grid
        private SnappableGridManager _gridManager;

        private string _currentLayer = "Default";
        private string[] _blockLayers = { "Wall" };

        private Vector3Int _currentGridID = Vector3Int.zero;
        private Vector3Int _currentCoord = Vector3Int.zero;
        #endregion

        #region Movement
        private Vector3 _direction = Vector3.zero;
        private Vector3 _velocity = Vector3.zero;
        private bool _isMoving = false;
        private Vector3 _movingTarget = Vector3.zero;
        private bool _initiallySnapped = false;
        private Func<TaskResult> _pendingTeleport;
        #endregion

        #region Transform
        public string CurrentLayer => _currentLayer;
        public Vector3Int CurrentGridID => _currentGridID;
        public Vector3Int CurrentCoord => _currentCoord;
        #endregion

        #region Movement Properties
        public Vector3 Velocity
        {
            get => _isMoving? _velocity : Vector3.zero;
            private set => _velocity = value;
        }

        public Direction DiagonalFaceDirection3D
        {
            get => DiagonalFaceDirectionVector3D.VectorToEnum3D();
            private set => DiagonalFaceDirectionVector3D = value.EnumToVector3D();
        }

        public Direction FaceDirection3D
        {
            get => FaceDirectionVector3D.VectorToEnum3D();
            private set => FaceDirectionVector3D = value.EnumToVector3D();
        }

        public Direction2D DiagonalFaceDirection
        {
            get => DiagonalFaceDirectionVector.VectorToEnum2D();
            set => DiagonalFaceDirectionVector = value.EnumToVector2D();
        }

        public Direction2D FaceDirection
        {
            get => FaceDirectionVector.VectorToEnum2D();
            set => FaceDirectionVector = value.EnumToVector2D();
        }

        public Vector3 DiagonalFaceDirectionVector3D
        {
            get
            {
                var direction = GetDirectionByInput(Velocity);

                if (direction != Vector3.zero)
                    _direction = direction;

                return _direction;
            }
            private set => _direction = value;
        }

        public Vector2 DiagonalFaceDirectionVector
        {
            get => DiagonalFaceDirectionVector3D;
            private set => DiagonalFaceDirectionVector3D = value;
        }

        public Vector3 FaceDirectionVector3D
        {
            get => GetStraightDirection(DiagonalFaceDirectionVector3D);
            private set => DiagonalFaceDirectionVector3D = GetStraightDirection(value);
        }

        public Vector2 FaceDirectionVector
        {
            get => FaceDirectionVector3D;
            private set => FaceDirectionVector3D = value;
        }
        #endregion

        #region Grid Properties
        public SnappableGridManager GridManager => _gridManager;

        public GridSystem.Grid CurrentGrid
        {
            get
            {
                if (!IsValidGrid() || string.IsNullOrEmpty(_currentLayer))
                    return null;

                if (!GridManager.Source.TryGetGridByLayerName(_currentLayer, out var grid))
                    return null;

                return grid;
            }
        }

        public GridSystem.Grid[] BlockGrids
        {
            get
            {
                if (!IsValidGrid()) return null;

                List<GridSystem.Grid> grids = new();

                foreach (string layer in _blockLayers)
                {
                    if (string.IsNullOrWhiteSpace(layer)) continue;

                    if (!GridManager.Source.TryGetGridByLayerName(layer, out var grid))
                        continue;

                    grids.Add(grid);
                }

                return grids.ToArray();
            }
        }
        #endregion

        #region Entrance & Validation
        public GridBasedMovement(GameObject owner, SnappableGridManager manager,
            string[] blockLayers, Direction initialFaceDirection = Direction.Down)
        {
            _owner = owner;
            DiagonalFaceDirection3D = initialFaceDirection;
            SetToGrid(manager, blockLayers);
        }

        public void SetToGrid(SnappableGridManager manager, string[] blockLayers)
        {
            _gridManager = manager;
            _blockLayers = blockLayers?? Array.Empty<string>();
        }

        public bool IsValidGrid()
        {
            var manager = GridManager;
            return manager != null && manager.Source != null && manager.Source.IsGridGenerated;
        }
        #endregion

        #region Input to Direction

        [System.Obsolete("Get direction is obselete, use property FaceDirection/FaceDirection2D instead")]
        public Vector2 GetDirection(Vector2 input) => FaceDirectionVector;

        private Vector3 GetDirectionByInput(Vector3 input, bool allowDiagonal = false)
        {
            if (input == Vector3.zero) return Vector3.zero;

            var direction = new Vector3(input.x == 0? 0 : Mathf.Sign(input.x),
                input.y == 0? 0 : Mathf.Sign(input.y),
                input.z == 0? 0 : Mathf.Sign(input.z));

            return allowDiagonal? direction : GetStraightDirection(direction);
        }

        private Vector2 GetStraightDirection(Vector2 direction)
        {
            if (direction == Vector2.zero) return Vector2.zero;

            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
                return new(direction.x == 0? 0 : Mathf.Sign(direction.x), 0);

            return new(0, direction.y == 0? 0 : Mathf.Sign(direction.y));
        }

        private Vector3 GetStraightDirection(Vector3 direction)
        {
            if (direction == Vector3.zero) return Vector3.zero;

            Vector2 direction2D = GetStraightDirection(new Vector2(direction.x, direction.y));

            if (direction2D != Vector2.zero)
                return new(direction2D.x, direction2D.y, 0);

            return new(0, 0, direction.z == 0? 0 : Mathf.Sign(direction.z));
        }
        #endregion

        #region Movement
        [System.Obsolete("Move with parameter maxDistanceDelta is obselete, " +
            "please separate the delta time and the speed as two parameters")]
        public void Move(Vector2 input, float maxDistanceDelta, bool isPaused = false,
            bool releaseCurrentCellOnMovingStart = false)
        {
            Move(input, maxDistanceDelta / Time.deltaTime, Time.deltaTime,
                isPaused, releaseCurrentCellOnMovingStart);
        }

        public void Move(Vector3 input, float speed, float deltaTime,
            bool isPaused = false, bool releaseCurrentCellOnMovingStart = false)
        {
            Move(input, speed, deltaTime, out _, false, false, isPaused, releaseCurrentCellOnMovingStart);
        }

        public TaskResult Move(Vector3 input, float speed, float deltaTime, out TaskResult pendedTeleportationResult,
            bool keepDirectionIfCantMoveToTarget = false, bool allowDiagonal = false, 
            bool isPaused = false, bool releaseCurrentCellOnMovingStart = false, GameObject deadEntity = null)
        {
            pendedTeleportationResult = TaskResult.Inactive;

            if (!IsValidGrid() || !_initiallySnapped) return TaskResult.Fail;

            if (!_isMoving)
            {
                // Define Move Direction
                var direction = GetDirectionByInput(input, allowDiagonal);
                
                if (direction == Vector3.zero) return TaskResult.Fail;

                if (!keepDirectionIfCantMoveToTarget)
                    DiagonalFaceDirectionVector3D = direction;

                _movingTarget = _owner.transform.position + direction * GridManager.Source.CellSize;

                if (!CanMoveToTarget(_movingTarget, out var entities))
                {
                    _isMoving = false;
                    HitEntities(entities);
                    return TaskResult.Fail;
                }

                if (releaseCurrentCellOnMovingStart)
                    ReleaseCurrentCell(deadEntity);

                _isMoving = true;
            }

            if (isPaused) return TaskResult.InProgress;

            // Movement Progress
            Vector3 previousPosition = _owner.transform.position;

            _owner.transform.position = Vector3.MoveTowards(
                _owner.transform.position, _movingTarget, speed * deltaTime);

            Velocity = (_owner.transform.position - previousPosition) / deltaTime;

            // If movement is finished
            if (Vector3.Distance(_owner.transform.position, _movingTarget) < 0.01f)
            {
                if (!releaseCurrentCellOnMovingStart)
                    ReleaseCurrentCell(deadEntity);

                SnapOwner();
                _isMoving = false;

                // Finish pended teleportation task
                pendedTeleportationResult = ExecutePendingTeleport();
                return TaskResult.Success;
            }

            return TaskResult.InProgress;
        }
        
        private void HitEntities(HashSet<GameObject> entities)
        {
            foreach (var entity in entities)
            {
                foreach (var component in entity.GetComponents<IGridCollideEvent>())
                    component.OnHit(_owner);
            }

            foreach (var component in _owner.GetComponents<IGridCollideEvent>())
            {
                foreach (var entity in entities)
                    component.OnHit(entity);
            }
        }

        /// <summary>
        /// Whether if the target cell contains any block, true if can be passed through
        /// </summary>
        private bool CanMoveToTarget(Vector2 movePosition, out HashSet<GameObject> targetEntities)
        {
            var currentGrid = CurrentGrid;
            targetEntities = new HashSet<GameObject>();

            if (currentGrid == null) return false;

            Vector3Int targetCoord = currentGrid.WorldToLocalCell(movePosition);

            var currentLayerState = currentGrid.GridData[targetCoord.x, targetCoord.y, targetCoord.z].State;
            targetEntities = currentGrid.GridData[targetCoord.x, targetCoord.y, targetCoord.z].BlockEntities;

            if (currentLayerState == GridState.Passable)
            {
                foreach (var grid in BlockGrids)
                {
                    GridState blockLayerState = grid.GridData[targetCoord.x, targetCoord.y, targetCoord.z].State;

                    foreach (var entity in grid.GridData[targetCoord.x, targetCoord.y, targetCoord.z].BlockEntities)
                        targetEntities.Add(entity);

                    if (blockLayerState == GridState.Blocked)
                        return false;
                }

                return true;
            }

            return false;
        }
        #endregion

        #region Teleportation
        public TaskResult Teleport(Vector3 targetPosition, bool checkCanMove = false)
        {
            if (_isMoving) 
            {
                _pendingTeleport += () => PendingTeleport(targetPosition, checkCanMove);
                return TaskResult.InProgress;
            }

            return PendingTeleport(targetPosition, checkCanMove);
        }

        public TaskResult Teleport(Vector3Int targetCoord, bool checkCanMove = false)
        {
            var targetPosition = CurrentGrid.GetCellWorldPosition(targetCoord, out _);
            return Teleport(targetPosition, checkCanMove);
        }

        private TaskResult PendingTeleport(Vector3 targetPosition, bool checkCanMove = false) 
        {
            if (checkCanMove && !CanMoveToTarget(targetPosition, out _)) return TaskResult.Fail;

            ReleaseCurrentCell();

            _owner.transform.position = targetPosition;

            SnapOwner();
            return TaskResult.Success;
        }

        private TaskResult ExecutePendingTeleport()
        {
            var pendingTeleport = _pendingTeleport;
            _pendingTeleport = null;

            if (pendingTeleport == null) return TaskResult.Inactive;

            TaskResult result = TaskResult.Inactive;

            foreach (Func<TaskResult> action in pendingTeleport.GetInvocationList().Cast<Func<TaskResult>>())
                result = action.Invoke();

            return result;
        }
        #endregion

        #region Snapping
        public bool SnapOwner() => SnapOwner(out _, out _);

        public bool SnapOwner(out Vector3Int gridID, out Vector3Int coord)
        {
            gridID = default;
            coord = default;
            
            if (!IsValidGrid()) return false;

            return GridManager.TrySnapToGrid(_owner, _currentLayer, out gridID, out coord);
        }

        public void OnSnapped(string snappedLayer, Vector3Int gridID, Vector3Int coord)
        {
            _initiallySnapped = true;

            _currentLayer = snappedLayer;
            _currentGridID = gridID;
            _currentCoord = coord;
        }

        public void ReleaseCurrentCell(GameObject deadEntity = null)
        {
            var grid = CurrentGrid;

            if (grid == null) return;

            var cell = grid.GridData[_currentGridID.x, _currentGridID.y, _currentGridID.z];

            if (deadEntity)
                cell.PassableEntities.Add(deadEntity);

            cell.BlockEntities.Remove(_owner);
        }
        #endregion
    }
}