using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Game;

namespace Game.Player
{
    public class TestInputAndDevices : MonoBehaviour
    {
        [SerializeField] private int controllerCount;

        [SerializeField] private int amountOfConsoleControllers;

        public bool Keyboard = false;

        public bool Mouse = false;

        public bool Controller = false;

        public bool SecondController = false;

        [Header("Player Controller Debug")]

        [SerializeField] private UniInputData inputData;

        public bool hasX1 = false;

        public bool hasX2 = false;

        public bool hasPS41 = false;

        public bool hasPS42 = false;


        private void Start()
        {
            for (int i = 0; i < InputSystem.devices.Count; i++)
            {
                print(InputSystem.devices[i].name);
            }
        }

        private void Update()
        {
            DeviceManager();

            ControllerDebug();
        }

        private void DeviceManager()
        {
            controllerCount = InputSystem.devices.Count;

            for (int i = 0; i < controllerCount; i++)
            {
                if (InputSystem.devices[i].name == "Keyboard")
                {
                    Keyboard = true;

                    break;
                }
                else
                {
                    Keyboard = false;
                }
            }


            for (int i = 0; i < controllerCount; i++)
            {
                if (InputSystem.devices[i].name == "Mouse")
                {
                    Mouse = true;

                    break;
                }
                else
                {
                    Mouse = false;
                }
            }

            amountOfConsoleControllers = Gamepad.all.Count;
            
            if (amountOfConsoleControllers == 0)
            {
                Controller = false;
                SecondController = false;
            }
            else if (amountOfConsoleControllers == 1)
            {
                Controller = true;
                SecondController = false;
            }
            else if (amountOfConsoleControllers == 2)
            {
                Controller = true;
                SecondController = true;
            }
        }

        private void ControllerDebug()
        {
            if (inputData == null) { return; }

            hasX1 = inputData.CheckForXPad1;

            hasX2 = inputData.CheckForXPad2;

            hasPS41 = inputData.CheckForPS4Pad1;

            hasPS42 = inputData.CheckForPS4Pad2;
        }
    }
}