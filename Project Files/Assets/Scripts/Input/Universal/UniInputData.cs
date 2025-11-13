using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game
{

    [CreateAssetMenu]

    public class UniInputData : ScriptableObject
    {
        [Header("Universal Input")]

        public Vector2 UniDirectionInput;
        public Vector4 UniAttackInput;

        [Header(" ")]

        public bool useNormal;
        public bool usep1Key;
        public bool usep2Key;
        public bool useXbox1;
        public bool useXbox2;
        public bool usePS1;
        public bool usePS2;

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

        public Vector2 Input
        {
            get
            {
                if (InputSystem.GetDevice("Keyboard").enabled && useNormal)
                {
                    Keyboard normalKeyboard = (Keyboard)InputSystem.GetDevice("Keyboard");

                    float up = normalKeyboard.wKey.isPressed ? 1f : 0f;
                    float down = normalKeyboard.sKey.IsPressed() ? -1f : 0f;
                    float left = normalKeyboard.aKey.IsPressed() ? -1f : 0f;
                    float right = normalKeyboard.dKey.IsPressed() ? 1f : 0f;

                    normalKey = new Vector2(left + right, up + down);
                }
                if (InputSystem.GetDevice("Keyboard").enabled && usep1Key)
                {
                    Keyboard normalKeyboard = (Keyboard)InputSystem.GetDevice("Keyboard");

                    float up = normalKeyboard.wKey.isPressed ? 1f : 0f;
                    float down = normalKeyboard.sKey.IsPressed() ? -1f : 0f;
                    float left = normalKeyboard.aKey.IsPressed() ? -1f : 0f;
                    float right = normalKeyboard.dKey.IsPressed() ? 1f : 0f;

                    p1key = new Vector2(left + right, up + down);
                }

                if (InputSystem.GetDevice("Keyboard").enabled && usep2Key)
                {
                    Keyboard normalKeyboard = (Keyboard)InputSystem.GetDevice("Keyboard");

                    float up = normalKeyboard.iKey.isPressed ? 1f : 0f;
                    float down = normalKeyboard.kKey.IsPressed() ? -1f : 0f;
                    float left = normalKeyboard.jKey.IsPressed() ? -1f : 0f;
                    float right = normalKeyboard.lKey.IsPressed() ? 1f : 0f;

                    p2key = new Vector2(left + right, up + down);
                }

                if (CheckForXPad1 && useXbox1)
                {
                    Gamepad Xcontroller1 = (Gamepad)InputSystem.GetDevice("XInputControllerWindows");

                    float up = Xcontroller1.dpad.up.IsPressed() ? 1f : 0f;
                    float stickUp = Xcontroller1.leftStick.up.IsPressed() ? 1f : 0f;

                    float down = Xcontroller1.dpad.down.IsPressed() ? -1f : 0f;
                    float stickDown = Xcontroller1.leftStick.down.IsPressed() ? -1f : 0f;

                    float left = Xcontroller1.dpad.left.IsPressed() ? -1f : 0f;
                    float stickLeft = Xcontroller1.leftStick.left.IsPressed() ? -1f : 0f;

                    float right = Xcontroller1.dpad.right.IsPressed() ? 1f : 0f;
                    float stickRight = Xcontroller1.leftStick.right.IsPressed() ? 1f : 0f;

                    XpadInput1 = new Vector2(left + right + stickLeft + stickRight, up + down + stickUp + stickDown);
                }

                if (CheckForXPad2 && useXbox2)
                {
                    Gamepad Xcontroller2 = (Gamepad)InputSystem.GetDevice("XInputControllerWindows1");

                    float up = Xcontroller2.dpad.up.IsPressed() ? 1f : 0f;
                    float stickUp = Xcontroller2.leftStick.up.IsPressed() ? 1f : 0f;

                    float down = Xcontroller2.dpad.down.IsPressed() ? -1f : 0f;
                    float stickDown = Xcontroller2.leftStick.down.IsPressed() ? -1f : 0f;

                    float left = Xcontroller2.dpad.left.IsPressed() ? -1f : 0f;
                    float stickLeft = Xcontroller2.leftStick.left.IsPressed() ? -1f : 0f;

                    float right = Xcontroller2.dpad.right.IsPressed() ? 1f : 0f;
                    float stickRight = Xcontroller2.leftStick.right.IsPressed() ? 1f : 0f;

                    XpadInput2 = new Vector2(left + right + stickLeft + stickRight, up + down + stickUp + stickDown);
                }

                if (CheckForPS4Pad1 && usePS1)
                {
                    Gamepad PS4controller1 = (Gamepad)InputSystem.GetDevice("DualShock4GamepadHID");

                    float up = PS4controller1.dpad.up.IsPressed() ? 1f : 0f;
                    float stickUp = PS4controller1.leftStick.up.IsPressed() ? 1f : 0f;

                    float down = PS4controller1.dpad.down.IsPressed() ? -1f : 0f;
                    float stickDown = PS4controller1.leftStick.down.IsPressed() ? -1f : 0f;

                    float left = PS4controller1.dpad.left.IsPressed() ? -1f : 0f;
                    float stickLeft = PS4controller1.leftStick.left.IsPressed() ? -1f : 0f;

                    float right = PS4controller1.dpad.right.IsPressed() ? 1f : 0f;
                    float stickRight = PS4controller1.leftStick.right.IsPressed() ? 1f : 0f;

                    PS4padInput1 = new Vector2(left + right + stickLeft + stickRight, up + down + stickUp + stickDown);
                }

                if (CheckForPS4Pad2 && usePS2)
                {
                    Gamepad Ps4controller2 = (Gamepad)InputSystem.GetDevice("DualShock4GamepadHID1");

                    float up = Ps4controller2.dpad.up.IsPressed() ? 1f : 0f;
                    float stickUp = Ps4controller2.leftStick.up.IsPressed() ? 1f : 0f;

                    float down = Ps4controller2.dpad.down.IsPressed() ? -1f : 0f;
                    float stickDown = Ps4controller2.leftStick.down.IsPressed() ? -1f : 0f;

                    float left = Ps4controller2.dpad.left.IsPressed() ? -1f : 0f;
                    float stickLeft = Ps4controller2.leftStick.left.IsPressed() ? -1f : 0f;

                    float right = Ps4controller2.dpad.right.IsPressed() ? 1f : 0f;
                    float stickRight = Ps4controller2.leftStick.right.IsPressed() ? 1f : 0f;

                    PS4padInput2 = new Vector2(left + right + stickLeft + stickRight, up + down + stickUp + stickDown);            
                }

                UniDirectionInput = new Vector2(Mathf.Clamp(XpadInput1.x + XpadInput2.x + PS4padInput1.x + PS4padInput2.x + normalKey.x + p1key.x + p2key.x, -1, 1), Mathf.Clamp(XpadInput1.y + XpadInput2.y + PS4padInput1.y + PS4padInput2.y + normalKey.y + p1key.y + p2key.y, -1, 1));

                return UniDirectionInput;
            }
        }

        public float[] Attack
        {
            get
            {
                if (InputSystem.GetDevice("Keyboard").enabled && useNormal)
                {
                    Keyboard normalKeyboard = (Keyboard)InputSystem.GetDevice("Keyboard");

                    float light = normalKeyboard.jKey.isPressed ? 1f : 0f;
                    float heavy = normalKeyboard.uKey.isPressed ? 1f : 0f;
                    float special = normalKeyboard.iKey.isPressed ? 1f : 0f;
                    float cancel = normalKeyboard.kKey.isPressed ? 1f : 0f;

                    singleKeyAttack = new float[4] { light, heavy, special, cancel };
                }
                if (InputSystem.GetDevice("Keyboard").enabled && usep1Key)
                {
                    Keyboard normalKeyboard = (Keyboard)InputSystem.GetDevice("Keyboard");

                    float light = normalKeyboard.xKey.isPressed ? 1f : 0f;
                    float heavy = normalKeyboard.cKey.isPressed ? 1f : 0f;
                    float special = normalKeyboard.vKey.isPressed ? 1f : 0f;
                    float cancel = normalKeyboard.bKey.isPressed ? 1f : 0f;

                    p1KeyAttack = new float[4] { light, heavy, special, cancel };
                }
                else if (InputSystem.GetDevice("Keyboard").enabled && usep2Key)
                {
                    Keyboard normalKeyboard = (Keyboard)InputSystem.GetDevice("Keyboard");

                    float light = normalKeyboard.commaKey.isPressed ? 1f : 0f;
                    float heavy = normalKeyboard.periodKey.isPressed ? 1f : 0f;
                    float special = normalKeyboard.slashKey.isPressed ? 1f : 0f;
                    float cancel = normalKeyboard.rightShiftKey.isPressed ? 1f : 0f;

                    p2KeyAttack = new float[4] { light, heavy, special, cancel };
                }
                else if (CheckForXPad1 && useXbox1)
                {
                    Gamepad Xcontroller1 = (Gamepad)InputSystem.GetDevice("XInputControllerWindows");

                    float light = Xcontroller1.buttonWest.isPressed ? 1f : 0f;
                    float heavy = Xcontroller1.buttonNorth.isPressed ? 1f : 0f;
                    float special = Xcontroller1.buttonSouth.isPressed ? 1f : 0f;
                    float cancel = Xcontroller1.buttonEast.isPressed ? 1f : 0f;

                    XpadInput1Attack = new float[4] { light, heavy, special, cancel };
                }
                else if (CheckForXPad2 && useXbox2)
                {
                    Gamepad Xcontroller2 = (Gamepad)InputSystem.GetDevice("XInputControllerWindows1");

                    float light = Xcontroller2.buttonWest.isPressed ? 1f : 0f;
                    float heavy = Xcontroller2.buttonNorth.isPressed ? 1f : 0f;
                    float special = Xcontroller2.buttonSouth.isPressed ? 1f : 0f;
                    float cancel = Xcontroller2.buttonEast.isPressed ? 1f : 0f;

                    XpadInput2Attack = new float[4] { light, heavy, special, cancel };
                }
                else if (CheckForPS4Pad1 && usePS1)
                {
                    Gamepad PS4controller1 = (Gamepad)InputSystem.GetDevice("DualShock4GamepadHID");

                    float light = PS4controller1.buttonWest.isPressed ? 1f : 0f;
                    float heavy = PS4controller1.buttonNorth.isPressed ? 1f : 0f;
                    float special = PS4controller1.buttonSouth.isPressed ? 1f : 0f;
                    float cancel = PS4controller1.buttonEast.isPressed ? 1f : 0f;

                    PS4padInput1Attack = new float[4] { light, heavy, special, cancel };
                }
                else if (CheckForPS4Pad2 && usePS2)
                {
                    Gamepad Ps4controller2 = (Gamepad)InputSystem.GetDevice("DualShock4GamepadHID1");

                    float light = Ps4controller2.buttonWest.isPressed ? 1f : 0f;
                    float heavy = Ps4controller2.buttonNorth.isPressed ? 1f : 0f;
                    float special = Ps4controller2.buttonSouth.isPressed ? 1f : 0f;
                    float cancel = Ps4controller2.buttonEast.isPressed ? 1f : 0f;

                    PS4padInput2Attack = new float[4] { light, heavy, special, cancel };
                }

                UniAttackInput = new Vector4(Mathf.Clamp(XpadInput1Attack[0] + XpadInput2Attack[0] + PS4padInput1Attack[0] + PS4padInput2Attack[0] + singleKeyAttack[0] + p1KeyAttack[0] + p2KeyAttack[0], -1, 1),
                                             Mathf.Clamp(XpadInput1Attack[1] + XpadInput2Attack[1] + PS4padInput1Attack[1] + PS4padInput2Attack[1] + singleKeyAttack[1] + p1KeyAttack[1] + p2KeyAttack[1], -1, 1),
                                             Mathf.Clamp(XpadInput1Attack[2] + XpadInput2Attack[2] + PS4padInput1Attack[2] + PS4padInput2Attack[2] + singleKeyAttack[2] + p1KeyAttack[2] + p2KeyAttack[2], -1, 1),
                                             Mathf.Clamp(XpadInput1Attack[3] + XpadInput2Attack[3] + PS4padInput1Attack[3] + PS4padInput2Attack[3] + singleKeyAttack[3] + p1KeyAttack[3] + p2KeyAttack[3], -1, 1));

                return new float[4] { UniAttackInput.x, UniAttackInput.y, UniAttackInput.z, UniAttackInput.w };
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
