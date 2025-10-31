using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace GridBasedSnakeGame
{
    public class FoodManager : MonoBehaviour,IFoodManager
    {
        public Food foodPrefab;

        private IGridManager grid;
        
        private List<Food> foods = new();

        private void OnEnable()
        {
            InstanceHandler.Register<IFoodManager>(this);
        }

        private void Start()
        {
            if (!InstanceHandler.TryGet(out IGridManager grid))
                return;
            this.grid = grid;
            StartCoroutine(SpawnFoodWithDelay(2f));
        }

        private void OnDisable()
        {
            InstanceHandler.Unregister<IFoodManager>();
        }

        IEnumerator SpawnFoodWithDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            SpawnFood();
        }
        public void SpawnFood()
        {
            if (grid == null)
            {
                Debug.Log("GridManager not found. Cannot spawn food.");
            }

            if (grid.Grid == null)
            {
                Debug.Log("GridManager Grid not found. Cannot spawn food.");
            }
            int numRows = grid.Grid.GetLength(0);
            int numCols = grid.Grid.GetLength(1);
            int randomRow = Random.Range(0, numRows);
            int randomCol = Random.Range(0, numCols);
            GridCell spawnCell = grid.GetPointAt(randomRow, randomCol);
            Food food = Instantiate(foodPrefab, spawnCell.transform);
            food.transform.localPosition = Vector3.zero;
            spawnCell.UpdateCellOccupancy(true);
            spawnCell.UpdateCellItem(food);
            foods.Add(food);
            Debug.Log($"Food spawned at Row: {randomRow}, Col: {randomCol}");
        }

        public void DespawnFood(Food food)
        {
            if (foods.Contains(food))
            {
                foods.Remove(food);
                Destroy(food.gameObject);
                Debug.Log("Food despawned.");
            }
            else
            {
                Debug.Log("Food not found in the list. Cannot despawn.");
            }
        }
    }
}