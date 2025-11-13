using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
	[CreateAssetMenu]

	public class InputData : ScriptableObject
	{
		public InputAction InputLeft;

		public InputAction InputRight;

		public InputAction InputUp;

		public InputAction InputDown;

		private void Awake()
		{
			InputLeft.Enable();
			InputRight.Enable();
			InputUp.Enable();
			InputDown.Enable();
		}

		private void OnEnable()
		{
			InputLeft.Enable();
			InputRight.Enable();
			InputUp.Enable();
			InputDown.Enable();
		}

		private void OnDisable()
		{
			InputLeft.Disable();
			InputRight.Disable();
			InputUp.Disable();
			InputDown.Disable();
		}
	}
}