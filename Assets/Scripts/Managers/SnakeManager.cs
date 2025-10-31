using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GridBasedSnakeGame
{
    public class SnakeManager : MonoBehaviour,ISnakeManager
    {
        [SerializeField] private SnakeBody snakeBodyPrefab;
        [SerializeField] private int initialSize = 3;
        [SerializeField] private List<SnakeBody> snakeBodyParts;
        [SerializeField] private InputActionReference moveAction;
        private Vector2 moveDirection = Vector2.right;
        IGridManager grid;

        private void OnEnable()
        {
            InstanceHandler.Register<ISnakeManager>(this);
            moveAction.action.performed += OnMove;
        }

        bool canSnakeMove = true;
    
        private void Start()
        {
            if (!InstanceHandler.TryGet(out IGridManager grid))
                return;
            this.grid = grid;
            StartCoroutine(StartSpawnSnake());

        }
        
        private void OnDisable()
        {
            InstanceHandler.Unregister<ISnakeManager>();
            moveAction.action.performed -= OnMove;
        }
        IEnumerator StartSpawnSnake()
        {
            yield return new WaitForSeconds(1);
            int numRows = grid.Grid.GetLength(0);
            int numCols = grid.Grid.GetLength(1);

            int startRow = numRows / 2;
            int startCol = numCols / 2;

            GridCell startPoint = grid.GetPointAt(startRow, startCol);
            snakeBodyParts = new List<SnakeBody>();
            SnakeBody head = Instantiate(snakeBodyPrefab, grid.Grid[startRow, startCol].transform);
            head.UpdateCurrentCell(startPoint);
            snakeBodyParts.Add(head);
            for (int i = 0; i < initialSize; i++)
            {
                GridCell cell = grid.GetPointAt(startRow - (i + 1), startCol);
                SnakeBody newBodyPart = Instantiate(snakeBodyPrefab, cell.transform);
                snakeBodyParts[snakeBodyParts.Count - 1].SetConnectedBody(newBodyPart);
                newBodyPart.UpdateCurrentCell(cell);
                snakeBodyParts.Add(newBodyPart);
            }

            yield return new WaitForSeconds(2);
            StartCoroutine(MoveSnake());
        }
        
        private void OnMove(InputAction.CallbackContext obj)
        {
            moveDirection = obj.ReadValue<Vector2>();
        }

        private IEnumerator MoveSnake()
        {
            while (canSnakeMove)
            {
                yield return new WaitForSeconds(0.25f);
                int numRows = grid.Grid.GetLength(0);
                int numCols = grid.Grid.GetLength(1);

                GridCell headCurrentCell = snakeBodyParts[0].CurrentCell;
                int newRow = (int)(headCurrentCell.row + moveDirection.x) % numRows;
                int newCol = (int)(headCurrentCell.col + moveDirection.y) % numCols;

                GridCell newHeadCell = grid.GetPointAt(newRow, newCol);
                snakeBodyParts[0].UpdateCurrentCell(newHeadCell);

            }
        }

        public void Grow()
        {
            GridCell cell = grid.GetPointAt(
                (int)snakeBodyParts[snakeBodyParts.Count - 1].CurrentCell.row+1,
                (int)snakeBodyParts[snakeBodyParts.Count - 1].CurrentCell.col);
            SnakeBody newBodyPart = Instantiate(snakeBodyPrefab, cell.transform);
            snakeBodyParts[snakeBodyParts.Count - 1].SetConnectedBody(newBodyPart);
            newBodyPart.UpdateCurrentCell(cell);
            snakeBodyParts.Add(newBodyPart);
        }
    }
}