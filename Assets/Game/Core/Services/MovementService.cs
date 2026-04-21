using System;
using Game.Core.Models;
using UnityEngine;

namespace Game.Core.Services
{
    public class MovementService
    {
        public Action<Unit, Vector3> OnMoveRequested;

        public void Move(Unit unit, Vector3 position)
        {
            OnMoveRequested?.Invoke(unit, position);
        }
    }
}
