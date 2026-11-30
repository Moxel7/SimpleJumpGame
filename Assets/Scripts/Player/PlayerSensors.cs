using System;
using UnityEngine;

namespace Player
{
    
    public class PlayerSensors : MonoBehaviour
    {
         [SerializeField] private LayerMask _layers;
        private int _count;
         
        public bool isTouching => _count > 0;  
        // Start is called once before the first execution of Update after the MonoBehaviour is created


        private void OnTriggerEnter2D(Collider2D other)
        {
            if (IsInMask(other)) _count++;
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if(IsInMask(other)) _count = Math.Max(0, _count - 1);
            
        }
        
        private bool IsInMask(Collider2D other) => (_layers.value & (1 << other.gameObject.layer)) > 0;

        private void OnDisable() => _count = 0;
        
    }
}
