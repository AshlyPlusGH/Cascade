using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MouseOperations
{
    static bool debug = false;

    public static Vector3 mousePositionWorld => GetMousePositionWorld();

    public static GameObject GetGameObjectUnderMouse([DefaultValue("Physics2D.DefaultRaycastLayers")] int layerMask = -5)
    {
        GameObject toReturn = null;
        
        // Cast a zero-distance ray at that exact point
        RaycastHit2D hit = Physics2D.Raycast(mousePositionWorld, Vector2.zero,Mathf.Infinity,layerMask);
        
        if (hit.collider != null) toReturn = hit.collider.gameObject;

            if (debug) Debug.Log("Hovering over 2D object: " + toReturn?.name);
        return toReturn;
    }

    public static GameObject GetUIGameObjectUnderMouse()
    {
        GameObject toReturn = null;

        List<RaycastResult> totalResults = new List<RaycastResult>();

        foreach (var raycaster in Object.FindObjectsByType<GraphicRaycaster>())
        {
                if (debug) Debug.Log("Checking Raycaster: " + raycaster?.name);
            List<RaycastResult> results = new List<RaycastResult>();
            PointerEventData ped = new PointerEventData(null);
                ped.position = Input.mousePosition;
            raycaster.Raycast(ped, results);

                if (debug) Debug.Log($"{raycaster?.name} has {results.Count} results!");
            totalResults.AddRange(results);
                if (debug) Debug.Log($"Total has {totalResults.Count} results!");
        }

                if (debug) Debug.Log("Results: " + totalResults.Count);
        if (totalResults.Count > 0){ toReturn = totalResults[0].gameObject; }
            if (debug) Debug.Log("Hovering over UI object: " + toReturn?.name);
        return toReturn;
    }

    public static GameObject[] GetGameObjectsWithTriggerCollidersUnderMouse<T>(bool requireComponent = true)
        where T : UnityEngine.Component
    {
            if (!IsValid(Input.mousePosition)) return null;
        Collider2D[] hits = Physics2D.OverlapPointAll(mousePositionWorld);
        List<GameObject> results = new List<GameObject>();

        foreach (var c in hits)
        {
            if (!c.isTrigger)
                continue;

            if (!requireComponent || c.GetComponent<T>() != null)
                results.Add(c.gameObject);
        }

        return results.ToArray();
    }

    public static GameObject[] GetGameObjectsWithTriggerCollidersUnderMouse()
    {
            if (!IsValid(Input.mousePosition)) return null;
        Collider2D[] hits = Physics2D.OverlapPointAll(mousePositionWorld);

        var results = new List<GameObject>();
        foreach (var c in hits)
        {
            if (c.isTrigger)
                results.Add(c.gameObject);
        }

        return results.ToArray();
    }

    public static Vector3 GetMousePositionWorld()
    {
            Camera camera = Camera.main;
            if (camera == null) camera = Object.FindAnyObjectByType<Camera>();
                if (camera == null){ Debug.Log("No Camera found in Scene"); return Vector3.zero; }
        return Camera.main.ScreenToWorldPoint(Input.mousePosition);
    }

    public static float GetAngleToMouse(Vector2 sourcePosition)
    {
        float toReturn;

        Vector2 direction = (Vector2)mousePositionWorld - sourcePosition;
        toReturn = (Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg) - 90;

        return toReturn;
    }

    public static bool IsMousePositionValid(){ return IsValid(Input.mousePosition); }

    private static bool IsValid(Vector3 v){ return !(float.IsNaN(v.x) || float.IsNaN(v.y) || float.IsNaN(v.z) || float.IsInfinity(v.x) || float.IsInfinity(v.y) || float.IsInfinity(v.z)); }
}