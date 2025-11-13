using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
	public class ColorManager : MonoBehaviour
	{
		private SpriteRenderer player1Spriterenderer, player2Spriterenderer;

		[SerializeField] private Material[] materials = new Material[0];

		[Header("Player")]

		public bool player1CustomColor;
		public bool player2CustomColor;

		public Color customPlayer1Color, customPlayer2Color;
		private Color easyPlayer2Color;

		[Range(0f, 99.9f)] public float Value;

		[Header("Game")]

		public Color uniTopColor;
		public Color uniBottomColor;

		[Header("Rainbow")]

		public bool topColorRainbow = false;
		public bool bottomColorRainbow = false;

		[Range(0f, 1f)] public float rainbowSpeed;

		private void Start()
		{
			GameObject player1Sprite = GameObject.FindGameObjectWithTag("Player1Sprite");
			GameObject player2Sprite = GameObject.FindGameObjectWithTag("Player2Sprite");

			if (player1Sprite == null || player2Sprite == null) { return; }

			player1Spriterenderer = player1Sprite.GetComponent<SpriteRenderer>();
			player2Spriterenderer = player2Sprite.GetComponent<SpriteRenderer>();
		}

		private void Update()
		{
			MaterialManager();

			PlayerMaterialManger();

			Rainbow();
		}

		private void PlayerMaterialManger()
		{
			if (player1Spriterenderer == null || player2Spriterenderer == null) { return; }



			if (player1CustomColor)
			{
				player1Spriterenderer.color = customPlayer1Color;
			}
			else
			{
				player1Spriterenderer.color = Color.white;
			}
			if (player2CustomColor)
			{
				player2Spriterenderer.color = customPlayer2Color;
			}
			else
			{
				Color.RGBToHSV(uniBottomColor, out float uniBottomHue, out float uniBottomSaturation, out float uniBottomValue);

				float easyPlayer2Saturation = uniBottomSaturation + Value / 100f;
				float easyPlayer2Value = 1f - Value / 100f;

				Mathf.Clamp01(easyPlayer2Saturation);
				Mathf.Clamp01(easyPlayer2Value);

				if (uniBottomSaturation == 0f)
				{
					easyPlayer2Color = Color.HSVToRGB(0, 0, easyPlayer2Value);
				}
				else
				{
					easyPlayer2Color = Color.HSVToRGB(uniBottomHue, easyPlayer2Saturation, uniBottomValue);
				}

				player2Spriterenderer.color = easyPlayer2Color;
			}
		}


		private void MaterialManager()
		{
			foreach (Material material in materials)
			{
				material.SetColor("TopColor", uniTopColor);
				material.SetColor("BottomColor", uniBottomColor);
			}

			Camera cam = Camera.main;
			if (cam == null) { return; }
			cam.backgroundColor = uniBottomColor;
		}

		private void OnValidate()
		{
			EditorPlayerMaterialManager();
			EditorMaterialManager();
		}

		private void EditorPlayerMaterialManager()
		{

		}

		private void EditorMaterialManager()
		{
			foreach (Material material in materials)
			{
				material.SetColor("TopColor", uniTopColor);
				material.SetColor("BottomColor", uniBottomColor);
			}

			Camera cam = Camera.main;
			if (cam == null) { return; }
			cam.backgroundColor = uniBottomColor;
		}

		private float x = 0f;
		private float y = 0.5f;

		private float sin;

		private void Rainbow()
		{
			if (topColorRainbow)
			{
				x += Time.deltaTime * rainbowSpeed;
				if (x >= 1f)
				{
					x = 0f;
				}

				uniTopColor = Color.HSVToRGB(x, 1, 0.75f);
			}
			if (bottomColorRainbow)
			{
				sin = (Mathf.Sin((Time.time) * rainbowSpeed) + 5) / 6f;

				y += Time.deltaTime * rainbowSpeed * 1.3f;
				if (y >= 1f)
				{
					y = 0f;
				}

				uniBottomColor = Color.HSVToRGB(1 - y, 1, sin);
			}
		}
	}
}
