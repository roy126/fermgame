using System;
using UnityEngine;

namespace FermGame.Presentation
{
    public sealed class Interactable : MonoBehaviour
    {
        public Action Tap;

        public void Invoke()
        {
            Tap?.Invoke();
        }
    }
}
