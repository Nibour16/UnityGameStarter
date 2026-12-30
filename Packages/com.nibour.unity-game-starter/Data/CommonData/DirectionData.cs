using System;
using UnityEngine;

namespace UnityGameStarter.CommonData
{
    public enum Direction 
    {
        Front,       Back,         
        Left,        Right,        Up,            Down,
        FrontLeft,   FrontRight,   FrontUp,       FrontDown,
        BackLeft,    BackRight,    BackUp,        BackDown,
        UpLeft,      UpRight,      DownLeft,      DownRight,
        FrontUpLeft, FrontUpRight, FrontDownLeft, FrontDownRight,
        BackUpLeft,  BackUpRight,  BackDownLeft,  BackDownRight
    }
    
    public enum Direction2D
    {
        Down,     Left,      Right,  Up, 
        DownLeft, DownRight, UpLeft, UpRight
    }

    public static class DirectionConverter 
    {
        private static readonly Direction2D[] _directions2D =
        {
            Direction2D.Down,     Direction2D.Left,      Direction2D.Right,  Direction2D.Up,
            Direction2D.DownLeft, Direction2D.DownRight, Direction2D.UpLeft, Direction2D.UpRight
        };

        private static readonly Direction[] _directions3D =
        {
            Direction.Front,       Direction.Back,         
            Direction.Left,        Direction.Right,        Direction.Up,            Direction.Down,
            Direction.FrontLeft,   Direction.FrontRight,   Direction.FrontUp,       Direction.FrontDown,
            Direction.BackLeft,    Direction.BackRight,    Direction.BackUp,        Direction.BackDown,
            Direction.UpLeft,      Direction.UpRight,      Direction.DownLeft,      Direction.DownRight,
            Direction.FrontUpLeft, Direction.FrontUpRight, Direction.FrontDownLeft, Direction.FrontDownRight,
            Direction.BackUpLeft,  Direction.BackUpRight,  Direction.BackDownLeft,  Direction.BackDownRight
        };

        #region Enum Conversion
        public static Direction EnumTo3D(this Direction2D direction) => direction switch
        {
            Direction2D.Up => Direction.Up,
            Direction2D.Down => Direction.Down,
            Direction2D.Left => Direction.Left,
            Direction2D.Right => Direction.Right,

            Direction2D.UpLeft => Direction.UpLeft,
            Direction2D.UpRight => Direction.UpRight,
            Direction2D.DownLeft => Direction.DownLeft,
            Direction2D.DownRight => Direction.DownRight,

            _ => throw new ArgumentOutOfRangeException(nameof(direction))
        };

        public static Direction2D EnumTo2D(this Direction direction)
        {
            Vector3 vector = direction.EnumToVector3D();
            Vector2 projected = new(vector.x, vector.y);
            return projected.VectorToEnum2D();
        }
        #endregion

        #region Vector To Enum
        public static Direction2D VectorToEnum2D(this Vector2 direction)
        {
            if (!direction.TryVectorToEnum2D(out var result))
                throw new ArgumentException("Direction cannot be zero or invalid.", nameof(direction));

            return result;
        }

        public static Direction VectorToEnum3D(this Vector3 direction)
        {
            if (!direction.TryVectorToEnum3D(out var result))
                throw new ArgumentException("Direction cannot be zero or invalid.", nameof(direction));

            return result;
        }

        public static bool TryVectorToEnum2D(this Vector2 direction, out Direction2D result)
        {
            result = default;

            if (!IsValid(direction.x) || !IsValid(direction.y)) return false;

            if (direction.sqrMagnitude <= float.Epsilon) return false;

            direction.Normalize();

            float maxDot = float.NegativeInfinity;

            foreach (var candidate in _directions2D)
            {
                float dot = Vector2.Dot(direction, candidate.EnumToVector2D());

                if (dot > maxDot)
                {
                    maxDot = dot;
                    result = candidate;
                }
            }

            return true;
        }

        public static bool TryVectorToEnum3D(this Vector3 direction, out Direction result)
        {
            result = default;

            if (!IsValid(direction.x) || !IsValid(direction.y) || !IsValid(direction.z)) return false;

            if (direction.sqrMagnitude <= float.Epsilon) return false;

            direction.Normalize();

            float maxDot = float.NegativeInfinity;

            foreach (var candidate in _directions3D)
            {
                float dot = Vector3.Dot(direction, candidate.EnumToVector3D());

                if (dot > maxDot)
                {
                    maxDot = dot;
                    result = candidate;
                }
            }

            return true;
        }
        #endregion

        #region Enum To Vector
        public static Vector2 EnumToVector2D(this Direction2D direction)
        {
            Vector2 result = direction switch
            {
                Direction2D.Down => Vector2.down,
                Direction2D.Left => Vector2.left,
                Direction2D.Right => Vector2.right,
                Direction2D.Up => Vector2.up,

                Direction2D.DownLeft => new Vector2(-1, -1),
                Direction2D.DownRight => new Vector2(1, -1),
                Direction2D.UpLeft => new Vector2(-1, 1),
                Direction2D.UpRight => new Vector2(1, 1),

                _ => throw new ArgumentOutOfRangeException(nameof(direction))
            };

            return result.normalized;
        }

        public static Vector3 EnumToVector3D(this Direction direction)
        {
            Vector3 result = direction switch
            {
                Direction.Front => Vector3.forward,
                Direction.Back => Vector3.back,
                Direction.Left => Vector3.left,
                Direction.Right => Vector3.right,
                Direction.Up => Vector3.up,
                Direction.Down => Vector3.down,

                Direction.FrontLeft => new Vector3(-1, 0, 1),
                Direction.FrontRight => new Vector3(1, 0, 1),
                Direction.FrontUp => new Vector3(0, 1, 1),
                Direction.FrontDown => new Vector3(0, -1, 1),

                Direction.BackLeft => new Vector3(-1, 0, -1),
                Direction.BackRight => new Vector3(1, 0, -1),
                Direction.BackUp => new Vector3(0, 1, -1),
                Direction.BackDown => new Vector3(0, -1, -1),

                Direction.UpLeft => new Vector3(-1, 1, 0),
                Direction.UpRight => new Vector3(1, 1, 0),
                Direction.DownLeft => new Vector3(-1, -1, 0),
                Direction.DownRight => new Vector3(1, -1, 0),

                Direction.FrontUpLeft => new Vector3(-1, 1, 1),
                Direction.FrontUpRight => new Vector3(1, 1, 1),
                Direction.FrontDownLeft => new Vector3(-1, -1, 1),
                Direction.FrontDownRight => new Vector3(1, -1, 1),

                Direction.BackUpLeft => new Vector3(-1, 1, -1),
                Direction.BackUpRight => new Vector3(1, 1, -1),
                Direction.BackDownLeft => new Vector3(-1, -1, -1),
                Direction.BackDownRight => new Vector3(1, -1, -1),

                _ => throw new ArgumentOutOfRangeException(nameof(direction))
            };

            return result.normalized;
        }

        #endregion

        private static bool IsValid(float value) => float.IsNaN(value) && !float.IsInfinity(value);
    }
}