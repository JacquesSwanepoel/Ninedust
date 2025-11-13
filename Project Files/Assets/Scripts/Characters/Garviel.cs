using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Player
{
    public class Garviel : MonoBehaviour
    {
		private PlayerMovement playerMovement;
		private NewInputData inputData;
		private AnimationManager animationManager;

		public Vector4 AttackInput;

		public string currentTask;

		public Color inactiveColor;
		public Color collisionOpenColor;
		public Color collidingColor;

		[Header("Standing Light")]

		[Header("FrameData")]

		public int sLightStartup;
		public int sLightActive;
		public int sLightHitRecovery;
		public int sLightWhiffRecovery;

		[Header("Stats")]

		public int sLightDamage;
		public int sLightStun;
		public Vector2 sLightKnockback;

		private GameObject Attacks;

		public Transform standLightHitboxPos;
		public Vector2 standLightHitboxSize;

		[Header("Press Manager")]

		[SerializeField] private bool pressedLight;
		[SerializeField] private bool pressedHeavy;
		[SerializeField] private bool pressedSpecial;
		[SerializeField] private bool pressedCancel;

		[SerializeField] private bool pressedUp;
		[SerializeField] private bool pressedDown;
		[SerializeField] private bool pressedLeft;
		[SerializeField] private bool pressedRight;

		[SerializeField] private bool hitEnemy = false;

		[Header("Colliders")]

		public bool openStandLightState;
		public bool showLightHitbox;

		const float singleFrame = 0.0166666666666666f;

		private Task CurrentTask;

		private Transform enemyPlayer;
		public LayerMask enemyHitboxLayer;

		public static int layermaskToLayer(LayerMask layerMask)
		{
			int layerNumber = 0;
			int layer = layerMask.value;
			while (layer > 0)
			{
				layer = layer >> 1;
				layerNumber++;
			}
			return layerNumber - 1;
		}

		private void Start()
		{
			CheckForHitboxes();

			playerMovement = gameObject.GetComponent<PlayerMovement>() ?? null;
			animationManager = gameObject.GetComponent<AnimationManager>();

			enemyPlayer = gameObject.layer == LayerMask.NameToLayer("Player1") ? GameObject.FindGameObjectWithTag("Player02").transform.GetChild(0) : GameObject.FindGameObjectWithTag("Player01").transform.GetChild(0);
			enemyHitboxLayer = gameObject.layer == LayerMask.NameToLayer("Player1") ? LayerMask.GetMask("Player2Col") : LayerMask.GetMask("Player1Col");

			if (playerMovement == null) { return; }

			inputData = playerMovement.inputData;
		}

		private void CheckForHitboxes()
		{
			for (int i = 0; i < transform.childCount; i++)
			{
				if (transform.GetChild(i).name == "Attacks")
				{
					Attacks = transform.GetChild(i).gameObject;
				}
			}

			if (Attacks == null) { return; }

			for (int i = 0; i < Attacks.transform.childCount; i++)
			{
				if (Attacks.transform.GetChild(i).name == "StandingLightPosition")
				{
					standLightHitboxPos = Attacks.transform.GetChild(i);
				}
			}
		}

		private void Update()
		{
			InputManager();
		}

		private void FixedUpdate()
		{
			AttackManager();
		}

		private void InputManager()
		{
			if (inputData == null) { return; }

			float[] AttackArray = new float[4];

			AttackArray = inputData.Attack;

			AttackInput = inputData.AttackInput;
		}

		private void AttackManager()
		{
			if (animationManager == null && playerMovement == null) { return; }

			StandingLight();
			StandingHeavy();
		}

		private void HitEnemy(Vector2 knockbackForce, int knockbackDirection, float damage, float stun)
		{
			Rigidbody2D enemyPlayerRigidbody = enemyPlayer.GetComponent<Rigidbody2D>();

			enemyPlayerRigidbody.MovePosition((Vector2)enemyPlayer.position + new Vector2(knockbackForce.x * knockbackDirection, knockbackForce.y));

			//Damage

			//stun
		}

		private void StandingLight()
		{
			_s_l_state = openStandLightState ? standLightColliderState.Open : standLightColliderState.Closed;

			if (_s_l_state == standLightColliderState.Closed || standLightHitboxPos == null) { return; }

			Collider2D[] colliders = Physics2D.OverlapBoxAll(standLightHitboxPos.position, standLightHitboxSize, enemyHitboxLayer);

			if (colliders.Length > 0)
			{
				print(colliders[0].name);

				_s_l_state = standLightColliderState.Colliding;
			}
			else
			{
				_s_l_state = standLightColliderState.Open;
			}

			if (AttackInput.x == 1f && !pressedLight && playerMovement.canMove && !playerMovement.isCrouching)
			{
				animationManager.ChangeAnimatorState(animationManager.Light);
			}
			else if (AttackInput.x == 0f && pressedLight && playerMovement.canMove)
			{
				pressedLight = false;
			}
		}

		public enum standLightColliderState
		{
			Closed,

			Open,

			Colliding
		}

		private standLightColliderState _s_l_state;

		private void StandingHeavy()
		{
			if (AttackInput.y == 1f && !pressedHeavy && playerMovement.canMove && !playerMovement.isCrouching)
			{


				pressedHeavy = true;
			}
			else if (AttackInput.y == 0f && pressedHeavy)
			{
				pressedHeavy = false;
			}
		}

		private void OnDrawGizmos()
		{
			if (showLightHitbox)
			{
				s_l_checkGizmoColor();

				if (standLightHitboxPos == null) { return; }

				Gizmos.matrix = Matrix4x4.TRS(standLightHitboxPos.position, standLightHitboxPos.rotation, standLightHitboxPos.localScale);

				Gizmos.DrawWireCube(Vector3.zero, new Vector3(standLightHitboxSize.x * 2, standLightHitboxSize.y * 2, 1));
			}
		}

		private void s_l_checkGizmoColor()
		{
			switch (_s_l_state)
			{
				case standLightColliderState.Closed:

					Gizmos.color = inactiveColor;

					break;

				case standLightColliderState.Open:

					Gizmos.color = collisionOpenColor;

					break;

				case standLightColliderState.Colliding:

					Gizmos.color = collidingColor;

					break;
			}
		}
	}
}
