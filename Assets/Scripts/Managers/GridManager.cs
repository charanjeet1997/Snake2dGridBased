using System;
using UnityEngine;
using UnityEngine.UI;

namespace GridBasedSnakeGame
{
    public class GridManager : MonoBehaviour,IGridManager
    {
        public GridCell[,] Grid => grid;
        private GridCell[,] grid;
        
        [SerializeField] private Image gridBG;
        [SerializeField] GridCell gridCellPrefab;

        private void OnEnable()
        {
            InstanceHandler.Register<IGridManager>(this);
        }

        private void Start()
        {
            float gridBGWidth = gridBG.rectTransform.rect.width;
            float gridBGHeight = gridBG.rectTransform.rect.height;
            float cellWidth = gridCellPrefab.CellTransform.rect.width;
            float cellHeight = gridCellPrefab.CellTransform.rect.height;

            int rows = (int)(gridBGWidth / cellWidth);
            int cols = (int)(gridBGHeight / cellHeight);
            
            grid = new GridCell[rows, cols];
            Debug.Log($"Grid Bg width {gridBGWidth} Grid Cell width {cellWidth} Grid Cell height {cellHeight}");
            float gridStartX = (gridBGWidth / 2) - (cellWidth / 2);
            float gridStartY = gridBGHeight / 2 - cellHeight / 2;
            
            Debug.Log($"Grid Start X {gridStartX} Grid Start Y {gridStartY}");

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    GridCell cell = Instantiate(gridCellPrefab,gridBG.rectTransform);
                    cell.transform.localScale = new Vector3(1, 1, 1);
                    float x = (-gridStartX) + (row * cellWidth);
                    float y = (-gridStartY) + (col * cellHeight);
                    cell.CellTransform.anchoredPosition = new Vector2(x, y);
                    cell.Initialize(row, col);
                    grid[row, col] = cell;
                }
            }
            
        }

        private void OnDisable()
        {
            InstanceHandler.Unregister<GridManager>();
        }

        public GridCell GetPointAt(int row, int col)
        {
            return grid[row, col];
        }
    }
}