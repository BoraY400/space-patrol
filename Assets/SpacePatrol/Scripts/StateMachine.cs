using System;
using System.Collections.Generic;
using UnityEngine;

namespace SpacePatrol
{
    public enum GameState { Menu, Briefing, WaitingForNext, EscortEnter, Inspection, ApprovedExit, AlienCaptured, NextShift, GameOver }

    public class StateMachine<T> where T : struct, Enum
    {
        readonly Dictionary<T, HashSet<T>> routes = new Dictionary<T, HashSet<T>>();

        public T Current { get; private set; }
        public event Action<T, T> Changed;

        public StateMachine(T first) => Current = first;

        public StateMachine<T> Allow(T from, params T[] to)
        {
            routes[from] = new HashSet<T>(to);
            return this;
        }

        public bool CanGo(T next) => routes.TryGetValue(Current, out var open) && open.Contains(next);

        public bool Go(T next)
        {
            if (!CanGo(next))
            {
                Debug.LogWarning($"Geçersiz durum geçişi: {Current} -> {next}");
                return false;
            }
            T last = Current;
            Current = next;
            Changed?.Invoke(last, next);
            return true;
        }
    }
}
