# Lab 08 · Build a tabletop AR exhibit

**90 minutes** · Setup and scene tour (15 min) · Surface detection and indicator (30 min) · Placement and reset (35 min) · Verification and submission (10 min).

When finished, aim the center of the camera at a detected surface. A gold ring shows where the exhibit would go. Tap anywhere clear of the UI to place the exhibit at that ring. The exhibit stays anchored as you move. Reset clears the placement so you can try again.

## Open the project

1. Extract the project and add the folder containing `Assets`, `Packages` and `ProjectSettings` in Unity Hub. Use **Unity 6000.3.26f1**.
2. Wait for the first import, then open **Assets > ARExhibit > Scenes > ARExhibitLab**.
3. Check the Console. **Tools > AR Exhibit > Validate Starter Scene** checks scene references, prefabs, button wiring and provider assignments.

## Scene tour

| GameObject | What to inspect |
| --- | --- |
| AR Session | Starts and manages the AR session. |
| XR Origin | Gives tracked objects a common frame of reference. Its AR Camera tracks the device pose and draws the camera background. |
| AR Plane Manager | Spawns the translucent `PlaneVisualization` prefab for detected planes. The visualizer generates the plane mesh and the prefab has no physics collider. |
| AR Raycast Manager | Queries AR trackables with a screen coordinate. |
| AR Anchor Manager | Requests and manages anchors through the current provider. |
| Exhibit Placement | Contains your controller and the supplied input adapter. Serialized fields already reference the managers, indicator, exhibit prefab and UI. |
| Exhibit Interface | Contains status, Info, Close and Reset. Info displays the supplied exhibit data. Reset calls your `ResetPlacement()` method. |

The exhibit prefab has its pivot at the pedestal base. The ring starts hidden. Use Input System Package (New) in **Project Settings > Player > Other Settings > Active Input Handling**. The EventSystem uses Input System UI Input Module. The adapter polls only the primary touch on Android or the left mouse button in the Editor. It uses the touch ID and screen position for a direct UI hit test via `EventSystem.RaycastAll`.

## Run in XR Simulation

1. In **Edit > Project Settings > XR Plug-in Management**, verify that the desktop tab has **Initialize XR on Startup** and **XR Simulation** selected.
2. Open **Window > XR > AR Foundation > XR Environment**. Choose **DefaultSimulationEnvironment** in the Environment dropdown. It is supplied by AR Foundation and has a table and floor. For other rooms, the same dropdown offers **Install sample environments**, which downloads a Unity package. Select the desired environments and click **Import**, then choose an imported one from the dropdown.
3. Enter Play Mode and focus the **Game** view. Hold the right mouse button to look around. With it held, use **W/A/S/D** to move, **Q/E** to move vertically, and **Shift** to move faster. Look down at the tabletop or floor and move slowly until a tinted plane appears.
4. Release the right mouse button before confirming with a left click. The click can be away from the center if it is clear of UI. In the starter, use **Info** and **Close** to confirm the panel works.
5. Verify all tasks in Play Mode before switching to the Android build profile. Simulation is useful for behavior and wiring. It cannot reproduce phone camera permissions, lighting, real tracking quality, or ARCore performance.

## Task 1 · Detect surfaces and update status

**Edit** `ExhibitPlacementController.cs` in **Assets/ARExhibit/Scripts**, methods `Start()` and `UpdateScanningStatus()`.

**Expected behavior** The manager requests horizontal planes, and the status changes when at least one plane is tracked.

**Hints**

- Set `ARPlaneManager.requestedDetectionMode` using `PlaneDetectionMode` from `UnityEngine.XR.ARSubsystems`. The Inspector is already set to Horizontal so you can preview the scene. Set the request in code as part of the exercise.
- Try looping through `planeManager.trackables`. Check `trackingState` and consider ignoring a plane merged into another via `subsumedBy`.
- Call `ui.SetStatus(...)` while scanning. Reserve the status for Task 3 when an anchor is pending, an exhibit exists, or there is a placement error. Polling requires no event subscriptions.

**Verify**

- [ ] On entry, status asks you to scan.
- [ ] When a tinted horizontal surface is tracked, status indicates detection.
- [ ] Returning to scanning after reset updates status again.

## Task 2 · Follow a central AR raycast with the indicator

**Edit** `UpdatePlacementIndicator()` in `ExhibitPlacementController.cs`.

**Expected behavior** The ring follows the detected point under the middle of the Game view. Looking outside every detected polygon hides it.

**Hints**

- Use half of `Screen.width` and `Screen.height`. Pass that point and the existing `hits` list to `ARRaycastManager.Raycast`. Use `TrackableType.PlaneWithinPolygon`.
- Read the nearest hit only when the raycast reports success. A `Pose` stores position and rotation. Move the indicator from that pose and store whether it is valid.
- Hide the indicator and invalidate the pose for a miss, a pending request, or an existing exhibit.

**Verify**

- [ ] The ring lies flat where the center of the view meets the detected plane.
- [ ] It disappears on a miss and reappears on the next hit.
- [ ] Moving the pointer alone leaves the ring at the same position.

## Task 3 · Confirm and anchor one exhibit

**Edit** `ConfirmPlacement()` in `ExhibitPlacementController.cs`.

**Expected behavior** A confirmation on a valid ring creates one anchor with one exhibit as its child. A failure shows a useful status and leaves another attempt possible.

