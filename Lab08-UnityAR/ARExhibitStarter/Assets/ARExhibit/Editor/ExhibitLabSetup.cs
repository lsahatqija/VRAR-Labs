using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEditor.XR.ARCore;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using Unity.XR.CoreUtils;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR.Management;

public static class ExhibitLabSetup
{
    private const string Root = "Assets/ARExhibit";
    private const string ScenePath = Root + "/Scenes/ARExhibitLab.unity";
    private const string Simulation = "UnityEngine.XR.Simulation.SimulationLoader";
    private const string ARCore = "UnityEngine.XR.ARCore.ARCoreLoader";
    private static readonly Color Ink = new(0.07f, 0.13f, 0.17f, 1);
    private static readonly Color Paper = new(0.95f, 0.98f, 0.97f, 1);

    [MenuItem("Tools/AR Exhibit/Create Starter Scene")]
    public static void Create()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
        {
            Debug.Log("AR Exhibit scene already exists. Open " + ScenePath);
            return;
        }

        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        foreach (var folder in new[] { "Scenes", "Prefabs", "Materials", "Art" })
            if (!AssetDatabase.IsValidFolder(Root + "/" + folder))
                AssetDatabase.CreateFolder(Root, folder);

        ConfigureProject();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var planePrefab = CreatePlane();
        var exhibitPrefab = CreateExhibit();
        var keyLight = new GameObject("Exhibit Key Light", typeof(Light)).GetComponent<Light>();
        keyLight.type = LightType.Directional;
        keyLight.transform.rotation = Quaternion.Euler(48, -35, 0);
        var indicator = (GameObject)PrefabUtility.InstantiatePrefab(CreateIndicator());

        new GameObject("AR Session", typeof(ARSession), typeof(ARInputManager));
        var origin = CreateOrigin();
        var planes = origin.gameObject.AddComponent<ARPlaneManager>();
        planes.requestedDetectionMode = PlaneDetectionMode.Horizontal;
        planes.planePrefab = planePrefab;
        var rays = origin.gameObject.AddComponent<ARRaycastManager>();
        var anchors = origin.gameObject.AddComponent<ARAnchorManager>();

        var controls = new GameObject("Exhibit Placement");
        var input = controls.AddComponent<PlacementInput>();
        var placement = controls.AddComponent<ExhibitPlacementController>();
        var ui = CreateUI(placement);
        Assign(placement, ("planeManager", planes), ("raycastManager", rays),
            ("anchorManager", anchors), ("indicator", indicator),
            ("exhibitPrefab", exhibitPrefab), ("ui", ui), ("input", input));

