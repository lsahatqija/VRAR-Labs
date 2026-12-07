# AR Exhibit Lab

A 90-minute Unity lab. Build the AR placement logic for a miniature tabletop exhibit using AR Foundation. The starter includes a configured scene, exhibit and reticle prefabs, plane visualization, input, and working Info and Close controls.

## Open the starter

1. Extract the entire zip. In Unity Hub, choose **Add > Add project from disk** and select the `ARExhibitStarter` folder containing `Assets`, `Packages` and `ProjectSettings`.
2. Open with **Unity 6000.3.26f1 (Unity 6.3 LTS)**. Allow the Package Manager to resolve packages on first import.
3. Open `Assets/ARExhibit/Scenes/ARExhibitLab.unity` in the Project window. It is already in the build scene list.
4. Read the [student instructions](Assets/ARExhibit/Documentation/StudentInstructions.md).

Use **Tools > AR Exhibit > Validate Starter Scene** for an Inspector wiring check. The **Create Starter Scene** command is a recovery tool for a missing scene. The project already contains the Unity-generated scene and prefabs.

## Versions and configuration

| Component | Version or setting |
| --- | --- |
| Unity Editor | 6000.3.26f1 |
| AR Foundation and Google ARCore XR Plug-in | 6.2.1 each |
| XR Plug-in Management | 4.5.3 |
| Input System and uGUI | 1.14.2 and 2.0.0 |
| Rendering | Built-in Render Pipeline |
| Editor | XR Simulation, supplied by AR Foundation |
| Android | ARCore required, OpenGLES3, ARM64, IL2CPP, minimum API 25 |

The lecture's `TryAddAnchorAsync(Pose)` API applies directly. It returns `Awaitable<Result<ARAnchor>>`. Check `result.status.IsSuccess()` before accessing `result.value`. The included package lock records transitive dependencies.

In Editor Play Mode, select the package's **DefaultSimulationEnvironment**. It includes a table and floor and is available on package import. The Input System handles left mouse presses in the Editor and primary touchscreen presses on Android. The adapter uses the press coordinates only to reject UI interactions. The student raycast uses the screen center.

## Before implementing the TODOs

You can inspect detected planes and open and close the Info panel. The plane manager has an Inspector default of Horizontal for this preview. Status updates, the placement reticle, anchored placement, and reset cleanup are the four student tasks. Android builds and device tracking require the additional setup in the student guide.

