# Lab 11 — Building a VR Interaction Room

This 90-minute practice lab uses a two-battery puzzle to explore XR interaction events and feedback. **There is no submission.** Work in the four student scripts under Assets/Scripts. The scene, input actions, prefabs and Inspector references are supplied.

## Open the workshop

1. Extract the ZIP. In Unity Hub, add the extracted **Starter** folder and use **Unity 6000.3.26f1 (6.3 LTS)**.
2. Let Package Manager resolve the pinned packages on first open. Open **Assets → Scenes → Workshop** and enter Play Mode. Use the Windows Standalone target for Quest Link.
3. Keep the supplied sample assets and their .meta files in place to preserve the scene's input and controller links.

| Package | Version |
| --- | --- |
| XR Interaction Toolkit | 3.2.2 |
| OpenXR Plugin | 1.15.1 |
| Input System | 1.14.2 |
| XR Plug-in Management | 4.5.3 |
| Universal Render Pipeline | 17.3.0 |

## Desktop simulator

The project opens in **desktop mode**. The scene's **Desktop Simulator** is active and **Initialize XR on Startup** is off. Click the Game view after entering Play Mode.

| Input | Action |
| --- | --- |
| **W A S D** | Move the current simulated device. In the starting FPS mode this moves the head and controllers together. |
| **Q / E** | Move the selected device down / up. |
| **Arrow keys** or **hold right mouse and move** | Aim the current device. With right mouse held, the wheel moves it forward or back. |
| **[ / ]** | Manipulate the left / right controller. **Tab** cycles FPS and device modes. **H** selects head-only manipulation. |
| **Hold G / Shift+G** | Hold the right / left grip. Keep the same hand selected for the whole action and release G to let go. |
| **9**, then hold **I** | Select the primary thumbstick axis, then push the right thumbstick forward. Aim down at a teal pad and release **I** to teleport. Hold **Shift** through the thumbstick action to use the left controller. |
| **J / L** | Push the right thumbstick left / right for snap turn. |
| **R** | Reset controller poses relative to the head. |

Point a controller at a battery or the unlocked switch and grip. The grab ray reaches **3.5 m**, and close grabs also have a **22 cm** detection radius. Use teleportation to reposition in the room, then aim with your controller close to your body. For desktop aiming, press the desired bracket and use the arrow keys or right-mouse look.

**Reset the room** by poking the orange **RESET** button to the right of the main switch or pointing at it and gripping. It reloads the workshop with both batteries back on their benches, the switch locked at the top, and the light off.

## Quest 2 via Quest Link

1. Stop Play Mode. Disable the entire **Desktop Simulator** object in the Hierarchy.
2. Open **Edit → Project Settings → XR Plug-in Management**. On the desktop tab, enable **Initialize XR on Startup**. **OpenXR** and the **Oculus Touch Controller Profile** are already configured.
3. In the Meta Quest Link PC app, set Meta Quest Link as the active OpenXR runtime. Connect the headset, enter Quest Link, and press Play in Unity. Grip grabs or releases. Push the thumbstick forward to aim and let it return to center to teleport.
4. To return to desktop mode, stop Play, turn startup initialization off, and re-enable **Desktop Simulator**.

## Scene hierarchy

| Root | What to inspect |
| --- | --- |
| **XR Origin (XR Rig)** | Unity's Starter Assets rig with tracked head and controllers, two near/far interactors, thumbstick teleport rays, snap turn, and a teleportation provider. Each near/far interactor has its own prompt objects. |
| **XR Interaction Manager** / **Desktop Simulator** | Toolkit interaction coordination and simulated device input. |
| **Workshop shell** / **Workstations** | Collidable room and benches, ambient lighting, and fixed props. One Unity unit represents one meter. |
| **Teleport pads** | Five teal floor destinations. Table and wall colliders are outside the teleport interaction mask. |
| **Power puzzle** | Two batteries, two labeled receptors, the vertical switch, reset button, chevrons, and the initially disabled target light. |

