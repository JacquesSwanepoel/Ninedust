using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    public class TestUni : MonoBehaviour
    {
        [SerializeField] private UniInputData uniInput;

        [SerializeField] private Vector2 debug;

        private float[] debuggest = new float[4] { 0, 0, 0, 0 };

        [SerializeField] private Vector4 debug2;

        private void Update()
        {
            if (uniInput == null) { return; }

            debug = uniInput.Input;

            debuggest = uniInput.Attack;

            debug2 = uniInput.UniAttackInput;
        }
    }
}