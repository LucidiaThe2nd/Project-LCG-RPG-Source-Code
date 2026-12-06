using System.Collections.Generic;
using UnityEngine;

public interface IInteractable
{
    // Unity properties
    Transform transform { get; }
    GameObject gameObject { get; }

    string ObjectName { get; }
    string ActionText { get; }

    bool IsInteractable { get; }

    Vector3 ObjectTopEdge { get; }
    Vector3 ObjectBottomEdge { get; }
    Vector3 ObjectLeftEdge { get; }
    Vector3 ObjectRightEdge { get; }
    Vector3 ObjectForwardEdge { get; }
    Vector3 ObjectBackEdge { get; }
    Vector3 ObjectCenter { get; }

    void Interact(IPlayer player);
}