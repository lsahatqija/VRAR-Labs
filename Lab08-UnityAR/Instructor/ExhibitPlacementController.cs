using System;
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
    private bool anchorPending;
    private int placementGeneration;
    private string placementError;

    private void Start()
    {
        // TASK 1
        planeManager.requestedDetectionMode = PlaneDetectionMode.Horizontal;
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
        // TASK 1: Pending and placed states own the status label until they end.
        if (anchorPending || currentExhibit)
            return;

        if (placementError != null)
        {
            ui.SetStatus(placementError);
            return;
        }

        foreach (var plane in planeManager.trackables)
        {
            if (plane.trackingState == TrackingState.Tracking && plane.subsumedBy == null)
            {
                ui.SetStatus("Surface detected. Aim at it and tap to place.");
                return;
            }
        }

        ui.SetStatus("Move slowly to scan a surface.");
    }

    private void UpdatePlacementIndicator()
    {
        // TASK 2
        var center = new Vector2(Screen.width * .5f, Screen.height * .5f);
        hasPlacementPose = !anchorPending && !currentExhibit &&
            raycastManager.Raycast(center, hits, TrackableType.PlaneWithinPolygon);

        if (hasPlacementPose)
        {
            placementPose = hits[0].pose;
            indicator.transform.SetPositionAndRotation(placementPose.position, placementPose.rotation);
        }

        indicator.SetActive(hasPlacementPose);
    }

    private async void ConfirmPlacement()
    {
        // TASK 3: Update only calls this for a press away from UI.
        if (!hasPlacementPose || currentExhibit || anchorPending)
            return;

        int requestGeneration = placementGeneration;
        Pose requestedPose = placementPose;
        anchorPending = true;
        placementError = null;
        hasPlacementPose = false;
        indicator.SetActive(false);
        ui.SetStatus("Creating an anchor…");

        try
        {
            var result = await anchorManager.TryAddAnchorAsync(requestedPose);
            var anchor = result.status.IsSuccess() ? result.value : null;

            // TASK 4: A reset invalidates the request, even if the provider later succeeds.
            if (!this || requestGeneration != placementGeneration)
            {
                if (anchor)
                    Destroy(anchor.gameObject);
                return;
            }

            if (!anchor)
            {
                placementError = "Anchor creation failed. Aim at a tracked surface and try again.";
                ui.SetStatus(placementError);
                return;
            }

            currentAnchor = anchor;
            currentExhibit = Instantiate(exhibitPrefab, anchor.transform, false);
            currentExhibit.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            ui.SetStatus("Exhibit placed. Open Info or reset to place again.");
        }
        catch (Exception exception)
        {
            if (this && requestGeneration == placementGeneration)
            {
                if (currentAnchor)
                    Destroy(currentAnchor.gameObject);
                currentAnchor = null;
                currentExhibit = null;
                placementError = "Could not place the exhibit. Try again.";
                ui.SetStatus(placementError);
                Debug.LogException(exception, this);
            }
        }
        finally
        {
            // A reset does not release this request's slot. Only its completion does.
            anchorPending = false;
        }
    }

    public void ResetPlacement()
    {
        // TASK 4: ARAnchor.OnDisable requests removal of the native trackable.
        placementGeneration++;
        if (currentAnchor)
            Destroy(currentAnchor.gameObject);
        currentAnchor = null;
        currentExhibit = null;
        hasPlacementPose = false;
        placementError = null;
        indicator.SetActive(false);
        ui.CloseInfo();
        ui.SetStatus(anchorPending ? "Resetting. Waiting for the earlier request…" : "Move slowly to scan a surface.");
    }
}

