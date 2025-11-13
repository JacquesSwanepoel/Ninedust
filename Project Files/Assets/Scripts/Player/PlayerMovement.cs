using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Player
{
	public class PlayerMovement : MonoBehaviour
	{
		private Transform playerTransform;
		private Rigidbody2D _rigidbody2D;
		private CapsuleCollider2D _capsuleCollider2D;
		private AnimationManager animationManager;

		public NewInputData inputData = null;

		public CameraManager cameraManager;

		private Transform EnemyPlayer;
		private Rigidbody2D _enemy_rigidbody2D;

		internal bool flipped = false;

		[Header("Controllers")]

		public bool useSingleKey = false;
		public bool useP1Key = true;
		public bool useP2Key = false;
		public bool useXPad1 = false;
		public bool useXPad2 = false;
		public bool usePS4Pad1 = false;
		public bool usePS4Pad2 = false;

		public bool dummy = false;

		private bool dummyLoopDisabler;

		private Vector2 _movementInput = Vector2.zero;
		private Vector2 raycastPosition;
		private float gravity;
		private float upwardJumpForce;
		private float forwardJumpForce;
		private bool jumped = true;
		private bool hittingGround;

		public float pushDirection;

		[Header("Debug Variables -- Don't Change")]

		[SerializeField] private Vector2 distanceBetweenPlayers;
		public int flippedDirection;
		public bool canMove = true;
		public bool isCrouching;
		public bool isGrounded = false;
		public bool backAgainstWall = false;

		[Header("Variables")]

		public float _moveSpeed = 5f;
		public float _crouchSpeed = 1.5f;
		public float _gravity = 1f;
		[Range(0f, 90f)] public float _jumpDirection = 45f;
		public float _jumpForce = 15f;
		public float _jumpDelay = 0.1f;
		public float _groundCheckDistance = 0.5f;
		public float _acceleration = 1f;


		private void Awake()
		{
			playerTransform = gameObject.GetComponent<Transform>();
			animationManager = gameObject.GetComponentInChildren<AnimationManager>();

			_rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
			_capsuleCollider2D = transform.GetComponent<CapsuleCollider2D>();
		}

		private void Update()
		{
			CheckForEnemyPlayer();//Temp

			InputDataManager();
			Input();

			FlipManager();
			JumpDirectionManager();

			PlayerCollisionManager();
		}

		private void LateUpdate()
		{
			CheckForEnemyRigidbody2D();//DO NOT KEEP TEMP ONLY
		}

		private void FixedUpdate()
		{
			Movement();
			Gravity();
			IsGrounded();
			JumpManager();
			CrouchCheck();
		}

		private void CheckForEnemyRigidbody2D()
		{
			if (EnemyPlayer != null)
			{
				_enemy_rigidbody2D = EnemyPlayer.GetComponent<Rigidbody2D>();
			}
		}

		public void CheckForEnemyPlayer()
		{
			GameObject player1Parent = GameObject.FindGameObjectWithTag("Player01");
			GameObject player2Parent = GameObject.FindGameObjectWithTag("Player02");

			if (player1Parent == null && player2Parent == null) { return; }

			EnemyPlayer = gameObject.layer == LayerMask.NameToLayer("Player1") ? player2Parent.transform.GetChild(0).transform : player1Parent.transform.GetChild(0).transform;
		}

        private void InputDataManager()
        {
			if (inputData == null) { return; }

			if (useSingleKey && !useP1Key && !useP2Key && !useXPad1 && !useXPad2 && !usePS4Pad1 && !usePS4Pad2 && EnemyPlayer != null &&
				useP2Key == false && EnemyPlayer.GetComponent<PlayerMovement>().useP2Key == false && useP1Key == false && EnemyPlayer.GetComponent<PlayerMovement>().useP1Key == false) //singleKey
				{
					inputData.singlekey = true;
					inputData.key1 = false;
					inputData.key2 = false;
					inputData.Xpad1 = false;
					inputData.Xpad2 = false;
					inputData.PS4Pad1 = false;
					inputData.PS4Pad2 = false;
				}
			
			else if (!useSingleKey && useP1Key && !useP2Key && !useXPad1 && !useXPad2 && !usePS4Pad1 && !usePS4Pad2) //key1
            {
				inputData.singlekey = false;
				inputData.key1 = true;
				inputData.key2 = false;
				inputData.Xpad1 = false;
				inputData.Xpad2 = false;
				inputData.PS4Pad1 = false;
				inputData.PS4Pad2 = false;
			}
			else if (!useSingleKey && !useP1Key && useP2Key && !useXPad1 && !useXPad2 && !usePS4Pad1 && !usePS4Pad2) //key2
            {
				inputData.singlekey = false;
				inputData.key1 = false;
				inputData.key2 = true;
				inputData.Xpad1 = false;
				inputData.Xpad2 = false;
				inputData.PS4Pad1 = false;
				inputData.PS4Pad2 = false;
			}
			else if (!useSingleKey && !useP1Key && !useP2Key && useXPad1 && !useXPad2 && !usePS4Pad1 && !usePS4Pad2) //Xpad1
            {
				inputData.singlekey = false;
				inputData.key1 = false;
				inputData.key2 = false;
				inputData.Xpad1 = true;
				inputData.Xpad2 = false;
				inputData.PS4Pad1 = false;
				inputData.PS4Pad2 = false;
			}
			else if (!useSingleKey && !useP1Key && !useP2Key && !useXPad1 && useXPad2 && !usePS4Pad1 && !usePS4Pad2) //Xpad2
            {
				inputData.singlekey = false;
				inputData.key1 = false;
				inputData.key2 = false;
				inputData.Xpad1 = false;
				inputData.Xpad2 = true;
				inputData.PS4Pad1 = false;
				inputData.PS4Pad2 = false;
			}
			else if (!useSingleKey && !useP1Key && !useP2Key && !useXPad1 && !useXPad2 && usePS4Pad1 && !usePS4Pad2) //PS4Pad1
            {
				inputData.singlekey = false;
				inputData.key1 = false;
				inputData.key2 = false;
				inputData.Xpad1 = false;
				inputData.Xpad2 = false;
				inputData.PS4Pad1 = true;
				inputData.PS4Pad2 = false;
			}
			else if (!useSingleKey && !useP1Key && !useP2Key && !useXPad1 && !useXPad2 && !usePS4Pad1 && usePS4Pad2) //Ps4Pad2
            {
				inputData.singlekey = false;
				inputData.key1 = false;
				inputData.key2 = false;
				inputData.Xpad1 = false;
				inputData.Xpad2 = false;
				inputData.PS4Pad1 = false;
				inputData.PS4Pad2 = true;
			}
            else
            {
				inputData.singlekey = false;
				inputData.key1 = false;
				inputData.key2 = false;
				inputData.Xpad1 = false;
				inputData.Xpad2 = false;
				inputData.PS4Pad1 = false;
				inputData.PS4Pad2 = false;
			}
			
			if (dummy && !dummyLoopDisabler)
            {
				useSingleKey = false;
				useP1Key = false;
				useP2Key = false;
				useXPad1 = false;
				useXPad2 = false;
				usePS4Pad1 = false;
				usePS4Pad2 = false;

				canMove = false;

				dummyLoopDisabler = true;
			}
			else if (!dummy && dummyLoopDisabler)
			{
				canMove = true;

				dummyLoopDisabler = false;
			}
        }

		private void Input()
		{
			if (inputData == null) { return; }

			_movementInput = inputData.MoveInput;
		}

		private void FlipManager()
		{
			flipped = _playerPositionDifference.x < 0f ? true : false;

			if (flipped)
			{
				flippedDirection = -1;

				transform.localScale = new Vector3(-1f, transform.localScale.y, transform.localScale.z);

				_movementInput = new Vector2(-_movementInput.x, _movementInput.y);
			}
			else
			{
				flippedDirection = 1;

				transform.localScale = new Vector3(1f, transform.localScale.y, transform.localScale.z);

				_movementInput = new Vector2(_movementInput.x, _movementInput.y);
			}
		}



		private void Movement()
		{
			Vector2 move = new Vector2(_movementInput.x, 0f);

			if (flipped) { move = new Vector2(-_movementInput.x, 0f); }

			if (!isGrounded || IsInvoking(nameof(VerticalJump)) || jumped || _rigidbody2D == null) { return; }


			if (_movementInput.x != 0f && _movementInput.y == 0f && canMove)	//Moving Forward And Backward
			{
				_rigidbody2D.MovePosition((Vector2)playerTransform.position + (move * _moveSpeed * Time.deltaTime));

				if (animationManager != null) {	animationManager.ChangeAnimatorState(animationManager.Walk); } //--
			}


			else if (_movementInput.x == 0f && _movementInput.y == -1f && canMove)	//Just Crouching
			{
				if (animationManager != null) { animationManager.ChangeAnimatorState(animationManager.CrouchIdle); } //--

				_rigidbody2D.linearVelocity = new Vector2(0f, _rigidbody2D.linearVelocity.y);
			}


			else if (_movementInput.x == 1f && _movementInput.y == -1f && canMove) //Crouching Forward
			{
				_rigidbody2D.MovePosition((Vector2)playerTransform.position + (move * _crouchSpeed * Time.deltaTime));

				if (animationManager != null) { animationManager.ChangeAnimatorState(animationManager.CrouchWalk); } //--
			}


			else if (_movementInput.x == -1f && _movementInput.y == -1f && canMove)	//Crouching Backward
			{
				if (animationManager != null) { animationManager.ChangeAnimatorState(animationManager.CrouchIdle); } //--

				_rigidbody2D.linearVelocity = new Vector2(0f, _rigidbody2D.linearVelocity.y);
			}


			else if (_movementInput.x == 0f && _movementInput.y == 0f && canMove)//Doing Nothing
			{
				_rigidbody2D.linearVelocity = new Vector2(0f, _rigidbody2D.linearVelocity.y);

				if (animationManager != null) { animationManager.ChangeAnimatorState(animationManager.Idle); } //--
			}


			else if (hittingGround)//Landing On Ground
			{
				if (animationManager != null) { animationManager.ChangeAnimatorState(animationManager.Idle); } //--
			}


			else if (dummy)
			{
				if (animationManager != null) { animationManager.ChangeAnimatorState(animationManager.Idle); } //--
			}
		}



		private void JumpManager()
		{
			if (_rigidbody2D == null) { return; }

			bool basicalyNotMoving = _rigidbody2D.linearVelocity.y < 0.01f && _rigidbody2D.linearVelocity.y > -0.01f;

			if (_movementInput.x == 0f && _movementInput.y == 1f && isGrounded && basicalyNotMoving && canMove)
			{
				if (IsInvoking(nameof(VerticalJump))) { return; }

				Invoke(nameof(VerticalJump), 0.1f);
			}
			else if (_movementInput.x == 1f && _movementInput.y == 1f && isGrounded && basicalyNotMoving && canMove)
			{
				CancelInvoke(nameof(VerticalJump));

				canMove = false;

				DiagonalJump(1f);
			}
			else if (_movementInput.x == -1f && _movementInput.y == 1f && isGrounded && basicalyNotMoving && canMove)
			{
				CancelInvoke(nameof(VerticalJump));

				canMove = false;

				DiagonalJump(-1f);
			}
			else if (isGrounded && basicalyNotMoving && jumped)
			{
				jumped = false;

				_rigidbody2D.linearVelocity = Vector2.zero;

				StartCoroutine(JumpDelay());
			}
		}

		private void VerticalJump()
		{
			_rigidbody2D.linearVelocity = Vector2.zero;

			_rigidbody2D.AddForce(Vector2.up * _jumpForce * upwardJumpForce * _rigidbody2D.mass, ForceMode2D.Impulse);

			jumped = true;

			canMove = false; //called after Invoke

			StartCoroutine(CollisionLayerToggle());

			if (animationManager != null) { animationManager.ChangeAnimatorState(animationManager.Jump); } //--
		}

		private void DiagonalJump(float direction)
		{
			_rigidbody2D.linearVelocity = Vector2.zero;

			_rigidbody2D.AddForce(new Vector2(flippedDirection * direction / 2f * forwardJumpForce, upwardJumpForce) * _jumpForce * _rigidbody2D.mass, ForceMode2D.Impulse);

			jumped = true;

			StartCoroutine(CollisionLayerToggle());

			if (animationManager != null) { animationManager.ChangeAnimatorState(animationManager.Jump); } //--
		}

		private IEnumerator JumpDelay()
		{
			canMove = false;

			hittingGround = true;

			yield return new WaitForSeconds(_jumpDelay);

			canMove = true;

			hittingGround = false;
		}

		private IEnumerator CollisionLayerToggle()
		{
			LayerMask _player1Layer = LayerMask.NameToLayer("Player1");
			LayerMask _player2Layer = LayerMask.NameToLayer("Player2");

			Physics2D.IgnoreLayerCollision(_player1Layer, _player2Layer, true);

			yield return new WaitForSeconds(0.2f);

			Physics2D.IgnoreLayerCollision(_player1Layer, _player2Layer, false);
		}

		private void JumpDirectionManager()
        {
			upwardJumpForce = _jumpDirection / 90f * 2f;
			forwardJumpForce = (1f - _jumpDirection / 90f) * 2f;
        }



		private Vector2 _playerPositionDifference
		{
			get
			{
				distanceBetweenPlayers = (Vector2)EnemyPlayer.position - (Vector2)transform.position;

				return (Vector2)EnemyPlayer.position - (Vector2)transform.position;
			}
		}

		private float _capsuleWidth
		{
			get
			{
				return _capsuleCollider2D.size.x - 0.1f;
			}
		}
		private float _capsuleHeight
		{
			get
			{
				return _capsuleCollider2D.size.y * 1.5f;
			}
		}
		private float _pushDistance
		{
			get
			{
				return _capsuleCollider2D.size.x + 0.1f;
			}
		}

		
		private Vector3 wall1EdgePos
		{
			get
			{
				if (cameraManager != null)
				{
					return cameraManager.wall1EdgePos;
				}
				else
				{
					return Vector3.zero;
				}
			}
		}
		private Vector3 wall2EdgePos
		{
			get
			{
				if (cameraManager != null)
				{
					return cameraManager.wall2EdgePos;
				}
				else
				{
					return Vector3.zero;
				}
			}
		}

		private bool _isInOpen
		{
			get
			{
				if (EnemyPlayer != null || _rigidbody2D != null)
				{
					return _playerPositionDifference.y > 0f && _playerPositionDifference.y < _capsuleHeight && distanceBetweenPlayers.x < _capsuleWidth && distanceBetweenPlayers.x > -_capsuleWidth && _rigidbody2D.linearVelocity.y >= 0f && !EnemyPlayer.GetComponent<PlayerMovement>().isGrounded && _distanceFromWall == 0 && EnemyPlayer.GetComponent<Rigidbody2D>().linearVelocity.y < _jumpForce / 3f;
				}
				else
				{
					return false;
				}
			}
		}		
		private bool _closeToWall
		{
			get
			{
				return distanceBetweenPlayers.y > 0f && distanceBetweenPlayers.y < _capsuleHeight && distanceBetweenPlayers.x < _capsuleWidth && distanceBetweenPlayers.x > -_capsuleWidth && _rigidbody2D.linearVelocity.y >= 0f && !EnemyPlayer.GetComponent<PlayerMovement>().isGrounded && _distanceFromWall == 1 && EnemyPlayer.GetComponent<Rigidbody2D>().linearVelocity.y < _jumpForce / 3f;
			}
		}
		private float _distanceFromWall
		{
			get
			{
				if (Mathf.Abs(Mathf.Abs(transform.position.x) - Mathf.Abs(wall2EdgePos.x)) > Mathf.Abs(Mathf.Abs(transform.position.x) - Mathf.Abs(wall1EdgePos.x)))
				{
					print("wall1");
					return Mathf.Abs(Mathf.Abs(transform.position.x) - Mathf.Abs(wall1EdgePos.x));
				}
				else
				{
					print("wall2");
					return Mathf.Abs(Mathf.Abs(transform.position.x) - Mathf.Abs(wall2EdgePos.x));
				}
			}
		}

		private void PlayerCollisionManager()
		{
			if (EnemyPlayer == null || _capsuleCollider2D == null || _rigidbody2D == null || _enemy_rigidbody2D == null) { return; }//_enemy_rigidbody2D TEMP

			float test = _distanceFromWall;
			print(test);

			pushDirection = -flippedDirection;
		
			if (_isInOpen)// In Open
			{
				if (_playerPositionDifference.x > -_capsuleWidth && _playerPositionDifference.x <= 0f)// Push left
				{
					transform.position = transform.position + new Vector3(_pushDistance + _playerPositionDifference.x, 0f, 0f);
				}
				else if (_playerPositionDifference.x < _capsuleWidth && _playerPositionDifference.x > 0f)// Push Right
				{
					transform.position = transform.position + new Vector3(-_pushDistance + _playerPositionDifference.x, 0f, 0f);
				}
			}
			else if (_closeToWall)// if against wall
			{
				if (_playerPositionDifference.x < _capsuleWidth && _playerPositionDifference.x > (_capsuleWidth/2f))
				{
					_rigidbody2D.MovePosition(transform.position + new Vector3(_pushDistance * pushDirection + _playerPositionDifference.x / 2f, 0f, 0f));

					_enemy_rigidbody2D.MovePosition(EnemyPlayer.transform.position + new Vector3(_pushDistance / 3f * -pushDirection, 0f, 0f));
				}
				else if (_playerPositionDifference.x < (_capsuleWidth / 2f))
				{
					transform.position = transform.position + new Vector3(_pushDistance * -pushDirection, 0f, 0f);
				}
			}		
		}



		private void Gravity()
		{
			if (_rigidbody2D == null) { return; }

			gravity = isGrounded ? _gravity : gravity += _acceleration / 3f * _rigidbody2D.mass;

			_rigidbody2D.AddForce(-playerTransform.up * gravity * 75f * Time.deltaTime * 10f);
		}

		private void IsGrounded()
		{
			raycastPosition = new Vector2(playerTransform.position.x, playerTransform.position.y);

			isGrounded = Physics2D.Raycast(raycastPosition, Vector2.down, _groundCheckDistance, 1 << LayerMask.NameToLayer("Ground"));
		}

		private void CrouchCheck()
        {
			if (!isGrounded || IsInvoking(nameof(VerticalJump)) || jumped || !canMove) { isCrouching = false; return; }
            
			isCrouching = _movementInput.y == -1f ? isCrouching = true : isCrouching = false;
		}


		private void OnDrawGizmos()
		{
			Gizmos.color = Color.magenta;

			Vector2 GizmoraycastPosition = new Vector2(transform.position.x, transform.position.y);
			Gizmos.DrawLine(GizmoraycastPosition, GizmoraycastPosition + Vector2.down * _groundCheckDistance);

			CapsuleCollider2D _gizmoCapsuleCollider2D = transform.GetComponent<CapsuleCollider2D>();

			if (_gizmoCapsuleCollider2D == null) { return; }

			Gizmos.DrawLine(GizmoraycastPosition, GizmoraycastPosition + Vector2.right * -flippedDirection * (_gizmoCapsuleCollider2D.size.x * 1.5f + 0.1f));

			Gizmos.DrawLine(transform.position + (Vector3)_gizmoCapsuleCollider2D.offset + Vector3.down * _gizmoCapsuleCollider2D.size.y / 2f + Vector3.right * _gizmoCapsuleCollider2D.size.x / 2f, transform.position + (Vector3)_gizmoCapsuleCollider2D.offset + Vector3.down * _gizmoCapsuleCollider2D.size.y / 2f + -Vector3.right * _gizmoCapsuleCollider2D.size.x / 2f);
		}

		private void OnValidate()
		{
			flippedDirection = (int)transform.localScale.x;
		}
	}
}