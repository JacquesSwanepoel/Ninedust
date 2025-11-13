using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Player {
	public class CameraManager : MonoBehaviour
	{
		private Camera _camera;

		[SerializeField] private float boundryBoxSize;
		[SerializeField] private float maxCameraHeight;
		[SerializeField] private float deadzoneDistanceFromWalls;
		[SerializeField] private float camLerpSpeed;
		[SerializeField] private float verticalCameraOffset;

		private Transform _player1Transform;
		private Transform _player2Transform;

		private Transform _player1Parent;
		private Transform _player2Parent;

		private Transform _groundTransform;

		private Transform _wall1Transform;
		private Transform _wall2Transform;

		private Vector3 _virtualCameraPos;

		private void Awake()
		{
			_camera = Camera.main;

			_player1Parent = GameObject.FindGameObjectWithTag("Player01").transform;
			_player2Parent = GameObject.FindGameObjectWithTag("Player02").transform;

			_groundTransform = GameObject.FindGameObjectWithTag("Ground").transform;
		}

		private void Start()
		{
			CheckForPlayers();//Temp
			CheckForWalls();//Temp
		}

		private void OnValidate()
		{
			CheckForPlayers();//Temp
			CheckForWalls();//Temp
		}

		public void CheckForPlayers()
		{
			if (_player1Parent == null || _player2Parent == null) { return; }

			_player1Transform = _player1Parent.GetChild(0);
			_player2Transform = _player2Parent.GetChild(0);
		}

		private void CheckForWalls()
		{
			_wall1Transform = GameObject.FindGameObjectWithTag("Wall01").transform;
			_wall2Transform = GameObject.FindGameObjectWithTag("Wall02").transform;
		}

		private void Update()
		{
			BoundryChecker();
		}

		private void LateUpdate()
		{
			CameraPosLerp();
		}

		internal Vector3 wall1EdgePos
		{
			get
			{
				if (_wall1Transform != null && _wall1Collider != null)
				{
					return _wall1Transform.position + Vector3.right * _wall1Collider.size.x / 2f * _wall1Transform.localScale.x;
				}
				else
				{
					return Vector3.zero;
				}
			}
		}//for PlayerMovement
		internal Vector3 wall2EdgePos
		{
			get
			{
				if (_wall2Transform != null && _wall2Collider != null)
				{
					return _wall2Transform.position + -Vector3.right * _wall2Collider.size.x / 2f * _wall2Transform.localScale.x;
				}
				else
				{
					return Vector3.zero;
				}
			}
		}//for PlayerMovement


		private BoxCollider2D _wall1Collider
		{
			get
			{
				if (_wall1Transform != null)
				{
					return _wall1Transform.GetComponent<BoxCollider2D>();
				}
				else
				{
					return null;
				}
			}
		}
		private BoxCollider2D _wall2Collider
		{
			get
			{
				if (_wall2Transform != null)
				{
					return _wall2Transform.GetComponent<BoxCollider2D>();
				}
				else
				{
					return null;
				}
			}
		}
		private Vector3 _wall1DeadzonePos
		{
			get
			{
				if (_wall1Transform != null && _wall1Collider != null)
				{
					return _wall1Transform.position + Vector3.right * _wall1Collider.size.x / 2f * _wall1Transform.localScale.x + Vector3.right * deadzoneDistanceFromWalls;
				}
				else
				{
					return Vector3.zero;
				}
			}
		}
		private Vector3 _wall2DeadzonePos
		{
			get
			{
				if (_wall2Transform != null && _wall2Collider != null)
				{
					return _wall2Transform.position + -Vector3.right * _wall2Collider.size.x / 2f * _wall2Transform.localScale.x + -Vector3.right * deadzoneDistanceFromWalls;
				}
				else
				{
					return Vector3.zero;
				}
			}
		}


		private void CameraPosLerp()
		{
			float _camXLerp = Mathf.Lerp(_camera.transform.position.x, Mathf.Clamp(_virtualCameraPos.x, _wall1DeadzonePos.x, _wall2DeadzonePos.x), Time.deltaTime * camLerpSpeed);
			float _camYLerp = Mathf.Lerp(_camera.transform.position.y, Mathf.Clamp(_virtualCameraPos.y, _groundSurfacePosition.y, _groundSurfacePosition.y + maxCameraHeight) + verticalCameraOffset, Time.deltaTime * camLerpSpeed);

			_camera.transform.position = new Vector3(_camXLerp, _camYLerp, _camera.transform.position.z);
		}


		private BoxCollider2D _groundObjectCollider
		{
			get
			{
				if (_groundTransform != null)
				{
					return _groundTransform.GetComponent<BoxCollider2D>();
				}
				else
				{
					return null;
				}
			}
		}
		private Vector3 _groundSurfacePosition
		{
			get
			{
				if (_groundTransform != null && _groundObjectCollider != null)
				{
					Vector3 _surfacePosition = _groundTransform.position + new Vector3(0f, _groundObjectCollider.size.y / 2f * _groundTransform.localScale.y, 0f);

					return _surfacePosition;
				}
				else
				{
					return Vector3.zero;
				}
			}
		}


		private Vector3 _playerPositionDiffernece
		{
			get
			{
				if (_player1Transform != null && _player2Transform != null)
				{
					return _player1Transform.position - _player2Transform.position;
				}
				else
				{
					return Vector3.zero;
				}
			}
		}
		private Vector3 _playerCenterPos
		{
			get
			{
				if (_player1Transform != null && _player2Transform != null)
				{
					return (_player1Transform.position + _player2Transform.position) / 2f;
				}
				else
				{
					return Vector3.zero;
				}
			}
		}


		private float _furthestPlayerOnXAxisAndVirtualCameraPosDifference
		{
			get
			{
				if (_furthestPlayerOnXAxis != null)
				{
					return Mathf.Abs(_virtualCameraPos.x - _furthestPlayerOnXAxis.position.x);
				}
				else
				{
					return 0f;
				}
			}
		}
		private Transform _furthestPlayerOnXAxis
		{
			get
			{
				if (_player1Transform != null && _player2Transform != null)
				{
					if (Mathf.Abs(_player1Transform.position.x - _virtualCameraPos.x) > Mathf.Abs(_player2Transform.position.x - _virtualCameraPos.x))//if player1 is further
					{
						return _player1Transform;
					}
					else
					{
						return _player2Transform;
					}
				}
				else
				{
					return null;
				}
			}
		}
		private Rigidbody2D _furthestPlayerOnXAxisRigidbody2D
		{
			get
			{
				if (_furthestPlayerOnXAxis != null)
				{
					return _furthestPlayerOnXAxis.GetComponent<Rigidbody2D>();
				}
				else
				{
					return null;
				}
			}
		}
		private PlayerMovement _furthestPlayerOnXAxisPlayerMovement
		{
			get
			{
				if (_furthestPlayerOnXAxis != null)
				{
					return _furthestPlayerOnXAxis.GetComponent<PlayerMovement>();
				}
				else
				{
					return null;
				}
			}
		}


		private float _insideBoundryCameraMoveSpeed
		{
			get
			{
				if (_furthestPlayerOnXAxis != null && _furthestPlayerOnXAxisRigidbody2D != null && _furthestPlayerOnXAxisPlayerMovement != null)
				{
					float _defaultSpeed = _furthestPlayerOnXAxisPlayerMovement._jumpForce / 2f;

					float _moveSpeed = _furthestPlayerOnXAxisRigidbody2D.linearVelocity.magnitude > _defaultSpeed ? _furthestPlayerOnXAxisRigidbody2D.linearVelocity.magnitude : _defaultSpeed;

					return _moveSpeed;
				}
				else
				{
					return 0f;
				}
			}
		}


		private void BoundryChecker()
		{
			if (Mathf.Abs(_playerPositionDiffernece.x) < boundryBoxSize)
			{
				InsideBoundry();
			}
			else
			{
				OutsideBoundry();
			}
		}

		private void InsideBoundry()
		{
			if (_furthestPlayerOnXAxis == null) { return; }

			if (_furthestPlayerOnXAxisAndVirtualCameraPosDifference > boundryBoxSize / 2f)// boundrysize / 2 + *small Value* if fails------ if inside boundry and moving it
			{
				Vector3 _currentVirtualCameraPos = _virtualCameraPos;
				Vector3 _newVirtualCameraPos = new Vector3(_furthestPlayerOnXAxis.position.x, _virtualCameraPos.y, _virtualCameraPos.z);

				_virtualCameraPos = Vector3.MoveTowards(_currentVirtualCameraPos, _newVirtualCameraPos, Time.deltaTime * _insideBoundryCameraMoveSpeed);
				_virtualCameraPos = new Vector3(_virtualCameraPos.x, _playerCenterPos.y, _virtualCameraPos.z);
			}
			else//if inside boundry but not moving
			{
				_virtualCameraPos = new Vector3(_virtualCameraPos.x, _playerCenterPos.y, _virtualCameraPos.z);
			}
		}

		private void OutsideBoundry()
		{
			_virtualCameraPos = _playerCenterPos;
		}

		private void OnDrawGizmos()
		{
			Gizmos.color = Color.red;

			{	//Virtual Cam Pos & Boundry Box Display
				Gizmos.DrawSphere(_virtualCameraPos + Vector3.up * verticalCameraOffset, 0.4f);
				Gizmos.DrawWireCube(_virtualCameraPos, new Vector3(boundryBoxSize, boundryBoxSize * 100f, 0.1f));
			}

			Gizmos.color = Color.green;

			{	//GroundCollider Surface Indicator
				Gizmos.DrawSphere(new Vector3(_playerCenterPos.x, _groundSurfacePosition.y, 0f), 0.4f);
			}

			{	//MaxHeight Camera Can Go Indicator
				if (_groundObjectCollider != null)
				{
					Gizmos.DrawSphere(new Vector3(_virtualCameraPos.x, _groundSurfacePosition.y + maxCameraHeight + verticalCameraOffset, 0f), 0.4f);
				}
			}

			Gizmos.color = Color.cyan;

			{	//LeftWall Deadzone Indicator
				if (_wall1Transform != null && _wall1Collider != null)
				{
					Gizmos.DrawSphere(new Vector3(_wall1DeadzonePos.x, _playerCenterPos.y, _wall1DeadzonePos.z), 0.4f);
				}
			}

			{	//RightWall Deadzone Indicator
				if (_wall2Transform != null && _wall2Collider != null)
				{
					Gizmos.DrawSphere(new Vector3(_wall2DeadzonePos.x, _playerCenterPos.y, _wall2DeadzonePos.z), 0.4f);
				}
			}
		}
	}
}