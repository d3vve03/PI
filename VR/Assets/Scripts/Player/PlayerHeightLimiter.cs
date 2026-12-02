using Unity.XR.CoreUtils;
using UnityEngine;

namespace MuseumGame.Player
{
    [RequireComponent(typeof(XROrigin))]
    public class PlayerHeightLimiter : MonoBehaviour
    {
        [Header("Height Limit")]
        [Min(0.5f)]
        public float maxEyeHeight = 1.8f;

        [Tooltip("How quickly the camera offset adapts when the player's height changes.")]
        [Min(0f)]
        public float adjustmentSpeed = 12f;

        private XROrigin xrOrigin;
        private float baseOffsetY;
        private bool initialized;

        private void Awake()
        {
            xrOrigin = GetComponent<XROrigin>();
            CacheBaseOffset();
        }

        private void Start()
        {
            CacheBaseOffset();
        }

        private void LateUpdate()
        {
            if (xrOrigin == null || xrOrigin.Camera == null)
                return;

            if (!initialized)
                CacheBaseOffset();

            Transform offsetTransform = GetOffsetTransform();
            if (offsetTransform == null)
                return;

            float cameraY = xrOrigin.CameraInOriginSpacePos.y;
            if (cameraY <= 0.01f)
                return;

            float targetOffsetY = baseOffsetY + Mathf.Min(0f, maxEyeHeight - cameraY);
            Vector3 localPosition = offsetTransform.localPosition;
            float nextOffsetY = adjustmentSpeed <= 0f || !Application.isPlaying
                ? targetOffsetY
                : Mathf.Lerp(localPosition.y, targetOffsetY, Time.deltaTime * adjustmentSpeed);

            if (Mathf.Abs(localPosition.y - nextOffsetY) <= 0.0001f)
                return;

            localPosition.y = nextOffsetY;
            offsetTransform.localPosition = localPosition;
        }

        private void CacheBaseOffset()
        {
            Transform offsetTransform = GetOffsetTransform();
            if (offsetTransform == null)
                return;

            baseOffsetY = offsetTransform.localPosition.y;
            initialized = true;
        }

        private Transform GetOffsetTransform()
        {
            if (xrOrigin == null)
                return null;

            if (xrOrigin.CameraFloorOffsetObject != null)
                return xrOrigin.CameraFloorOffsetObject.transform;

            if (xrOrigin.Camera != null && xrOrigin.Camera.transform.parent != null)
                return xrOrigin.Camera.transform.parent;

            return null;
        }
    }
}
