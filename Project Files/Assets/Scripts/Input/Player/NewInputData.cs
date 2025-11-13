using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
	[CreateAssetMenu]

	public class NewInputData : ScriptableObject
    {
        public bool singlekey;
        public bool key1;
        public bool key2;
        public bool Xpad1;
        public bool Xpad2;
        public bool PS4Pad1;
        public bool PS4Pad2;

        private Vector2 normalKey;
        private Vector2 p1key;
        private Vector2 p2key;
        private Vector2 XpadInput1;
        private Vector2 XpadInput2;
        private Vector2 PS4padInput1;
        private Vector2 PS4padInput2;

        private float[] singleKeyAttack = new float[4];
        private float[] p1KeyAttack = new float[4];
        private float[] p2KeyAttack = new float[4];
        private float[] XpadInput1Attack = new float[4];
        private float[] XpadInput2Attack = new float[4];
        private float[] PS4padInput1Attack = new float[4];
        private float[] PS4padInput2Attack = new float[4];

        public Vector2 DirectionInput;
        public Vector4 AttackInput;

        public Vector2 MoveInput
        {
            get
			{
                if (InputSystem.GetDevice("Keyboard").enabled && singlekey)
                {
                    Keyboard normalKeyboard = (Keyboard)InputSystem.GetDevice("Keyboard");

                    float up = normalKeyboard.wKey.IsPressed() ? 1f : 0f;
                    float down = normalKeyboard.sKey.IsPressed() ? -1f : 0f;
                    float left = normalKeyboard.aKey.IsPressed() ? -1f : 0f;
                    float right = normalKeyboard.dKey.IsPressed() ? 1f : 0f;

                    normalKey = new Vector2(left + right, up + down);
                }
                if (InputSystem.GetDevice("Keyboard").enabled && key1)
                {
                    Keyboard normalKeyboard = (Keyboard)InputSystem.GetDevice("Keyboard");

                    float up = normalKeyboard.wKey.IsPressed() ? 1f : 0f;
                    float down = normalKeyboard.sKey.IsPressed() ? -1f : 0f;
                    float left = normalKeyboard.aKey.IsPressed() ? -1f : 0f;
                    float right = normalKeyboard.dKey.IsPressed() ? 1f : 0f;

                    p1key = new Vector2(left + right, up + down);
                }
                else if (InputSystem.GetDevice("Keyboard").enabled && key2)
                {
                    Keyboard normalKeyboard = (Keyboard)InputSystem.GetDevice("Keyboard");

                    float up = normalKeyboard.iKey.IsPressed() ? 1f : 0f;
                    float down = normalKeyboard.kKey.IsPressed() ? -1f : 0f;
                    float left = normalKeyboard.jKey.IsPressed() ? -1f : 0f;
                    float right = normalKeyboard.lKey.IsPressed() ? 1f : 0f;

                    p2key = new Vector2(left + right, up + down);
                }
                else if (Xpad1 && CheckForXPad1)
                {
                    Gamepad Xcontroller1 = (Gamepad)InputSystem.GetDevice("XInputControllerWindows");

                    float up = Xcontroller1.dpad.up.IsPressed() ? 1f : 0f;
                    float stickUp = Xcontroller1.leftStick.up.IsPressed() ? 3f : 0f;

                    float down = Xcontroller1.dpad.down.IsPressed() ? -1f : 0f;
                    float stickDown = Xcontroller1.leftStick.down.IsPressed() ? -3f : 0f;

                    float left = Xcontroller1.dpad.left.IsPressed() ? -1f : 0f;
                    float stickLeft = Xcontroller1.leftStick.left.IsPressed() ? -3f : 0f;

                    float right = Xcontroller1.dpad.right.IsPressed() ? 1f : 0f;
                    float stickRight = Xcontroller1.leftStick.right.IsPressed() ? 3f : 0f;

                    XpadInput1 = new Vector2(left + right + stickLeft + stickRight, up + down + stickUp + stickDown);
                }
                else if (Xpad2 && CheckForXPad2)
                {
                    Gamepad Xcontroller2 = (Gamepad)InputSystem.GetDevice("XInputControllerWindows1");

                    float up = Xcontroller2.dpad.up.IsPressed() ? 1f : 0f;
                    float stickUp = Xcontroller2.leftStick.up.IsPressed() ? 3f : 0f;

                    float down = Xcontroller2.dpad.down.IsPressed() ? -1f : 0f;
                    float stickDown = Xcontroller2.leftStick.down.IsPressed() ? -3f : 0f;

                    float left = Xcontroller2.dpad.left.IsPressed() ? -1f : 0f;
                    float stickLeft = Xcontroller2.leftStick.left.IsPressed() ? -3f : 0f;

                    float right = Xcontroller2.dpad.right.IsPressed() ? 1f : 0f;
                    float stickRight = Xcontroller2.leftStick.right.IsPressed() ? 3f : 0f;

                    XpadInput2 = new Vector2(left + right + stickLeft + stickRight, up + down + stickUp + stickDown);
                }
                else if (PS4Pad1 && CheckForPS4Pad1)
                {
                    Gamepad PS4controller1 = (Gamepad)InputSystem.GetDevice("DualShock4GamepadHID");

                    float up = PS4controller1.dpad.up.IsPressed() ? 1f : 0f;
                    float stickUp = PS4controller1.leftStick.up.IsPressed() ? 3f : 0f;

                    float down = PS4controller1.dpad.down.IsPressed() ? -1f : 0f;
                    float stickDown = PS4controller1.leftStick.down.IsPressed() ? -3f : 0f;

                    float left = PS4controller1.dpad.left.IsPressed() ? -1f : 0f;
                    float stickLeft = PS4controller1.leftStick.left.IsPressed() ? -3f : 0f;

                    float right = PS4controller1.dpad.right.IsPressed() ? 1f : 0f;
                    float stickRight = PS4controller1.leftStick.right.IsPressed() ? 3f : 0f;

                    PS4padInput1 = new Vector2(left + right + stickLeft + stickRight, up + down + stickUp + stickDown);
                }
                else if (PS4Pad2 && CheckForPS4Pad2)
                {
                    Gamepad Ps4controller2 = (Gamepad)InputSystem.GetDevice("DualShock4GamepadHID1");

                    float up = Ps4controller2.dpad.up.IsPressed() ? 1f : 0f;
                    float stickUp = Ps4controller2.leftStick.up.IsPressed() ? 3f : 0f;

                    float down = Ps4controller2.dpad.down.IsPressed() ? -1f : 0f;
                    float stickDown = Ps4controller2.leftStick.down.IsPressed() ? -3f : 0f;

                    float left = Ps4controller2.dpad.left.IsPressed() ? -1f : 0f;
                    float stickLeft = Ps4controller2.leftStick.left.IsPressed() ? -3f : 0f;

                    float right = Ps4controller2.dpad.right.IsPressed() ? 1f : 0f;
                    float stickRight = Ps4controller2.leftStick.right.IsPressed() ? 3f : 0f;

                    PS4padInput2 = new Vector2(left + right + stickLeft + stickRight, up + down + stickUp + stickDown);
                }
                else if (!singlekey && !key1 && !key2 && !Xpad1 && !Xpad2 && !PS4Pad1 && !PS4Pad2)
                {
                    XpadInput1 = Vector2.zero;
                    XpadInput2 = Vector2.zero;
                    PS4padInput1 = Vector2.zero;
                    PS4padInput2 = Vector2.zero;
                    normalKey = Vector2.zero;
                    p1key = Vector2.zero;
                    p2key = Vector2.zero;
                }

                DirectionInput = new Vector2(Mathf.Clamp(XpadInput1.x + XpadInput2.x + PS4padInput1.x + PS4padInput2.x + normalKey.x + p1key.x + p2key.x, -1, 1), Mathf.Clamp(XpadInput1.y + XpadInput2.y + PS4padInput1.y + PS4padInput2.y + normalKey.y + p1key.y + p2key.y, -1, 1));

                return DirectionInput;
            }
        }

        public float[] Attack
		{
			get
			{
                if (InputSystem.GetDevice("Keyboard").enabled && singlekey)
                {
                    Keyboard normalKeyboard = (Keyboard)InputSystem.GetDevice("Keyboard");

                    float light = normalKeyboard.jKey.isPressed ? 1f : 0f;
                    float heavy = normalKeyboard.uKey.isPressed ? 1f : 0f;
                    float special = normalKeyboard.iKey.isPressed ? 1f : 0f;
                    float cancel = normalKeyboard.kKey.isPressed ? 1f : 0f;

                    singleKeyAttack = new float[4] { light, heavy, special, cancel };
                }
                if (InputSystem.GetDevice("Keyboard").enabled && key1)
                {
                    Keyboard normalKeyboard = (Keyboard)InputSystem.GetDevice("Keyboard");

                    float light = normalKeyboard.xKey.isPressed ? 1f : 0f;
                    float heavy = normalKeyboard.cKey.isPressed ? 1f : 0f;
                    float special = normalKeyboard.vKey.isPressed ? 1f : 0f;
                    float cancel = normalKeyboard.bKey.isPressed ? 1f : 0f;

                    p1KeyAttack = new float[4] { light, heavy, special, cancel };
                }
                else if (InputSystem.GetDevice("Keyboard").enabled && key2)
                {
                    Keyboard normalKeyboard = (Keyboard)InputSystem.GetDevice("Keyboard");

                    float light = normalKeyboard.commaKey.isPressed ? 1f : 0f;
                    float heavy = normalKeyboard.periodKey.isPressed ? 1f : 0f;
                    float special = normalKeyboard.slashKey.isPressed ? 1f : 0f;
                    float cancel = normalKeyboard.rightShiftKey.isPressed ? 1f : 0f;

                    p2KeyAttack = new float[4] { light, heavy, special, cancel };
                }
                else if (Xpad1 && CheckForXPad1)
                {
                    Gamepad Xcontroller1 = (Gamepad)InputSystem.GetDevice("XInputControllerWindows");

                    float light = Xcontroller1.buttonWest.isPressed ? 1f : 0f;
                    float heavy = Xcontroller1.buttonNorth.isPressed ? 1f : 0f;
                    float special = Xcontroller1.buttonSouth.isPressed ? 1f : 0f;
                    float cancel = Xcontroller1.buttonEast.isPressed ? 1f : 0f;

                    XpadInput1Attack = new float[4] { light, heavy, special, cancel };
                }
                else if (Xpad2 && CheckForXPad2)
                {
                    Gamepad Xcontroller2 = (Gamepad)InputSystem.GetDevice("XInputControllerWindows1");

                    float light = Xcontroller2.buttonWest.isPressed ? 1f : 0f;
                    float heavy = Xcontroller2.buttonNorth.isPressed ? 1f : 0f;
                    float special = Xcontroller2.buttonSouth.isPressed ? 1f : 0f;
                    float cancel = Xcontroller2.buttonEast.isPressed ? 1f : 0f;

                    XpadInput2Attack = new float[4] { light, heavy, special, cancel };
                }
                else if (PS4Pad1 && CheckForPS4Pad1)
                {
                    Gamepad PS4controller1 = (Gamepad)InputSystem.GetDevice("DualShock4GamepadHID");

                    float light = PS4controller1.buttonWest.isPressed ? 1f : 0f;
                    float heavy = PS4controller1.buttonNorth.isPressed ? 1f : 0f;
                    float special = PS4controller1.buttonSouth.isPressed ? 1f : 0f;
                    float cancel = PS4controller1.buttonEast.isPressed ? 1f : 0f;

                    PS4padInput1Attack = new float[4] { light, heavy, special, cancel };
                }
                else if (PS4Pad2 && CheckForPS4Pad2)
                {
                    Gamepad Ps4controller2 = (Gamepad)InputSystem.GetDevice("DualShock4GamepadHID1");

                    float light = Ps4controller2.buttonWest.isPressed ? 1f : 0f;
                    float heavy = Ps4controller2.buttonNorth.isPressed ? 1f : 0f;
                    float special = Ps4controller2.buttonSouth.isPressed ? 1f : 0f;
                    float cancel = Ps4controller2.buttonEast.isPressed ? 1f : 0f;

                    PS4padInput2Attack = new float[4] { light, heavy, special, cancel };
                }
                else if (!singlekey && !key1 && !key2 && !Xpad1 && !Xpad2 && !PS4Pad1 && !PS4Pad2)
                {
                    XpadInput1Attack = new float[4] { 0, 0, 0, 0 };
                    XpadInput2Attack = new float[4] { 0, 0, 0, 0 };
                    PS4padInput1Attack = new float[4] { 0, 0, 0, 0 };
                    PS4padInput2Attack = new float[4] { 0, 0, 0, 0 };
                    singleKeyAttack = new float[4] { 0, 0, 0, 0 };
                    p1KeyAttack = new float[4] { 0, 0, 0, 0 };
                    p2KeyAttack = new float[4] { 0, 0, 0, 0 };
                }

                AttackInput = new Vector4(Mathf.Clamp(XpadInput1Attack[0] + XpadInput2Attack[0] + PS4padInput1Attack[0] + PS4padInput2Attack[0] + singleKeyAttack[0] + p1KeyAttack[0] + p2KeyAttack[0], -1, 1),
                                          Mathf.Clamp(XpadInput1Attack[1] + XpadInput2Attack[1] + PS4padInput1Attack[1] + PS4padInput2Attack[1] + singleKeyAttack[1] + p1KeyAttack[1] + p2KeyAttack[1], -1, 1),
                                          Mathf.Clamp(XpadInput1Attack[2] + XpadInput2Attack[2] + PS4padInput1Attack[2] + PS4padInput2Attack[2] + singleKeyAttack[2] + p1KeyAttack[2] + p2KeyAttack[2], -1, 1),
                                          Mathf.Clamp(XpadInput1Attack[3] + XpadInput2Attack[3] + PS4padInput1Attack[3] + PS4padInput2Attack[3] + singleKeyAttack[3] + p1KeyAttack[3] + p2KeyAttack[3], -1, 1));

                return new float[4] { AttackInput.x, AttackInput.y, AttackInput.z, AttackInput.w };
            }
        }

        private int a;

        public bool CheckForXPad1
        {
            get
            {
                for (int i = 0; i < InputSystem.devices.Count; i++)
                {
                    if (InputSystem.devices[i].name == "XInputControllerWindows")
                    {
                        a = i;
                        break;
                    }
                    else
                    {
                        a = -1;
                    }
                }

                if (Gamepad.all.Count > 0 && a > -1)
                {
                    return true;
                }
                else if (a == -1)
                {
                    return false;
                }
                else
                {
                    return false;
                }
            }
        }

        private int b;

        public bool CheckForXPad2
        {
            get
            {
                for (int i = 0; i < InputSystem.devices.Count; i++)
                {
                    if (InputSystem.devices[i].name == "XInputControllerWindows1")
                    {
                        b = i;
                        break;
                    }
                    else
                    {
                        b = -1;
                    }
                }

                if (Gamepad.all.Count > 0 && b > -1)
                {
                    return true;
                }
                else if (b == -1)
                {
                    return false;
                }
                else
                {
                    return false;
                }
            }
        }

        private int c;

        public bool CheckForPS4Pad1
        {
            get
            {
                for (int i = 0; i < InputSystem.devices.Count; i++)
                {
                    if (InputSystem.devices[i].name == "DualShock4GamepadHID")
                    {
                        c = i;
                        break;
                    }
                    else
                    {
                        c = -1;
                    }
                }

                if (Gamepad.all.Count > 0 && c > -1)
                {
                    return true;
                }
                else if (c == -1)
                {
                    return false;
                }
                else
                {
                    return false;
                }
            }
        }

        private int d;

        public bool CheckForPS4Pad2
        {
            get
            {
                for (int i = 0; i < InputSystem.devices.Count; i++)
                {
                    if (InputSystem.devices[i].name == "DualShock4GamepadHID1")
                    {
                        d = i;
                        break;
                    }
                    else
                    {
                        d = -1;
                    }
                }

                if (Gamepad.all.Count > 0 && d > -1)
                {
                    return true;
                }
                else if (d == -1)
                {
                    return false;
                }
                else
                {
                    return false;
                }
            }
        }
    }
}