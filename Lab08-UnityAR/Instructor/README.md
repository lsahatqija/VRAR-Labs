# AR Exhibit Lab · Instructor materials

Keep this folder separate from the student project and distribute only `ARExhibitStarter.zip` to students.

## Use the solution

Make a separate copy of the starter project. With Unity closed, replace `Assets/ARExhibit/Scripts/ExhibitPlacementController.cs` in that copy with the file in this folder. Keep the existing `.cs.meta` file so the scene continues to reference the same script asset. Open the copy with Unity Hub.

| TODO | Proposed implementation |
| --- | --- |
| 1 · Detection and status | `Start` sets `PlaneDetectionMode.Horizontal`. `UpdateScanningStatus` polls tracked, non-subsumed planes and keeps pending, placed, and error messages visible. |
| 2 · Indicator | `UpdatePlacementIndicator` raycasts from half the screen dimensions using `PlaneWithinPolygon`. It reuses the hit list, caches the closest hit pose, and hides the ring on a miss or while placement is blocked. |
| 3 · Placement | The press adapter filters UI; `ConfirmPlacement` requires a current pose and a free request slot. It saves the pose and generation, awaits the anchor, checks status, parents the exhibit, and releases the slot in `finally`. |
| 4 · Reset | `ResetPlacement` increments the generation, destroys the anchor and its child, and clears local state. A request that wakes up with an older generation destroys its returned anchor before exiting. The outstanding operation retains the request slot until it completes. |

The solution polls planes, so there are no plane-change listeners to remove. The UI is updated by the controller on Unity's main thread. The exhibit reference determines whether placement has finished.

## Verify the starter

1. Open a fresh extraction and wait for packages to resolve. Open `Assets/ARExhibit/Scenes/ARExhibitLab.unity` and run **Tools > AR Exhibit > Validate Starter Scene**. Verify compilation and inspect the Console.
2. Under **Edit > Project Settings > XR Plug-in Management**, check XR Simulation on desktop and Google ARCore on Android. Open **Window > XR > AR Foundation > XR Environment**, select **DefaultSimulationEnvironment**, then enter Play Mode.
3. Scan the tabletop or floor. Check the tinted plane mesh. Open Info, confirm the title and description, and close it. Confirm the ring remains hidden and pressing away from UI places nothing. Reset should call the stub and produce no exhibit.
4. For an Android build, install Android Build Support with its SDK, NDK and OpenJDK, switch to Android, run **XR Plug-in Management > Project Validation**, and follow the student device checklist.

## Verify the solution

1. In the instructor copy, point the camera at a tinted tabletop. Confirm the status changes and the ring follows the screen center. Aim off the plane and check that the ring disappears.
2. Aim again and click Info, then Close. Verify neither click places an exhibit. Click away from the ring and confirm the exhibit appears at the ring as the anchor's sole child, with local position zero and rotation identity.
3. Confirm again and check that no duplicate is created. Reset twice, then place once more and check that the previous anchor and exhibit were removed.
4. Exercise the late-result path by temporarily inserting `await Awaitable.WaitForSecondsAsync(2f);` immediately after awaiting the anchor and before checking the captured generation. Start placement, then immediately click Reset. The ring must remain hidden until the operation finishes, no exhibit should appear, and any returned anchor should be removed. Verify the next placement works, then remove the delay.
5. With Android Build Support and a supported phone, repeat the flow on-device, including camera permission and tabletop tracking.

## Toolchain

Unity 6.3 LTS **6000.3.26f1**, AR Foundation and Google ARCore **6.2.1**, XR Plug-in Management **4.5.3**, and Input System **1.14.2**. XR Simulation ships with AR Foundation. The project uses the Built-in Render Pipeline and uGUI **2.0.0**. The local package source confirms `Awaitable<Result<ARAnchor>> TryAddAnchorAsync(Pose)` and `result.status.IsSuccess()`, matching the lecture. For Unity's supported simulation workflow, see the [AR Foundation 6.2 simulation guide](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@6.2/manual/xr-simulation/simulation-getting-started.html).


## Verification on the lab workstation

- The starter compiled and passed the scene, prefab, UI wiring, XR loader, and Android player settings checks in Unity batch mode.
- The starter Play Mode smoke test used the default simulation environment and passed plane mesh generation and the Info and Close callbacks. The indicator stayed hidden and the exhibit was absent.
- The isolated solution Play Mode test passed center-screen hit, anchored placement, reset, and a second placement. A second run added a temporary delay after the anchor result and confirmed that resetting discarded the stale anchor. The delivered solution contains no delay.
- The Play Mode tests called the placement handler directly after batch mode failed to expose an injected click to the adapter. Verify mouse input and UI press rejection interactively using the checklist above.
- Android settings were checked in the Editor. Android Build Support was absent from this Editor installation, so no Android player build or physical-device test was performed.
