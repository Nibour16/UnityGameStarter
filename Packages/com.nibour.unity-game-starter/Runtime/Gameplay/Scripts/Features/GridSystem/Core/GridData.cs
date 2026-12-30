using System.Collections.Generic;
using UnityEngine;

namespace UnityGameStarter.Gameplay.GridSystem
{
    public enum GridOriginType  {  Center, LowerLeftCell, LowerLeftCorner }

    public enum CenterOriginMode { Intersection, CellCenter }

    public enum GridState { Passable, Blocked, Invalid }

    public readonly struct GridOriginData
    {
        public readonly Vector3 gridOrigin;
        public readonly Vector3Int gridOriginCoord;
        public readonly Vector3 worldOrigin;

        public GridOriginData(Vector3 gridOrigin, Vector3Int gridOriginCoord, Vector3 worldOrigin)
        {
            this.gridOrigin = gridOrigin;
            this.gridOriginCoord = gridOriginCoord;
            this.worldOrigin = worldOrigin;
        }
    }

    public struct GridElement
    {
        public readonly Vector3Int coordinate;
        public readonly Quaternion faceRotator;

        private readonly HashSet<GameObject> _passableEntities;
        private readonly HashSet<GameObject> _blockEntities;

        private readonly GridState _originalState;
        private GridState _state;
        public GridState State 
        {
            get 
            {
                if (BlockEntities.Count <= 0 && _state == GridState.Blocked)
                    _state = _originalState;
                else if (BlockEntities.Count > 0 && _state == GridState.Passable)
                    _state = GridState.Blocked;

                return _state;
            }
        }

        public readonly HashSet<GameObject> PassableEntities 
        {
            get 
            {
                _passableEntities.RemoveWhere(entity => entity == null);
                return _passableEntities;
            }
        }

        public readonly HashSet<GameObject> BlockEntities
        {
            get
            {
                _blockEntities.RemoveWhere(entity => entity == null);
                return _blockEntities;
            }
        }

        public GridElement(
            Vector3Int coordinate, Quaternion faceRotator, 
            GridState state = GridState.Passable, 
            GameObject[] passableEntities = null, GameObject[] blockEntities = null)
        {
            this.coordinate = coordinate;
            this.faceRotator = faceRotator;
            _state = state;
            _originalState = _state;

            _passableEntities = new HashSet<GameObject>(passableEntities ?? System.Array.Empty<GameObject>());
            _blockEntities = new HashSet<GameObject>(blockEntities ?? System.Array.Empty<GameObject>());
        }
    }

    public struct Layer 
    {
        public string name;
        public int id;
    }
}