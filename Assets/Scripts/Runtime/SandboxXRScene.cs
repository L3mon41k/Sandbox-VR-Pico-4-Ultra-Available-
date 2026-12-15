using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Management;
using System.Collections.Generic;

namespace SandboxVR
{
    /// <summary>
    /// Minimal OpenXR runtime scene: HMD + 6DoF controller poses, two physics cubes,
    /// and button-driven finger curl placeholders. Replace hand visuals with the
    /// imported FAB rig when its FBX is added to the project.
    /// </summary>
    public sealed class SandboxXRScene : MonoBehaviour
    {
        [Header("Scene")]
        [SerializeField] private Camera xrCamera;
        [SerializeField] private Transform leftHand;
        [SerializeField] private Transform rightHand;
        [SerializeField] private float handForwardOffset = 0.08f;

        private InputDevice hmd;
        private InputDevice leftController;
        private InputDevice rightController;
        private readonly List<InputDevice> devices = new List<InputDevice>();
        private Transform[][] leftFingers;
        private Transform[][] rightFingers;

        private void Start()
        {
            StartXR();
            CreateCubes();
            if (xrCamera == null) xrCamera = Camera.main;
            if (leftHand == null) leftHand = CreateHand("Left Hand", true);
            if (rightHand == null) rightHand = CreateHand("Right Hand", false);
            leftFingers = BuildFingerMap(leftHand);
            rightFingers = BuildFingerMap(rightHand);
            RefreshDevices();
        }

        private void StartXR()
        {
            var manager = XRGeneralSettings.Instance != null ? XRGeneralSettings.Instance.Manager : null;
            if (manager != null && manager.activeLoader == null)
            {
                manager.InitializeLoaderSync();
                if (manager.activeLoader != null) manager.StartSubsystems();
            }
        }

        private void RefreshDevices()
        {
            devices.Clear();
            InputDevices.GetDevices(devices);
            foreach (var device in devices)
            {
                if ((device.characteristics & InputDeviceCharacteristics.HeadMounted) != 0) hmd = device;
                if ((device.characteristics & (InputDeviceCharacteristics.Left | InputDeviceCharacteristics.Controller)) ==
                    (InputDeviceCharacteristics.Left | InputDeviceCharacteristics.Controller)) leftController = device;
                if ((device.characteristics & (InputDeviceCharacteristics.Right | InputDeviceCharacteristics.Controller)) ==
                    (InputDeviceCharacteristics.Right | InputDeviceCharacteristics.Controller)) rightController = device;
            }
        }

        private void Update()
        {
            if (!hmd.isValid || !leftController.isValid || !rightController.isValid) RefreshDevices();

            // The OpenXR runtime drives the HMD camera pose. Controller poses are read
            // from the same XR input subsystem in tracking-origin space.
            UpdateHeadsetPose();
            UpdateController(leftController, leftHand);
            UpdateController(rightController, rightHand);
            UpdateFingerCurl(leftController, leftFingers);
            UpdateFingerCurl(rightController, rightFingers);
        }

        private void UpdateHeadsetPose()
        {
            if (!hmd.isValid || xrCamera == null) return;
            if (hmd.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 headPosition) &&
                hmd.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion headRotation))
            {
                xrCamera.transform.localPosition = headPosition;
                xrCamera.transform.localRotation = headRotation;
            }
        }

        private void UpdateController(InputDevice device, Transform hand)
        {
            if (!device.isValid || hand == null) return;
            if (device.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 position) &&
                device.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion rotation))
            {
                hand.localPosition = position + rotation * Vector3.forward * handForwardOffset;
                hand.localRotation = rotation;
            }
        }

        private static Transform CreateHand(string handName, bool left)
        {
            var root = new GameObject(handName).transform;
            // Temporary low-cost hand proxy. FAB rigged hands replace this visual;
            // tracking and input logic remain unchanged.
            var palm = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            palm.name = "Palm Proxy";
            palm.transform.SetParent(root, false);
            palm.transform.localScale = new Vector3(0.075f, 0.025f, 0.105f);
            palm.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Object.Destroy(palm.GetComponent<Collider>());
            for (int finger = 0; finger < 5; finger++)
            {
                var pivot = new GameObject("Finger_" + finger).transform;
                pivot.SetParent(root, false);
                float x = (finger - 2) * 0.022f;
                pivot.localPosition = new Vector3(x, 0f, 0.075f);
                if (finger == 0) pivot.localPosition = new Vector3(left ? -0.055f : 0.055f, 0f, 0.005f);
                var segment = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                segment.name = "Segment";
                segment.transform.SetParent(pivot, false);
                segment.transform.localPosition = new Vector3(0f, 0f, 0.035f);
                segment.transform.localScale = new Vector3(0.014f, 0.04f, 0.014f);
                Object.Destroy(segment.GetComponent<Collider>());
            }
            return root;
        }

        private static Transform[][] BuildFingerMap(Transform hand)
        {
            var map = new Transform[5][];
            for (int i = 0; i < 5; i++)
            {
                var finger = hand.Find("Finger_" + i);
                map[i] = finger != null ? new[] { finger } : new Transform[0];
            }
            return map;
        }

        private static void UpdateFingerCurl(InputDevice device, Transform[][] fingers)
        {
            if (!device.isValid || fingers == null) return;
            bool trigger = false, grip = false, primary = false, secondary = false, stick = false;
            device.TryGetFeatureValue(CommonUsages.triggerButton, out trigger);
            device.TryGetFeatureValue(CommonUsages.gripButton, out grip);
            device.TryGetFeatureValue(CommonUsages.primaryButton, out primary);
            device.TryGetFeatureValue(CommonUsages.secondaryButton, out secondary);
            device.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out stick);

            // Thumb = stick click; index = trigger; middle = grip;
            // ring = primary face button; little = secondary face button.
            bool[] pressed = { stick, trigger, grip, primary, secondary };
            for (int i = 0; i < fingers.Length; i++)
            {
                if (fingers[i].Length == 0) continue;
                float curl = pressed[i] ? 65f : 0f;
                fingers[i][0].localRotation = Quaternion.Euler(curl, 0f, 0f);
            }
        }

        private static void CreateCubes()
        {
            CreateCube("Cube A", new Vector3(-0.22f, 1.25f, 1.15f), new Color(0.85f, 0.18f, 0.16f));
            CreateCube("Cube B", new Vector3(0.22f, 1.25f, 1.15f), new Color(0.15f, 0.38f, 0.9f));
        }

        private static void CreateCube(string cubeName, Vector3 position, Color color)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = cubeName;
            cube.transform.position = position;
            cube.transform.localScale = Vector3.one * 0.18f;
            var body = cube.AddComponent<Rigidbody>();
            body.mass = 0.35f;
            body.collisionDetectionMode = CollisionDetectionMode.Continuous;
            var material = new Material(Shader.Find("Standard"));
            material.color = color;
            cube.GetComponent<Renderer>().sharedMaterial = material;
        }

        private void OnDestroy()
        {
            var manager = XRGeneralSettings.Instance != null ? XRGeneralSettings.Instance.Manager : null;
            if (manager != null && manager.activeLoader != null) manager.StopSubsystems();
        }
    }
}