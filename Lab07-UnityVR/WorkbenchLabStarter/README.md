# Build a VR Flashlight Workbench in Unity

Starter for a 90-minute introductory VR lab. Use Unity 6.3 LTS (6000.3.x), the Universal 3D (URP) template, XR Interaction Toolkit (XRI) 3.3.0, the Input System, and OpenXR.

1. Install XRI **3.3.0** in Package Manager before copying `Assets/Scripts/WorkLight.cs` into your project's `Assets/Scripts` folder. Import the **Starter Assets** and **XR Interaction Simulator** samples from XRI's **Samples** tab.
2. Attach **Work Light** to the **Flashlight** prefab root. Assign the child Spot Light to **Beam** and disable the child’s **Light** component so the beam starts off.
3. Add a listener to each event below and drag the Flashlight prefab root into the listener’s object field. In the function menu, pick the method under the matching **Dynamic** event argument heading.

   | Component | Inspector event | Dynamic callback |
   | --- | --- | --- |
   | Battery socket (XR Socket Interactor) | Select Entered | `WorkLight.OnBatteryInserted` (`SelectEnterEventArgs`) |
   | Battery socket (XR Socket Interactor) | Select Exited | `WorkLight.OnBatteryRemoved` (`SelectExitEventArgs`) |
   | Flashlight (XR Grab Interactable) | Activated | `WorkLight.OnActivated` (`ActivateEventArgs`) |

4. Check the Unity Console for compile errors with the callbacks still empty. Then implement the three TODOs in `WorkLight.cs`.
5. Test on desktop in Editor Play mode with the supplied **XR Interaction Simulator** active. For the headset test, use the same scene with the simulator GameObject inactive. Start Quest Link on the Quest 2 and shared Windows PC, then enter Play mode.
