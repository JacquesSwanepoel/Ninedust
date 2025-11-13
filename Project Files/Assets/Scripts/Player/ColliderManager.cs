using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Player
{
	public class ColliderManager : MonoBehaviour
	{
		private PlayerMovement _playerMovement;

		private Transform Collider;

		public bool VisualColliders;

		[Header("")]

		public Vector2 CollidersPosition;
		public Vector2 ColliderSize;
		[Range(0f, 1f)] public float crouchHeight;

		[Header("")]

		public Vector2 JumpColliderPositionOffset;
		public Vector2 JumpColliderSizeOffset;

		private float balance = 1f;
		private Vector2 jumpPositionOffset = Vector2.zero;
		private Vector2 jumpSizeOffset = Vector2.zero;
		private bool hasCollider;

		private void Start()
		{
			_playerMovement = gameObject.GetComponent<PlayerMovement>();

			for (int i = 0; i < gameObject.transform.childCount; i++)
			{
				if (gameObject.transform.GetChild(i).name == "Collider")
				{
					Collider = gameObject.transform.GetChild(i);

					break;
				}
				else
				{
					Collider = null;
				}
			}
		}

		private void Update()
		{
			if (Collider == null) { return; }

			float balanceInverse = 1f - balance;

			ColliderSize = new Vector2(Mathf.Clamp(ColliderSize.x, Mathf.Epsilon, Mathf.Infinity), Mathf.Clamp(ColliderSize.y, Mathf.Epsilon, Mathf.Infinity));//Clamp

			Collider.localPosition = new Vector3(CollidersPosition.x + jumpPositionOffset.x * transform.localScale.x, CollidersPosition.y + (-ColliderSize.y * balanceInverse / 2f) + jumpPositionOffset.y * transform.localScale.y, 0f);
			Collider.localScale = new Vector3(ColliderSize.x + jumpSizeOffset.x * transform.localScale.x, ColliderSize.y * balance + jumpSizeOffset.y * transform.localScale.y, 0f);

			if (_playerMovement == null) { return; }

			if (_playerMovement.isCrouching)
			{
				balance = crouchHeight;
			}
            else 
            {
				balance = 1f;
            }

			if (_playerMovement.isGrounded)
            {
				jumpPositionOffset = Vector2.zero;
				jumpSizeOffset = Vector2.zero;
            }
            else
            {
				jumpPositionOffset = JumpColliderPositionOffset;
				jumpSizeOffset = JumpColliderSizeOffset;
            }
		}

		private void OnDrawGizmos()
		{
			Gizmos.color = Color.red;

			float balanceInverse = 1f - balance;

			Vector3 standColliderPosition = new Vector3(transform.position.x + CollidersPosition.x * transform.localScale.x, transform.position.y + CollidersPosition.y * transform.localScale.y + (-ColliderSize.y * transform.localScale.y * balanceInverse / 2f), 0f);
			Vector3 standColliderSize = new Vector3(ColliderSize.x * transform.localScale.x, ColliderSize.y * transform.localScale.y, 0f);

			Gizmos.DrawWireCube(standColliderPosition, standColliderSize);

			float crouchHeightInverse = 1f - crouchHeight;

			Vector3 crouchColliderPosition = new Vector3(standColliderPosition.x, transform.position.y + CollidersPosition.y * transform.localScale.y + (-ColliderSize.y * transform.localScale.y * crouchHeightInverse / 2f), 0f);
			Vector3 crouchColliderSize = new Vector3(ColliderSize.x * transform.localScale.x, ColliderSize.y * transform.localScale.y * crouchHeight, 0f);

			Gizmos.DrawWireCube(crouchColliderPosition, crouchColliderSize);

			Vector3 colliderBottom = new Vector3(standColliderPosition.x, standColliderPosition.y + (-ColliderSize.y * transform.localScale.y * balance / 2f), 0f);

			Gizmos.DrawSphere(colliderBottom, 0.07f);

			Vector3 colliderTop = new Vector3(standColliderPosition.x, standColliderPosition.y + (ColliderSize.y * transform.localScale.y * balance / 2f), 0f);

			Gizmos.DrawSphere(colliderTop, 0.07f);

			Gizmos.color = Color.green;

			Vector3 crouchColliderTop = new Vector3(crouchColliderPosition.x, crouchColliderPosition.y + (ColliderSize.y * crouchHeight / 2f) * transform.localScale.x, 0f);

			Gizmos.DrawSphere(crouchColliderTop, 0.035f);

			Gizmos.color = Color.blue;

			Vector3 jumpColliderPosition = new Vector3(standColliderPosition.x + JumpColliderPositionOffset.x, standColliderPosition.y + JumpColliderPositionOffset.y, 0f);
			Vector3 jumpColliderSize = new Vector3(standColliderSize.x + JumpColliderSizeOffset.x, standColliderSize.y + JumpColliderSizeOffset.y);

			Gizmos.DrawWireCube(jumpColliderPosition, jumpColliderSize);

			Vector3 jumpColliderTop = new Vector3(jumpColliderPosition.x, jumpColliderPosition.y + jumpColliderSize.y / 2f, 0f);
			Vector3 jumpColliderBottom = new Vector3(jumpColliderPosition.x, jumpColliderPosition.y - jumpColliderSize.y / 2f, 0f);

			Gizmos.DrawSphere(jumpColliderTop, 0.05f);
			Gizmos.DrawSphere(jumpColliderBottom, 0.05f);

			if (Collider == null) { return; }

			Collider.TryGetComponent<SpriteRenderer>(out SpriteRenderer hasSpriteRenderer);

			if (!hasSpriteRenderer) { return; }

			Collider.gameObject.GetComponent<SpriteRenderer>().enabled = VisualColliders;
		}

        private void OnValidate()
        {
			if (gameObject.transform.childCount <= 0f) { return; }

			if (!hasCollider)
			{
				EditorGetCollider();

				return;
			}

			float balanceInverse = 1f - balance;

			Vector3 standColliderPosition = new Vector3(CollidersPosition.x, CollidersPosition.y + (-ColliderSize.y * balanceInverse / 2f), 0f);
			Vector3 standColliderSize = new Vector3(ColliderSize.x, ColliderSize.y * balance, 0f);

			if (Collider == null) { return; }

			Collider.localPosition = standColliderPosition;
			Collider.localScale = standColliderSize;
		}

		private void EditorGetCollider()
		{
			for (int i = 0; i < gameObject.transform.childCount; i++)
			{
				if (gameObject.transform.GetChild(i).name == "Collider")
				{
					Collider = gameObject.transform.GetChild(i);

					hasCollider = true;

					break;
				}
				else
				{
					hasCollider = false;
				}
			}
		}
    }
}
