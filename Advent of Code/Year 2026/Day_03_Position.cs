namespace Advent_of_Code.Year_2026_Day_03
{
    public struct Position(int x, int y)
    {
        public int X { get; set; } = x;

        public int Y { get; set; } = y;

        public static bool operator ==(Position left, Position right)
        {
            return left.X == right.X && left.Y == right.Y;
        }

        public static bool operator !=(Position left, Position right)
        {
            return !(left == right);
        }

        public readonly (int dx, int dy) Distance(Position other) => (other.X - this.X, other.Y - this.Y);
    }
}