**Hints**

- `Update()` calls `ConfirmPlacement()` once per eligible press. Only accept a valid pose when no exhibit exists and no request is pending. The supplied adapter already rejects UI presses.
- Change the method to `async void` for this input handler. Set `anchorPending` before awaiting and capture the pose and generation in local variables. `await` lets Unity continue updating while the provider finishes. The pending flag keeps repeated presses from starting overlapping requests.
- Use `ARAnchorManager.TryAddAnchorAsync(Pose)`. Check `result.status.IsSuccess()` before reading `result.value`. Release the pending flag in a `finally` block so both success and failure allow future input.
- Instantiate with the anchor transform as parent. Set local position to zero and local rotation to identity, then keep references to the anchor and exhibit. Keep an error visible long enough to read.

**Verify**

- [ ] Clicking far from the ring still places at the ring.
- [ ] Clicking Info or Reset does not confirm placement, and a click on a miss does nothing.
- [ ] After quick repeated presses, the Hierarchy shows exactly one exhibit under an AR anchor.
- [ ] Walking around the simulated scene keeps the exhibit on the table.

## Task 4 · Reset, including while a request is pending

**Edit** `ResetPlacement()` and the code after the await in `ConfirmPlacement()`.

**Expected behavior** Reset removes the exhibit and anchor, clears the valid pose, and allows placement again. Reset during an anchor request cancels its application effect. The provider can still finish that request.

**Hints**

- Increase `placementGeneration` on every reset. Compare it with the generation captured before `await`.
- A stale completion must skip placement and destroy any anchor it successfully returned. Destroy the anchor GameObject so its child exhibit also goes away. AR Foundation requests trackable removal when the anchor is disabled.
- Clear object references, hide the ring and return to scanning. Leave `anchorPending` set for an outstanding request until its own `finally` block runs. That keeps ownership of the flag simple.
- The valid-pose flag describes the latest raycast, the pending flag describes one outstanding operation, and the stored exhibit reference describes a completed placement. There is no separate placed flag.

**Verify**

- [ ] Reset before any placement is safe.
- [ ] Reset after placement removes both objects. You can then place again.
- [ ] If a request finishes after reset, it creates no exhibit and its returned anchor goes away. A very fast simulator may require a breakpoint or temporary delay after the await to observe this path. Remove any debug delay before submitting.

## Build and run on Android

1. In Unity Hub, add **Android Build Support**, **Android SDK & NDK Tools**, and **OpenJDK** to Unity 6000.3.26f1. Use an [ARCore-supported device](https://developers.google.com/ar/devices) with Google Play Services for AR installed or updated. The project targets ARM64 and requires API 25 or higher. The device may have a higher ARCore minimum.
2. On the phone, open **Settings > About phone** and tap **Build number** seven times. In **Developer options**, enable **USB debugging**, connect the phone by USB, and accept its debugging prompt. Menu names vary by device.
3. In Unity, open **File > Build Profiles**, add or select **Android**, and click **Switch Profile**. Verify **ARExhibitLab** is enabled in the scene list.
4. In the Android tab of **Edit > Project Settings > XR Plug-in Management**, verify **Google ARCore** and **Initialize XR on Startup**. Check **Project Validation** on that tab. The desktop provider is separately configured for simulation. The project uses OpenGLES3, IL2CPP, ARM64 and the Built-in Render Pipeline.
5. Choose your phone under **Run Device** and click **Build And Run**. Save the APK outside the project or under `Builds/`. Grant camera permission on first use. If you denied it, grant it in the phone's app settings, then relaunch.
6. Move slowly over a textured, well-lit tabletop. Verify planar tint, the ring, placement, the Info panel and reset on-device.

## Optional extensions

- Use `Physics.Raycast` and the exhibit's collider to select a placed exhibit and open its info. Screen touch coordinates can target this separate interaction. The plane prefab is collider-free. If simulation geometry intercepts the physics ray, give the exhibit its own layer and mask the ray to that layer.
- Drag to rotate the exhibit around its local vertical axis.
- Pinch with two fingers to scale the exhibit. Clamp scale to keep it usable.
- Hide plane **renderers** once placed and show them again after reset.

## Troubleshooting

| Symptom | Check |
| --- | --- |
| Black camera view | Editor: confirm XR Simulation and select an environment. Android: grant camera permission, check ARCore availability, verify the Android provider and inspect the device log. |
| No detected planes | Move and tilt slowly at a visible horizontal surface. Check `ARSession.state`, manager enablement, detection mode and prefab assignment. |
| No valid hits | Aim the screen center inside the visible polygon. Check the raycast mask and stop updating the reticle while pending or placed. |
| Anchor fails | Check the provider is running and the session is tracking. Inspect the returned status or the exception. Look back at a tracked surface and try again. |
| Info works but placement does nothing | Finish Tasks 1–3. Check that your click begins clear of UI and that the ring is visible before clicking. |
| Compile error after editing | Start with the first Console error. Verify the method name, `async`, namespaces and package versions against the README. |

## Submission checklist

- [ ] Complete and label Tasks 1–4 in `ExhibitPlacementController.cs`.
- [ ] Verify the checks above in XR Simulation. Record the device model and result if you tested on Android.
- [ ] Include the Unity project with `Assets`, `Packages`, and `ProjectSettings`. Exclude `Library`, `Temp`, `Logs`, `UserSettings`, and build output.

