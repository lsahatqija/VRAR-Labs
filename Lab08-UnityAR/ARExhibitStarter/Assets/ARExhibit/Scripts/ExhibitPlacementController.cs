using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public sealed class ExhibitPlacementController : MonoBehaviour
{
    [SerializeField] private ARPlaneManager planeManager;
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private ARAnchorManager anchorManager;
    [SerializeField] private GameObject indicator;
    [SerializeField] private GameObject exhibitPrefab;
    [SerializeField] private ExhibitUIController ui;
    [SerializeField] private PlacementInput input;

    private readonly List<ARRaycastHit> hits = new();
    private Pose placementPose;
    private bool hasPlacementPose;
    private ARAnchor currentAnchor;
    private GameObject currentExhibit;

    // An outstanding request owns this flag until its finally block.
    private bool anchorPending;
    // A reset changes this number, making earlier requests stale.
    private int placementGeneration;

    private void Start()
    {
        // TASK 1: Request PlaneDetectionMode.Horizontal on the plane manager.
    }

    private void Update()
    {
        UpdateScanningStatus();
        UpdatePlacementIndicator();
        if (input.WasConfirmationPressed())
            ConfirmPlacement();
    }

    private void UpdateScanningStatus()
    {
        // TASK 1: While scanning, query planeManager.trackables and update status.
        // Avoid overwriting the pending/placed status or a placement error every frame.
    }

    private void UpdatePlacementIndicator()
    {
        // TASK 2: Raycast from the screen center against PlaneWithinPolygon.
        // Reuse hits, remember the first valid pose and move/show the indicator.
        // Otherwise invalidate the pose and hide the indicator. Skip while pending or placed.
    }

    private void ConfirmPlacement()
    {
        // TASK 3: Change this method to async void because Update calls it as an input handler.
        // Guard against invalid pose, pending request or existing exhibit.
        // The input adapter already filters UI presses.
        // Mark the request pending before the await. Capture pose and generation in locals.
        // Await TryAddAnchorAsync(pose), check result.status.IsSuccess(), and use result.value.
        // Parent the prefab to the anchor with local position zero and rotation identity.
        // Report a failure through ui.SetStatus and clear pending in finally.
        // TASK 4: After await, discard stale results and destroy any anchor they returned.
    }

    public void ResetPlacement()
    {
        // TASK 4: Increment the generation, remove the current anchor and its child exhibit,
        // clear scene references and invalidate the pose. Leave an in-flight request pending
        // until its completion handler can dispose of any late anchor.
    }
}
