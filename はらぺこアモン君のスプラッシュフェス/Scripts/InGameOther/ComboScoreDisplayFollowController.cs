using UnityEngine;

internal sealed class ComboScoreDisplayFollowController
{
    private readonly Transform m_transform;
    private readonly Vector3 m_baseScale;
    private readonly Vector3 m_baseOffset;
    private readonly bool m_adjustScaleByZoom;
    private readonly float m_referenceZoom;
    private readonly bool m_adjustOffsetByZoom;

    public ComboScoreDisplayFollowController(Transform transform, Vector3 baseScale, Vector3 baseOffset, bool adjustScaleByZoom, float referenceZoom, bool adjustOffsetByZoom)
    {
        m_transform = transform;
        m_baseScale = baseScale;
        m_baseOffset = baseOffset;
        m_adjustScaleByZoom = adjustScaleByZoom;
        m_referenceZoom = referenceZoom;
        m_adjustOffsetByZoom = adjustOffsetByZoom;
    }

    public Camera UpdateFollow(Transform target, Camera targetCamera, bool isBlinking, Vector3 blinkOffset, Vector3 baseBlinkOffset)
    {
        if (target == null)
        {
            return targetCamera;
        }

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        Vector3 offset = m_baseOffset;
        Vector3 resolvedBlinkOffset = blinkOffset;

        if (m_adjustScaleByZoom && targetCamera != null)
        {
            float referenceZoom = Mathf.Max(0.01f, m_referenceZoom);
            float cameraDistance = Mathf.Abs(targetCamera.transform.position.z);
            float scaleFactor = cameraDistance / referenceZoom;

            m_transform.localScale = m_baseScale * scaleFactor;

            if (m_adjustOffsetByZoom)
            {
                offset = m_baseOffset * scaleFactor;
                resolvedBlinkOffset = baseBlinkOffset * scaleFactor;
            }
        }
        else
        {
            m_transform.localScale = m_baseScale;
            if (m_adjustOffsetByZoom)
            {
                offset = m_baseOffset;
                resolvedBlinkOffset = baseBlinkOffset;
            }
        }

        if (isBlinking)
        {
            offset += resolvedBlinkOffset;
        }

        m_transform.position = target.position + offset;
        return targetCamera;
    }
}
