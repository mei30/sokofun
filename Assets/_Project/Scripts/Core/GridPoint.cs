using System;

namespace Sokoban.Core
{
    /// <summary>A Unity-independent integer coordinate on the Sokoban grid.</summary>
    public readonly struct GridPoint : IEquatable<GridPoint>
    {
        /// <summary>Gets the horizontal grid coordinate.</summary>
        public int X { get; }
        /// <summary>Gets the vertical grid coordinate.</summary>
        public int Y { get; }

        /// <summary>Creates a coordinate from integer grid positions.</summary>
        public GridPoint(int x, int y)
        {
            X = x;
            Y = y;
        }

        /// <summary>Adds a grid offset to a coordinate.</summary>
        public static GridPoint operator +(GridPoint point, GridPoint offset) => new GridPoint(point.X + offset.X, point.Y + offset.Y);
        /// <summary>Returns whether two grid coordinates are equal.</summary>
        public static bool operator ==(GridPoint left, GridPoint right) => left.Equals(right);
        /// <summary>Returns whether two grid coordinates differ.</summary>
        public static bool operator !=(GridPoint left, GridPoint right) => !left.Equals(right);
        /// <summary>Returns whether this coordinate equals another coordinate.</summary>
        public bool Equals(GridPoint other) => X == other.X && Y == other.Y;
        /// <summary>Returns whether this coordinate equals the supplied object.</summary>
        public override bool Equals(object obj) => obj is GridPoint other && Equals(other);
        /// <summary>Returns a hash code for this coordinate.</summary>
        public override int GetHashCode() => HashCode.Combine(X, Y);
        /// <summary>Returns the coordinate in readable tuple form.</summary>
        public override string ToString() => $"({X}, {Y})";
    }
}
