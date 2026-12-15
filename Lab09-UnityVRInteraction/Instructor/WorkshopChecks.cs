using System;
using System.Linq;
using System.Threading.Tasks;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features.Interactions;
using Workshop;

[InitializeOnLoad]
public static class WorkshopChecks
{
    private const string SessionKey = "WorkshopChecks.Mode";

    static WorkshopChecks()
    {
        EditorApplication.playModeStateChanged += state =>
        {
            if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetInt(SessionKey, 0) != 0)
                RunPlayChecks(SessionState.GetInt(SessionKey, 0) == 2);
        };
    }

    public static void Starter() => Start(1);
    public static void Solution() => Start(2);

    private static void Start(int mode)
    {
        try
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Workshop.unity");
            CheckScene();
            SessionState.SetInt(SessionKey, mode);
            EditorApplication.EnterPlaymode();
        }
        catch (Exception error)
        {
            Finish(error);
        }
    }

    private static void CheckScene()
    {
        foreach (var root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
            foreach (var node in root.GetComponentsInChildren<Transform>(true))
                Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(node.gameObject) == 0,
                    "Missing script on " + node.name);

        foreach (var script in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Where(script => script.GetType().Namespace == "Workshop"))
        {
            var property = new SerializedObject(script).GetIterator();
            while (property.NextVisible(true))
                if (property.propertyType == SerializedPropertyType.ObjectReference && !property.name.StartsWith("m_"))
                    Require(property.objectReferenceValue, $"Unassigned {script.name}.{property.propertyPath}");
        }

        var group = BuildTargetGroup.Standalone;
        var xr = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(group);
        Require(xr && !xr.InitManagerOnStart && xr.Manager.activeLoaders.OfType<OpenXRLoader>().Count() == 1,
            "Standalone OpenXR profile must load only in headset mode");
        Require(OpenXRSettings.GetSettingsForBuildTargetGroup(group).GetFeature<OculusTouchControllerProfile>().enabled,
            "Touch interaction profile enabled");
        Require(UnityEngine.Object.FindObjectsByType<TeleportationArea>(FindObjectsSortMode.None).Length == 5,
            "Five floor destinations");
        Debug.Log("CHECK PASS: scene references, OpenXR loader and Oculus Touch profile");
    }

    private static async void RunPlayChecks(bool solution)
    {
        try
        {
            await Wait();
            var origin = UnityEngine.Object.FindFirstObjectByType<XROrigin>();
            var sim = UnityEngine.Object.FindFirstObjectByType<XRInteractionSimulator>();
            var hands = origin.GetComponentsInChildren<NearFarInteractor>(true);
            var left = hands.Single(h => h.handedness == InteractorHandedness.Left);
            var right = hands.Single(h => h.handedness == InteractorHandedness.Right);
            var leftDevice = InputSystem.GetDevice<XRSimulatedController>(CommonUsages.LeftHand);
            var rightDevice = InputSystem.GetDevice<XRSimulatedController>(CommonUsages.RightHand);
            Require(sim && leftDevice != null && rightDevice != null, "Simulator starts both controllers");

            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            // The simulator ignores FPS motion for the first second.
            while (Time.time < 1.1f)
                await Awaitable.NextFrameAsync();
            Application.runInBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            var keyboard = InputSystem.AddDevice<Keyboard>();
            var before = origin.Camera.transform.position;
            InputState.Change(keyboard, new KeyboardState(Key.W));
            await Wait(420);
            InputState.Change(keyboard, new KeyboardState());
            await Wait();
            Require(origin.Camera.transform.position.z > before.z + .03f, "W moves the simulated head through the tracked pose action");
            InputSystem.RemoveDevice(keyboard);
            Debug.Log("CHECK PASS: simulator starts both controllers and moves the tracked HMD from keyboard input");

            // Leave the simulator lifecycle manager active while driving deterministic controller poses.
            sim.enabled = false;
            Send(right, rightDevice, new Vector3(0, 1.27f, -.62f), Quaternion.Euler(58, 0, 0), stick: Vector2.up);
            await Wait();
            var ray = origin.GetComponentsInChildren<XRRayInteractor>().Single(r => r.handedness == InteractorHandedness.Right);
            Require(ray.TryGetCurrent3DRaycastHit(out var hit) && hit.collider.GetComponent<TeleportationArea>(),
                "Right thumbstick enables a ray that hits the floor pad");
            Vector3 target = hit.point;
            Send(right, rightDevice, new Vector3(0, 1.27f, -.62f), Quaternion.Euler(58, 0, 0));
            await Wait(450);
            Vector3 camera = origin.Camera.transform.position;
            Require(new Vector2(camera.x - target.x, camera.z - target.z).magnitude < .12f, "Releasing the stick teleports to the hit point");
            Require(Physics.Raycast(new Vector3(-1.8f, 2, .21f), Vector3.down, out var benchHit)
                && !benchHit.collider.GetComponent<TeleportationArea>(), "Worktop is not a teleport destination");
            Debug.Log("CHECK PASS: right controller tracking, teleport ray, floor arrival and worktop exclusion");

            var a = GameObject.Find("Battery A").GetComponent<HandGrabbable>();
            var b = GameObject.Find("Battery B").GetComponent<HandGrabbable>();
            var lever = GameObject.Find("Switch handle").GetComponent<HandGrabbable>();
            var travel = lever.GetComponent<SwitchTravel>();
            var light = GameObject.Find("Target light").GetComponent<Light>();
            var receptorA = GameObject.Find("Receptor A").GetComponent<BatteryReceptor>();
            var receptorB = GameObject.Find("Receptor B").GetComponent<BatteryReceptor>();
            Require(!right.interactionManager.IsSelectPossible(right, lever) && !light.enabled && travel.Value < .01f,
                "Initial switch is locked at the upper stop and light is off");

            Send(left, leftDevice, a.transform.position, Quaternion.identity);
            Send(right, rightDevice, b.transform.position, Quaternion.identity);
            await Wait();
            if (solution)
                Require(Prompt(left, "Grab") && Prompt(right, "Grab"), "Both hands independently see eligible batteries");

            Send(left, leftDevice, a.transform.position, Quaternion.identity, true);
            await Wait();
            Require(left.IsSelecting(a), "Left grip selects battery A at reach distance");
            if (solution)
                Require(Prompt(left, "Release") && Prompt(right, "Grab") && !Prompt(right, "Release"),
                    "Only the holding hand shows Release");

            await Dock(left, leftDevice, a, receptorA);
            Require(!lever.HandGrabEnabled && !light.enabled, "One battery leaves switch locked");
            if (solution)
            {
                Require(receptorA.IsOccupied && !a.HandGrabEnabled, "Socket A records its battery and disables hand access");
                Require(receptorA.CanSelect((IXRSelectInteractable)a) && !receptorA.CanSelect((IXRSelectInteractable)b), "Occupied socket retains its battery and refuses another");
                Require(!right.interactionManager.IsSelectPossible(right, a), "Neither hand can take installed battery");
                var chevron = GameObject.Find("Battery A chevron");
                Require(chevron.GetComponentInChildren<Renderer>().sharedMaterial.name == "Unavailable magenta"
                    && Vector3.Distance(chevron.transform.position, a.transform.position + Vector3.up * .29f) < .02f,
                    "Installed chevron follows its battery and turns magenta");
            }

            Vector3 distantBatteryPose = b.transform.position - Vector3.forward * 1.2f;
            Send(right, rightDevice, distantBatteryPose, Quaternion.identity);
            await Wait();
            Send(right, rightDevice, distantBatteryPose, Quaternion.identity, true);
            await Wait();
            Require(right.IsSelecting(b), "Right ray grip selects battery B at 1.2 m");
            Send(right, rightDevice, distantBatteryPose, Quaternion.identity);
            await Wait();
            Send(right, rightDevice, b.transform.position, Quaternion.identity, true);
            await Wait();
            Require(right.IsSelecting(b), "Right grip still selects battery B at close range");
            await Dock(right, rightDevice, b, receptorB);

            if (solution)
                Require(lever.HandGrabEnabled && !light.enabled, "Both sockets unlock the switch without turning on the light early");
            else
            {
                Require(!receptorA.IsOccupied && !receptorB.IsOccupied && !lever.HandGrabEnabled,
                    "Student occupancy and unlock TODOs are still open");
                lever.HandGrabEnabled = true; // Exercise the installed mechanical transformer.
            }

            var upper = lever.transform.position;
            Vector3 switchGrip = upper - Vector3.forward;
            Send(right, rightDevice, switchGrip, Quaternion.identity);
            await Wait();
            Send(right, rightDevice, switchGrip, Quaternion.identity, true);
            await Wait();
            Require(right.IsSelecting(lever), "Unlocked switch takes a ray grab from one meter away");
            Send(right, rightDevice, switchGrip + new Vector3(.15f, -.40f, 0), Quaternion.identity, true);
            await Wait();
            Require(travel.Value > .99f && Mathf.Abs(lever.transform.position.x - upper.x) < .01f
                && Mathf.Abs(lever.transform.position.y - (upper.y - .28f)) < .01f,
                "Switch motion clamps to the 28 cm vertical rail");
            Require(light.enabled == solution, "Light responds only with the installed solution");
            Send(right, rightDevice, switchGrip, Quaternion.identity, true);
            await Wait();
            Require(travel.Value < .03f && !light.enabled, "Light goes out when the handle returns to the top");

            var reset = GameObject.Find("Reset Workshop");
            Vector3 resetAim = reset.transform.position - Vector3.forward * 1.4f;
            Send(right, rightDevice, resetAim, Quaternion.identity);
            await Wait();
            Send(right, rightDevice, resetAim, Quaternion.identity, true);
            await Wait(900);
            Require(!reset && !receptorA && !receptorB, "Reset button reloads the scene");
            var resetSockets = UnityEngine.Object.FindObjectsByType<BatteryReceptor>(FindObjectsSortMode.None);
            Require(resetSockets.Length == 2 && resetSockets.All(socket => !socket.hasSelection && !socket.IsOccupied),
                "Reset empties both sockets");
            Require(!GameObject.Find("Switch handle").GetComponent<HandGrabbable>().HandGrabEnabled
                && !GameObject.Find("Target light").GetComponent<Light>().enabled, "Reset restores switch and light");
            var newButton = GameObject.Find("Reset Workshop").GetComponent<XRSimpleInteractable>();
            var newRig = UnityEngine.Object.FindFirstObjectByType<XROrigin>();
            var newRight = newRig.GetComponentsInChildren<NearFarInteractor>(true)
                .Single(hand => hand.handedness == InteractorHandedness.Right);
            var newRightDevice = InputSystem.GetDevice<XRSimulatedController>(CommonUsages.RightHand);
            var controller = newRight.GetComponentInParent<UnityEngine.InputSystem.XR.TrackedPoseDriver>().transform;
            var poke = controller.GetComponentInChildren<XRPokeInteractor>();
            Vector3 pokeOffset = controller.InverseTransformPoint(poke.GetAttachTransform(newButton).position);
            Vector3 pokeCenter = newButton.transform.position - pokeOffset;
            Send(newRight, newRightDevice, pokeCenter - Vector3.forward * .17f, Quaternion.identity);
            await Wait();
            Send(newRight, newRightDevice, pokeCenter - Vector3.forward * .06f, Quaternion.identity);
            await Wait();
            Send(newRight, newRightDevice, pokeCenter + Vector3.forward * .02f, Quaternion.identity);
            await Wait(900);
            Require(!newButton, "Poking the reset cap also reloads the scene");
            Debug.Log("CHECK PASS: reset by controller poke");

            Debug.Log("CHECK PASS: near and far grab, release-to-socket handoff, vertical switch travel and scene reset"
                + (solution ? ", independent prompts, chevron, occupancy, hand lock, unlock and light on/off" : ", unfinished starter TODOs"));
            Finish(null);
        }
        catch (Exception error)
        {
            Finish(error);
        }
    }

    private static async Task Dock(NearFarInteractor hand, XRSimulatedController device, HandGrabbable battery, BatteryReceptor socket)
    {
        Vector3 destination = socket.attachTransform.position;
        Vector3 gripOffset = hand.GetAttachTransform(battery).position - battery.transform.position;
        Send(hand, device, destination + gripOffset, Quaternion.identity, true);
        await Wait(380);
        Require(hand.IsSelecting(battery) && !socket.hasSelection, "Socket waits for hand release: " + socket.name);
        Send(hand, device, destination + gripOffset, Quaternion.identity);
        await Wait(430);
        Require(!hand.IsSelecting(battery) && socket.IsSelecting(battery)
            && Vector3.Distance(destination, battery.transform.position) < .05f,
            "Released battery snaps to and stays in " + socket.name);
    }

    private static bool Prompt(NearFarInteractor hand, string state) =>
        hand.transform.Find("Hand prompts/" + state + " prompt").gameObject.activeInHierarchy;

    private static void Send(NearFarInteractor hand, XRSimulatedController device, Vector3 worldPosition,
        Quaternion rotation, bool grip = false, Vector2 stick = default)
    {
        var handRoot = hand.GetComponentInParent<UnityEngine.InputSystem.XR.TrackedPoseDriver>().transform;
        InputSystem.QueueStateEvent(device, new XRSimulatedControllerState
        {
            devicePosition = handRoot.parent.InverseTransformPoint(worldPosition),
            deviceRotation = Quaternion.Inverse(handRoot.parent.rotation) * rotation,
            isTracked = true,
            trackingState = 3,
            grip = grip ? 1 : 0,
            primary2DAxis = stick,
        }.WithButton(ControllerButton.GripButton, grip));
    }

    private static async Task Wait(int ms = 220)
    {
        for (int frame = 0; frame < 6; frame++)
            await Awaitable.NextFrameAsync();
        await Task.Delay(ms);
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static void Finish(Exception error)
    {
        SessionState.EraseInt(SessionKey);
        if (error != null)
            Debug.LogException(error);
        else
            Debug.Log("WORKSHOP CHECKS PASSED");
        if (Application.isBatchMode)
            EditorApplication.Exit(error == null ? 0 : 1);
        else
            EditorApplication.ExitPlaymode();
    }
}
