# Instructor copy

Keep this directory separate from the student ZIP. The four scripts in **Solution** complete the five TODOs. They keep the student script names and serialized field names, so they can reuse the scene's existing references.

## Reproduce the checks

1. Make a disposable copy of the Starter project. For the full-flow run, overwrite the four matching files under Assets/Scripts with copies from Solution. Preserve the project's existing .meta files.
2. In the disposable copy, create Assets/Editor and copy WorkshopChecks.cs into it. The checker assumes desktop simulator mode.
3. Run Unity 6000.3.26f1 in batch mode with the flags below, substituting the paths. Use WorkshopChecks.Starter with an untouched copy or WorkshopChecks.Solution with the completed scripts. The checker enters Play Mode and exits with a status code.

```powershell
& '<Unity.exe>' -batchmode -nographics -projectPath '<disposable Starter>' -executeMethod WorkshopChecks.Solution -logFile '<output.log>'
```

The check drives simulated input and exercises the workshop interactions in the saved scene. Quest Link still needs a run with a connected headset.

## Validation performed

Unity 6000.3.26f1 resolved and compiled the starter. The simulator smoke check passed for keyboard-driven head tracking, both controllers, floor teleportation, near grabs, socket attachment after release, and clamped switch travel. With the solution applied, the check also passed both independent hand prompts, chevron updates, single-occupancy enforcement, the seated battery hand lock, two-battery switch unlock, and the light turning off when the switch returned to the top. The revised checker also verified ray grabs at 1.2 m, remote switch travel, and reloading the workshop from the reset button using both a ray grip and a direct poke.

Batch Play Mode emitted a Unity Search indexing exception during startup and the simulated controllers reported unavailable haptic capabilities. The checks completed. The final student project compiled in a separate batch launch with the checker removed. Physical Quest Link tracking and haptics remain unverified.
