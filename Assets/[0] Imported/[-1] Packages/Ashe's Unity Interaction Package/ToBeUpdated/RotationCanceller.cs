using NaughtyAttributes;
using UnityEngine;

[ExecuteAlways]
public class RotationCanceller : MonoBehaviour
{
    [Button] void Update(){ transform.rotation = Quaternion.identity; }
    [Button] void LateUpdate(){ transform.rotation = Quaternion.identity; }
}