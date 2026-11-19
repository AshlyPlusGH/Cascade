using UnityEngine;

namespace Shadowhulk
{
    public class MOUSE_ClampedToNodeBorders : MonoBehaviour
    {
        [SerializeField] private CircleCollider2D nodeBorders;

        public static MOUSE_ClampedToNodeBorders instance => FindAnyObjectByType<MOUSE_ClampedToNodeBorders>();
        public static Vector2 position => instance.transform.position;

        void Reset(){ if (!nodeBorders) nodeBorders = FindAnyObjectByType<CircleCollider2D>(); }

        public void Update()
        {
            transform.position = nodeBorders.ClosestPoint(MouseOperations.mousePositionWorld);
        }
    }
}