## Lab tasks

| Task | Script and TODO | Expected result | Hint |
| --- | --- | --- | --- |
| Hand feedback · 20 min | HandFeedback.cs, TODO 1 in LateUpdate | Each hand shows Grab, Release, or neither. | Selection takes priority. Ask the manager about each valid target's selection eligibility. |
| Chevron feedback · 15 min | ChevronFeedback.cs, TODO 2 in LateUpdate | Blue for a free, hand-grabbable object and magenta when unavailable. The chevron follows it. | Read HandGrabEnabled and selection state. Use a world-space height offset. |
| Receptor logic · 25 min | BatteryReceptor.cs, TODO 3 in OnSelectEntered and a CanSelect override | Each receptor records one battery, then retains it and prevents hands taking it. | Combine occupancy with base.CanSelect. Keep the current selection eligible. |
| Puzzle logic · 10 min | PowerPuzzle.cs, TODO 4 in Update | One battery leaves the switch locked. Two unlock it and its chevron updates. | Both receptors expose IsOccupied. Write the result to the handle's shared permission. |
| Light logic · 10 min | PowerPuzzle.cs, TODO 5 in Update | Pulling to 90% travel after unlocking turns the light on. Returning to the top 5% turns it off. | Compare SwitchTravel.Value against both thresholds and keep the light state between them. |

Use the remaining 10 minutes for the checklist. The starter can grab and temporarily seat batteries. The prompts, live chevrons, recorded occupancy, hand lockout, switch unlock and light control are the student exercises. The switch remains locked until TODO 4 is implemented.

### Socket and switch contract

- Hands can interact with batteries and the switch. Sockets have only the battery mask. Batteries use **Single** select. The 3.2.2 socket permits a new selection only while both the socket and the candidate are unselected. Move the held battery into the trigger and **release grip**. The socket then selects it and snaps its static attachment pose to **Seated battery pose**. A second socket cannot select an already selected battery.
- **HandGrabbable.HandGrabEnabled** is the authoritative hand permission. Its overrides apply it to hands and preserve socket eligibility. Keep the battery interactable, Rigidbody, and colliders active while the socket holds it. The starter permits a hand to retrieve a seated battery until you set this permission to false.
- **SwitchTravel** constrains the handle to a 28 cm vertical rail, preserves its rotation, and exposes 0 at the top and 1 at the bottom. The initial hand permission is false. Use that permission to unlock the switch and drive its feedback. The light should stay on while the handle is down. Returning the handle to the top 5% should turn it off. The orange RESET button reloads the scene.

## Test and troubleshoot

- Teleport to each workstation. Aim at a tabletop, wall and teal pad to compare invalid and valid destinations.
- Move near two eligible objects. Grab one while the other hand is free, then release it. Check that the prompts update independently, including when a candidate becomes unavailable.
- Bring a battery into a receptor's guides and release inside the trigger. Confirm it snaps in, turns magenta and cannot be taken again. Try another battery in the occupied receptor. The switch should stay locked until the other receptor accepts a battery.
- Pull the unlocked handle to the bottom and return it up. The light should come on at the bottom and go off at the top. Press RESET and confirm both batteries are back on their benches.
- **Missing XR input** · Verify the mode above, the desktop target, the active OpenXR runtime, and the Oculus Touch profile. Click the Game view for desktop input.
- **Teleport ray missing** · Use the primary axis (**9**, then **I**) and aim down. Release over a teal pad. Grip can cancel aiming.
- **Socket does not seat** · Release grip while the battery body is inside the guides. If a seated battery drops after TODO 3, check that your occupancy rule still accepts that same selection.
- **Headset and simulator conflict** · Disable the simulator's whole root before headset Play Mode. In desktop mode keep XR startup initialization off.

Official documentation for the included components and samples. [Starter Assets](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@3.2/manual/samples-starter-assets.html) · [XR Interaction Simulator](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@3.2/manual/xr-interaction-simulator.html) · [OpenXR Plugin](https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.15/manual/index.html)


