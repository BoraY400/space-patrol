using System;
using UnityEngine;

namespace SpacePatrol
{
    public class LifeSystem : MonoBehaviour
    {
        [SerializeField, Min(1)] int startLives = 3;
        [SerializeField, Min(1)] int maxLives = 5;
        [SerializeField, Min(0)] int livesPerShift = 1;

        public event Action<int, int> Changed;

        public int Lives { get; private set; }
        public int MaxLives => maxLives;
        public bool Dead => Lives <= 0;

        public void Restore() => Set(Mathf.Min(startLives, maxLives));
        public void Lose() => Set(Lives - 1);

        public int RewardShift()
        {
            int before = Lives;
            Set(Lives + livesPerShift);
            return Lives - before;
        }

        void Set(int value)
        {
            Lives = Mathf.Clamp(value, 0, maxLives);
            Changed?.Invoke(Lives, maxLives);
        }
    }
}
