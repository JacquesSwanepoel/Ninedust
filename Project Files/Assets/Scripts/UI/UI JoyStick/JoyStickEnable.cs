using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Player
{
    public class JoyStickEnable : MonoBehaviour
    {
        [SerializeField] private NewInputData inputData;
		private Vector4 attack;

		private void Update()
		{
			if (inputData == null) { return; }

			attack.x = inputData.Attack[0];
			attack.y = inputData.Attack[1];
			attack.z = inputData.Attack[2];
			attack.w = inputData.Attack[3];

			if (attack.x == 1 && attack.y == 1 && attack.z == 1 && attack.w == 1)
			{
				transform.GetChild(0).gameObject.SetActive(true);
				transform.GetChild(1).gameObject.SetActive(true);
			}
		}
	}
}