using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Player
{
	public class AnimationManager : MonoBehaviour
	{
		private Animator animator;
		private string currentState;

		internal string Idle = "Idle";
		internal string Walk = "Walk";
		internal string CrouchIdle = "Crouch Idle";
		internal string CrouchWalk = "Crouch Walk";
		internal string Jump = "Jump";

		internal string Light = "Light Attack";

		private void Start()
		{
			animator = gameObject.GetComponentInChildren<Animator>();
		}

		public void ChangeAnimatorState(string newState)
		{
			if (animator == null) { return; }

			if (currentState == newState) { return; }

			animator.Play(newState);

			currentState = newState;
		}
	}
}