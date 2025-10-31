using UnityEngine;

namespace GridBasedSnakeGame
{
    public interface IFoodManager
    {
        void SpawnFood();
        void DespawnFood(Food food);
    }
}