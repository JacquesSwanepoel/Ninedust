using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
	public class JoyStick : MonoBehaviour
	{
		private RectTransform _transform;
		[SerializeField]
		private UniInputData inputData = null;
		private Vector3 desiredLocation;
		private Vector3 position;

		public float size;

		private void Awake()
		{
			_transform = gameObject.GetComponent<RectTransform>();

			position = _transform.localPosition;
		}

		private void Update()
		{
			Vector2 input = inputData.Input;

			if (input.magnitude != 0f)//Is Pressing Buttons
			{
				desiredLocation = new Vector3(position.x + input.x * 20f, position.y + input.y * 20f, 0f);
			}
			else
			{
				desiredLocation = position;
			}

			_transform.localPosition = Vector3.Lerp(_transform.localPosition, desiredLocation, Time.deltaTime * 25f);
		}

		private void OnDrawGizmos()
		{
			Gizmos.color = Color.blue;

			Gizmos.DrawCube(transform.position, new Vector3(size, size, size));
		}
	}
}