using UnityEngine;
using UnityEngine.UI;

namespace GridBasedSnakeGame
{
    public class GridCell : MonoBehaviour
    {
        public int row, col;
        public ICellItem CellItem { get; private set; }
        [SerializeField] private Image cellImage;
        public bool IsOccupied { get; private set; }

        public void Initialize(int row, int col)
        {
            this.row = row;
            this.col = col;
        }

        [field: SerializeField] public RectTransform CellTransform { get; private set; }

        public void UpdateCellColor(Color newColor)
        {
            cellImage.color = newColor;
        }
        
        public void UpdateCellItem(ICellItem newItem)
        {
            CellItem = newItem;
        }

        public void UpdateCellOccupancy(bool isOccupied)
        {
            IsOccupied = isOccupied;
        }
    }
}