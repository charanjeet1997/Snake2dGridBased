using UnityEngine;

namespace GridBasedSnakeGame
{
    public class SnakeBody : MonoBehaviour,ISnakeBody
    {
        [SerializeField] private SnakeBody connectedBody;
        [SerializeField] private GridCell currentCell;
        [SerializeField] private GridCell previousCell;
        [SerializeField] private RectTransform rectTransform;
        [SerializeField] private float row, col;

        public float Row => row;

        public float Col => col;

        public GridCell CurrentCell => currentCell;

        public void SetConnectedBody(SnakeBody body)
        {
            connectedBody = body;
        }

        public void UpdateCurrentCell(GridCell newCell)
        {
            if (currentCell != null)
            {
                currentCell.UpdateCellOccupancy(false);
                currentCell.UpdateCellItem(null);
                previousCell = currentCell;
            }
            if (newCell.IsOccupied)
            {
                if (newCell.CellItem is IFoodItem foodItem)
                {
                    if (!InstanceHandler.TryGet(out IFoodManager foodManager))
                        return;
                    foodManager.DespawnFood((Food)foodItem);
                    newCell.UpdateCellOccupancy(false);
                    CoroutineExtension.Execute(this, () =>
                    {
                        foodManager.SpawnFood();
                    },0.5f);
                    
                    if(!InstanceHandler.TryGet(out ISnakeManager snakeManager))
                        return;
                    snakeManager.Grow();
                }
                
                if(newCell.CellItem is ISnakeBody snakeBody)
                {
                    Debug.Log("Game Over");
                }
            }

            currentCell = newCell;
            currentCell.UpdateCellOccupancy(true);
            newCell.UpdateCellItem(this);
            rectTransform.SetParent(currentCell.CellTransform);
            rectTransform.localPosition = Vector3.zero;
            if (connectedBody != null)
            {
                connectedBody.UpdateCurrentCell(previousCell);
            }
        }
    }
}