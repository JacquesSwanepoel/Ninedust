using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Player
{

    public class PlayerDirectionmanager : MonoBehaviour
    {
        private Camera _camera;

        private PlayerMovement playerMovement1;
        private PlayerMovement playerMovement2;

        private GameObject Player01;
        private GameObject Player02;

        private Transform _player1;
        private Transform _player2;

        public float distanceBetweenPlayers;

        public bool someoneIsntGrounded;

		private void Start()
		{
            PlayerManager();

            if (playerMovement1 == null || playerMovement2 == null) { return; }

            if (_player1.position.x - _player2.position.x > 0f)
            {
                playerMovement1.flipped = true;

                playerMovement2.flipped = false;
            }
            else if (_player1.position.x - _player2.position.x < 0f)
            {
                playerMovement1.flipped = false;

                playerMovement2.flipped = true;
            }
        }

		private void Update()
        {
            PlayerManager();
            PlayerFlipManager();
        }

        private void PlayerManager()
        {
            Player01 = GameObject.FindGameObjectWithTag("Player01") ?? null;
            Player02 = GameObject.FindGameObjectWithTag("Player02") ?? null;

            if (Player01 == null || Player02 == null) { return; }

            _player1 = Player01.transform.GetChild(0) ?? null;
            _player2 = Player02.transform.GetChild(0) ?? null;

            if (_player1 == null || _player2 == null) { return; }

            playerMovement1 = _player1.GetComponent<PlayerMovement>();
            playerMovement2 = _player2.GetComponent<PlayerMovement>();

            distanceBetweenPlayers = _player1.position.x - _player2.position.x;
        }

        private void PlayerFlipManager()
        {
            if (playerMovement1 == null || playerMovement2 == null) { return; }

            if (!playerMovement1.isGrounded || !playerMovement2.isGrounded)
            {
                someoneIsntGrounded = true;
            }
            else
            {
                someoneIsntGrounded = false;
            }

            if (_player1.position.x - _player2.position.x > 0f)
			{
                playerMovement1.flipped = true;

                playerMovement2.flipped = false;
            }
            else if (_player1.position.x - _player2.position.x < 0f)
			{
                playerMovement1.flipped = false;

                playerMovement2.flipped = true;
            }
        }

        private void SafePlace()
		{
            if (_player1.position.x - _player2.position.x > 0f && !someoneIsntGrounded)
            {
                playerMovement1.flipped = true;

                playerMovement2.flipped = false;
            }
            else if (_player1.position.x - _player2.position.x < 0f && !someoneIsntGrounded)
            {
                playerMovement1.flipped = false;

                playerMovement2.flipped = true;
            }
            else if (_player1.position.x - _player2.position.x > 0.2f)
            {
                playerMovement1.flipped = true;

                playerMovement2.flipped = false;
            }
            else if (_player1.position.x - _player2.position.x < -0.2f)
            {
                playerMovement1.flipped = false;

                playerMovement2.flipped = true;
            }
        }
    }
}