        if (!EditorSceneManager.SaveScene(scene, ScenePath))
            throw new InvalidOperationException("Could not save the AR Exhibit scene.");

        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Validate();
    }

    private static XROrigin CreateOrigin()
    {
        var origin = new GameObject("XR Origin", typeof(XROrigin)).GetComponent<XROrigin>();
        var offset = new GameObject("Camera Offset");
        offset.transform.SetParent(origin.transform, false);
        var camera = new GameObject("AR Camera", typeof(Camera), typeof(AudioListener),
            typeof(ARCameraManager), typeof(ARCameraBackground), typeof(TrackedPoseDriver));
        camera.transform.SetParent(offset.transform, false);
        camera.tag = "MainCamera";
        origin.CameraFloorOffsetObject = offset;
        origin.Camera = camera.GetComponent<Camera>();
        origin.Camera.clearFlags = CameraClearFlags.Color;
        origin.Camera.backgroundColor = Color.black;
        origin.Camera.nearClipPlane = .05f;
        origin.Camera.farClipPlane = 20f;
        var driver = camera.GetComponent<TrackedPoseDriver>();
        var position = new InputAction("Position", binding: "<XRHMD>/centerEyePosition", expectedControlType: "Vector3");
        position.AddBinding("<HandheldARInputDevice>/devicePosition");
        var rotation = new InputAction("Rotation", binding: "<XRHMD>/centerEyeRotation", expectedControlType: "Quaternion");
        rotation.AddBinding("<HandheldARInputDevice>/deviceRotation");
        driver.positionInput = new InputActionProperty(position);
        driver.rotationInput = new InputActionProperty(rotation);
        return origin;
    }

    private static void ConfigureProject()
    {
        PlayerSettings.productName = "AR Exhibit Lab";
        PlayerSettings.companyName = "VRAR Labs";
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "edu.vrarlabs.arexhibit");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });

        var player = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
        player.FindProperty("activeInputHandler").intValue = 1;
        player.ApplyModifiedPropertiesWithoutUndo();

        if (!EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey, out XRGeneralSettingsPerBuildTarget xr))
        {
            xr = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
            AssetDatabase.CreateAsset(xr, Root + "/XRSettings.asset");
            EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, xr, true);
        }

        ConfigureLoader(xr, BuildTargetGroup.Standalone, Simulation);
        ConfigureLoader(xr, BuildTargetGroup.Android, ARCore);
        var arcore = ARCoreSettings.GetOrCreateSettings();
        arcore.requirement = ARCoreSettings.Requirement.Required;
        arcore.depth = ARCoreSettings.Requirement.Optional;
        EditorUtility.SetDirty(arcore);
        EditorUtility.SetDirty(xr);
    }

    private static void ConfigureLoader(XRGeneralSettingsPerBuildTarget xr, BuildTargetGroup target, string loader)
    {
        if (!xr.HasSettingsForBuildTarget(target))
            xr.CreateDefaultSettingsForBuildTarget(target);
        if (!xr.HasManagerSettingsForBuildTarget(target))
            xr.CreateDefaultManagerSettingsForBuildTarget(target);
        var general = xr.SettingsForBuildTarget(target);
        general.InitManagerOnStart = true;
        EditorUtility.SetDirty(general);
        if (!XRPackageMetadataStore.AssignLoader(xr.ManagerSettingsForBuildTarget(target), loader, target))
            throw new InvalidOperationException("Could not assign " + loader + " for " + target);
    }

    private static GameObject CreatePlane()
    {
        var plane = new GameObject("PlaneVisualization", typeof(ARPlane), typeof(MeshFilter),
            typeof(MeshRenderer), typeof(ARPlaneMeshVisualizer));
        plane.GetComponent<MeshRenderer>().sharedMaterial = Material("PlaneTint", new Color(0.04f, 0.76f, 0.68f, 0.26f),
            "AR Exhibit/Plane Tint");
        return SavePrefab(plane);
    }

    private static GameObject CreateExhibit()
    {
        var root = new GameObject("ExhibitPrefab");
        var basalt = Material("Basalt", new Color(0.11f, 0.22f, 0.25f), "Standard");
        var jade = Material("Jade", new Color(0.12f, 0.75f, 0.57f), "Standard");
        var brass = Material("Brass", new Color(1f, 0.68f, 0.24f), "Standard");
        Primitive(root.transform, "Basalt pedestal", PrimitiveType.Cylinder,
            new Vector3(0, .0275f, 0), new Vector3(.18f, .0275f, .18f), basalt);
        Primitive(root.transform, "Brass collar", PrimitiveType.Cylinder,
            new Vector3(0, .06f, 0), new Vector3(.11f, .005f, .11f), brass);
        Primitive(root.transform, "Jade prism", PrimitiveType.Cube,
            new Vector3(0, .119f, 0), Vector3.one * .075f, jade).localRotation = Quaternion.Euler(27, 36, 22);
        var collider = root.AddComponent<BoxCollider>();
        collider.center = new Vector3(0, .09f, 0);
        collider.size = new Vector3(.18f, .18f, .18f);
        return SavePrefab(root);
    }

    private static Transform Primitive(Transform parent, string name, PrimitiveType type,
        Vector3 position, Vector3 scale, Material material)
    {
        var part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        part.GetComponent<MeshRenderer>().sharedMaterial = material;
        UnityEngine.Object.DestroyImmediate(part.GetComponent<Collider>());
        return part.transform;
    }

    private static GameObject CreateIndicator()
    {
        var ring = new GameObject("PlacementIndicator", typeof(MeshFilter), typeof(MeshRenderer));
        const int segments = 48;
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        for (int i = 0; i < segments; i++)
        {
            float angle = i * Mathf.PI * 2 / segments;
            var direction = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));
            var lift = Vector3.up * .004f;
            vertices.Add(direction * .08f + lift);
            vertices.Add(direction * .098f + lift);
            int a = i * 2;
            int b = (a + 2) % (segments * 2);
            triangles.AddRange(new[] { a, b, a + 1, a + 1, b, b + 1 });
        }
        var mesh = new Mesh { name = "Tabletop Ring" };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        AssetDatabase.CreateAsset(mesh, Root + "/Art/TabletopRing.asset");
        ring.GetComponent<MeshFilter>().sharedMesh = mesh;
        var material = Material("Reticle", new Color(1f, .85f, .24f), "AR Exhibit/Plane Tint");
        material.renderQueue = 3010;
        ring.GetComponent<MeshRenderer>().sharedMaterial = material;
        ring.SetActive(false);
        return SavePrefab(ring);
    }

    private static ExhibitUIController CreateUI(ExhibitPlacementController placement)
    {
        new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(InputSystemUIInputModule));
        var canvas = new GameObject("Exhibit Interface", typeof(Canvas), typeof(UnityEngine.UI.CanvasScaler),
            typeof(UnityEngine.UI.GraphicRaycaster), typeof(ExhibitUIController));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(480, 850);
        scaler.matchWidthOrHeight = 1;
        scaler.screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.Expand;

        var statusArea = Box(canvas.transform, "Status Bar", new Vector2(.5f, 1), new Vector2(420, 62),
            new Vector2(0, -58), Ink, false);
        var status = Label(statusArea.transform, "Status", "Move slowly to scan a surface", 19, Paper);
        var ui = canvas.GetComponent<ExhibitUIController>();
        UnityEventTools.AddPersistentListener(Button(canvas.transform, "Info", new Vector2(.5f, 0),
            new Vector2(-76, 62)).onClick, ui.OpenInfo);
        UnityEventTools.AddPersistentListener(Button(canvas.transform, "Reset", new Vector2(.5f, 0),
            new Vector2(76, 62)).onClick, placement.ResetPlacement);

        var panel = Box(canvas.transform, "Information Panel", new Vector2(.5f, .5f),
            new Vector2(400, 246), Vector2.zero, Paper, true);
        var title = Label(panel.transform, "Title", "", 28, Ink);
        title.fontStyle = FontStyle.Bold;
        title.rectTransform.offsetMin = new Vector2(22, 174);
        title.rectTransform.offsetMax = new Vector2(-22, -17);
        var description = Label(panel.transform, "Description", "", 20, Ink);
        description.rectTransform.offsetMin = new Vector2(25, 72);
        description.rectTransform.offsetMax = new Vector2(-25, -78);
        UnityEventTools.AddPersistentListener(Button(panel.transform, "Close", new Vector2(.5f, 0),
            new Vector2(0, 37)).onClick, ui.CloseInfo);
        panel.SetActive(false);

        var exhibit = ScriptableObject.CreateInstance<ExhibitData>();
        exhibit.title = "The Jade Prism";
        exhibit.description = "A faceted jade form sits above a brass collar and a basalt pedestal. Walk around the exhibit to see how its silhouette changes.";
        AssetDatabase.CreateAsset(exhibit, Root + "/Art/JadePrism.asset");
        Assign(ui, ("exhibit", exhibit), ("panel", panel), ("title", title),
            ("description", description), ("status", status));
        return ui;
    }

    private static GameObject Box(Transform parent, string name, Vector2 anchor, Vector2 size,
        Vector2 position, Color color, bool raycast)
    {
        var box = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Image));
        var rect = (RectTransform)box.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        var image = box.GetComponent<UnityEngine.UI.Image>();
        image.color = color;
        image.raycastTarget = raycast;
        return box;
    }

    private static UnityEngine.UI.Button Button(Transform parent, string label, Vector2 anchor, Vector2 position)
    {
        var box = Box(parent, label, anchor, new Vector2(138, 48), position, Ink, true);
        var button = box.AddComponent<UnityEngine.UI.Button>();
        button.targetGraphic = box.GetComponent<UnityEngine.UI.Image>();
        Label(box.transform, "Label", label, 21, Paper);
        return button;
    }

    private static UnityEngine.UI.Text Label(Transform parent, string name, string value, int size, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Text));
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        var text = go.GetComponent<UnityEngine.UI.Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = color;
        text.raycastTarget = false;
        text.text = value;
        return text;
    }

    private static Material Material(string name, Color color, string shader)
    {
        var material = new Material(Shader.Find(shader)) { color = color };
        AssetDatabase.CreateAsset(material, Root + "/Materials/" + name + ".mat");
        return material;
    }

    private static GameObject SavePrefab(GameObject root)
    {
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, Root + "/Prefabs/" + root.name + ".prefab");
        UnityEngine.Object.DestroyImmediate(root);
        return prefab;
    }

    private static void Assign(UnityEngine.Object target, params (string name, UnityEngine.Object value)[] references)
    {
        var serialized = new SerializedObject(target);
        foreach (var (name, value) in references)
            serialized.FindProperty(name).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    [MenuItem("Tools/AR Exhibit/Validate Starter Scene")]
    public static void Validate()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        var components = scene.GetRootGameObjects().SelectMany(go => go.GetComponentsInChildren<Component>(true)).ToArray();
        Check(!components.Any(component => component == null), "Missing scene scripts");
        Check(components.OfType<ARSession>().Count() == 1, "Expected one AR Session");
        var origin = components.OfType<XROrigin>().Single();
        Check(origin.Camera && origin.Camera.GetComponent<ARCameraBackground>() &&
            origin.Camera.GetComponent<ARCameraManager>() &&
            origin.Camera.GetComponent<UnityEngine.InputSystem.XR.TrackedPoseDriver>(), "Incomplete AR camera");
        var planes = components.OfType<ARPlaneManager>().Single();
        Check(planes.planePrefab && planes.planePrefab.GetComponent<ARPlaneMeshVisualizer>() &&
            !planes.planePrefab.GetComponentInChildren<Collider>(), "Invalid plane prefab");
        var placement = new SerializedObject(components.OfType<ExhibitPlacementController>().Single());
        foreach (var name in new[] { "planeManager", "raycastManager", "anchorManager", "indicator", "exhibitPrefab", "ui", "input" })
            Check(placement.FindProperty(name).objectReferenceValue != null, "Missing placement reference " + name);
        var indicator = (GameObject)placement.FindProperty("indicator").objectReferenceValue;
        Check(!indicator.activeSelf && indicator.GetComponent<MeshFilter>().sharedMesh, "Invalid starting indicator");
        var ui = new SerializedObject(components.OfType<ExhibitUIController>().Single());
        foreach (var name in new[] { "exhibit", "panel", "title", "description", "status" })
            Check(ui.FindProperty(name).objectReferenceValue != null, "Missing UI reference " + name);
        var exhibit = (GameObject)placement.FindProperty("exhibitPrefab").objectReferenceValue;
        Check(exhibit.GetComponent<Collider>() && !exhibit.GetComponentsInChildren<Component>(true).Any(c => c == null),
            "Invalid exhibit prefab");
        var buttons = components.OfType<UnityEngine.UI.Button>().ToDictionary(b => b.name);
        foreach (var (button, method) in new[] { ("Info", "OpenInfo"), ("Close", "CloseInfo"), ("Reset", "ResetPlacement") })
            Check(buttons[button].onClick.GetPersistentTarget(0) && buttons[button].onClick.GetPersistentMethodName(0) == method,
                "Unwired button " + button);
        buttons["Info"].onClick.SetPersistentListenerState(0, UnityEngine.Events.UnityEventCallState.EditorAndRuntime);
        buttons["Info"].onClick.Invoke();
        var panel = (GameObject)ui.FindProperty("panel").objectReferenceValue;
        Check(panel.activeSelf && ((UnityEngine.UI.Text)ui.FindProperty("title").objectReferenceValue).text == "The Jade Prism",
            "Info button did not populate the panel");
        buttons["Close"].onClick.SetPersistentListenerState(0, UnityEngine.Events.UnityEventCallState.EditorAndRuntime);
        buttons["Close"].onClick.Invoke();
        buttons["Info"].onClick.SetPersistentListenerState(0, UnityEngine.Events.UnityEventCallState.RuntimeOnly);
        buttons["Close"].onClick.SetPersistentListenerState(0, UnityEngine.Events.UnityEventCallState.RuntimeOnly);
        Check(!panel.activeSelf, "Close button did not hide the panel");
        Check(EditorBuildSettings.scenes.Any(s => s.enabled && s.path == ScenePath), "Scene absent from build list");
        foreach (var (target, loader) in new[] { (BuildTargetGroup.Standalone, Simulation), (BuildTargetGroup.Android, ARCore) })
        {
            var settings = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(target);
            Check(settings != null && settings.InitManagerOnStart &&
                settings.Manager.activeLoaders.Single().GetType().FullName == loader, "Invalid XR loader for " + target);
        }
        var inputModule = components.OfType<InputSystemUIInputModule>().Single();
        Check(inputModule.actionsAsset && inputModule.point && inputModule.leftClick, "Missing UI input actions");
        Check(PlayerSettings.GetGraphicsAPIs(BuildTarget.Android).SequenceEqual(new[] { GraphicsDeviceType.OpenGLES3 }) &&
            PlayerSettings.GetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android) == ScriptingImplementation.IL2CPP &&
            PlayerSettings.Android.targetArchitectures == AndroidArchitecture.ARM64 &&
            PlayerSettings.Android.minSdkVersion >= AndroidSdkVersions.AndroidApiLevel25 &&
            ARCoreSettings.currentSettings && ARCoreSettings.currentSettings.requirement == ARCoreSettings.Requirement.Required,
            "Unexpected Android player settings");
        Debug.Log("AR Exhibit checks passed: scene, prefabs, UI input and events, XR loaders and Android player settings.");
        if (scene != EditorSceneManager.GetActiveScene())
            EditorSceneManager.CloseScene(scene, true);
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
