using UnityEngine;

namespace GridBasedSnakeGame
{
    public interface IGridManager
    {
        public GridCell[,] Grid { get; }
        GridCell GetPointAt(int row, int col);
    }
}