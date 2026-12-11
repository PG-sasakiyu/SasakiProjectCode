using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class MousePosition : MonoBehaviour
{
    [SerializeField]
    private Camera m_mainCamera = null;

    [SerializeField]
    private ControllerManager m_controllerManager = null;


    public void InitializeCamera()
    {
        m_mainCamera = Camera.main;
    }

    public Vector3 CurrentMousePosition()
    {
        if(m_mainCamera == null)
        {
            InitializeCamera(); 
        }
        if (Mouse.current != null)
        {
            Vector2 screenPos = Mouse.current.position.ReadValue(); 
            Vector3 worldPos = m_mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10.0f));

            var ray = m_mainCamera.ScreenPointToRay(worldPos);
            var raycastHitList = Physics.RaycastAll(ray).ToList();
            if (raycastHitList.Any())
            {
                var distance = Vector3.Distance(m_mainCamera.transform.position, raycastHitList.First().point);
                var mousePosition = new Vector3(worldPos.x, worldPos.y, distance);

                mousePosition.z = 0.0f;
                return mousePosition;
            }
        }
        return Vector3.zero;
    }
}
