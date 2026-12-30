using System.Collections.Generic;
using UnityEngine;
using UnityGameStarter.CommonData;
using UnityGameStarter.Gameplay.GridSystem;

namespace UnityGameStarter.Gameplay.CharacterMovement 
{
    [System.Obsolete("GridBasedMovement is obselete, use GridBasedMovement2D instead")]
    public class GridBasedMovement : GridBasedMovement2D
    {
        public GridBasedMovement(GameObject owner, SnappableGridManager manager, 
            string[] blockLayers, Direction2D initialFaceDirection = Direction2D.Down)
            : base(owner, manager, blockLayers, initialFaceDirection)
        { }
    }

    /// <summary>
    /// A module for movement handling in an actual grid, communicated with <see cref="SnappableGridManager"/>
    /// </summary>
    public class GridBasedMovement2D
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
        private Vector2 _direction = Vector2.zero;
        private Vector2 _velocity = Vector2.zero;
        private bool _isMoving = false;
        private Vector2 _movingTarget = Vector2.zero;
        private bool _initiallySnapped = false;
        #endregion

        #region Transform
        public string CurrentLayer => _currentLayer;
        public Vector3Int CurrentGridID => _currentGridID;
        public Vector3Int CurrentCoord => _currentCoord;
        #endregion

        #region Movement Properties
        public Vector2 Velocity
        {
            get
            {
                if (_isMoving) return _velocity;

                return Vector2.zero;
            }
            private set => _velocity = value;
        }

        public Direction2D FaceDirection 
        {
            get => FaceDirectionVector.VectorToEnum2D();
            private set => FaceDirectionVector = value.EnumToVector2D();
        }

        public Vector2 FaceDirectionVector
        {
            get
            {
                var direction = GetDirectionByInput(Velocity);
                
                if (direction != Vector2.zero)
                    _direction = direction;

                return _direction;
            }
            private set => _direction = value;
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

        public GridBasedMovement2D(GameObject owner, SnappableGridManager manager, 
            string[] blockLayers, Direction2D initialFaceDirection = Direction2D.Down) 
        {
            _owner = owner;
            FaceDirection = initialFaceDirection;

            SetToGrid(manager, blockLayers);
        }

        public void SetToGrid(SnappableGridManager manager, string[] blockLayers) 
        {
            _gridManager = manager;
            _blockLayers = blockLayers ?? System.Array.Empty<string>();
        }

        [System.Obsolete("Move with parameter maxDistanceDelta is obselete, " +
            "please separate the delta time and the speed as two parameters")]
        public void Move(Vector2 input, float maxDistanceDelta, bool isPaused = false,
            bool releaseCurrentCellOnMovingStart = false)
        {
            Move(input, maxDistanceDelta / Time.deltaTime, Time.deltaTime, 
                isPaused, releaseCurrentCellOnMovingStart);
        }

        public void Move(Vector2 input, float speed, float deltaTime,
            bool isPaused = false, bool releaseCurrentCellOnMovingStart = false)
        {
            Move(input, speed, deltaTime, false, isPaused, releaseCurrentCellOnMovingStart);
        }

        public void Move(Vector2 input, float speed, float deltaTime, 
            bool keepDirectionIfCantMoveToTarget, bool isPaused = false, 
            bool releaseCurrentCellOnMovingStart = false)
        {
            if (!IsValidGrid() || !_initiallySnapped) return;

            if (!_isMoving)
            {
                var direction = GetDirectionByInput(input);

                if (direction == Vector2.zero) return;

                if (!keepDirectionIfCantMoveToTarget)
                    FaceDirectionVector = direction;

                _movingTarget = (Vector2)_owner.transform.position + direction * GridManager.Source.CellSize;

                if (!CanMoveToTarget(_movingTarget, out var entities))
                {
                    _isMoving = false;
                    HitEntities(entities);
                    return;
                }

                if (releaseCurrentCellOnMovingStart)
                    ReleaseCurrentCell();

                _isMoving = true;
            }

            if (isPaused) return;

            Vector2 previousPosition = _owner.transform.position;

            _owner.transform.position = Vector2.MoveTowards(
                _owner.transform.position, _movingTarget, speed * deltaTime);

            Velocity = ((Vector2)_owner.transform.position - previousPosition) / deltaTime;

            if (Vector2.Distance(_owner.transform.position, _movingTarget) < 0.01f)
            {
                if (!releaseCurrentCellOnMovingStart)
                    ReleaseCurrentCell();

                SnapOwner();
                _isMoving = false;
            }
        }

        private Vector2 GetDirectionByInput(Vector2 input) 
        {
            if (input.x > 0) return Vector2.right;
            else if (input.x < 0) return Vector2.left;
            else if (input.y > 0) return Vector2.up;
            else if (input.y < 0) return Vector2.down;
            else return Vector2.zero;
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

        public void SnapOwner()
        {
            if (!IsValidGrid()) return;
            
            GridManager.TrySnapToGrid(_owner, _currentLayer, out _, out _);
        }

        public void OnSnapped(string snappedLayer, Vector3Int gridID, Vector3Int coord)
        {
            _initiallySnapped = true;

            _currentLayer = snappedLayer;
            _currentGridID = gridID;
            _currentCoord = coord;
        }

        [System.Obsolete("Get direction is obselete, use property FaceDirection instead")]
        public Vector2 GetDirection(Vector2 input) => FaceDirectionVector;

        public void ReleaseCurrentCell(GameObject deadEntity = null)
        {
            var grid = CurrentGrid;

            if (grid == null) return;

            if (deadEntity)
                grid.GridData[_currentGridID.x, _currentGridID.y, _currentGridID.z].PassableEntities.Add(deadEntity);

            grid.GridData[_currentGridID.x, _currentGridID.y, _currentGridID.z].BlockEntities.Remove(_owner);
        }

        public bool IsValidGrid() 
        {
            var manager = GridManager;

            return manager != null && manager.Source != null && manager.Source.IsGridGenerated;
        }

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
    }
}