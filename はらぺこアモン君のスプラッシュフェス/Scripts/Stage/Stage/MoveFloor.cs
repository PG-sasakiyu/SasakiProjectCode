using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MoveFloor : MonoBehaviour
{
    [SerializeField] private float moveSpeedX = 1.0f;
    [SerializeField] private float moveSpeedY = 1.0f;
    [SerializeField] private float returnSpeed = 0.5f;
    [SerializeField] private float isXMax = 10.0f;
    [SerializeField] private float isYMax = 10.0f;
    [SerializeField] private float isXMin = -10.0f;
    [SerializeField] private float isYMin = -10.0f;
    [SerializeField] private List<Windmill> windmills;

    public GameObject Floor;
    private Rigidbody floorRb;
    private Vector3 startPosition;
    SoundManager soundManager;

    void Start()　//単独で動作するためスケジューラーに登録しない
    {
        if (Floor != null)
        {
            startPosition = Floor.transform.position;
            floorRb = Floor.GetComponent<Rigidbody>();
        }
        soundManager = FindAnyObjectByType<SoundManager>();
    }

    void Update()
    {
        if (Floor == null || floorRb == null || windmills == null || windmills.Count == 0) return;

        Vector3 pos = Floor.transform.position;
        bool withinX = pos.x >= isXMin && pos.x <= isXMax;
        bool withinY = pos.y >= isYMin && pos.y <= isYMax;

        bool anyMovingAndTouchingWater = windmills.Any(w => w.IsMoveWindmill || w.IsTouchingWater);
        bool allNotTouchingWater = windmills.All(w => !w.IsTouchingWater);
        bool allInGracePeriod = windmills.All(w => w.IsInGracePeriod);

        if (anyMovingAndTouchingWater)
        {
            if (withinX || withinY)
            {
                floorRb.linearVelocity = new Vector3(moveSpeedX, moveSpeedY, 0);
                //soundManager.OnPlay((int)SoundManager.Sound.SE_Lift_On);
            }
            else
            {
                floorRb.linearVelocity = Vector3.zero;
            }
        }
        else if (allNotTouchingWater && (!withinX || !withinY))
        {
            ReturnToStart();
        }
        else if (allInGracePeriod)
        {
            floorRb.linearVelocity = Vector3.zero;
        }
        else
        {
            ReturnToStart();
        }
    }

    private void ReturnToStart()
    {
        Vector3 offset = startPosition - Floor.transform.position;
        if (offset.magnitude > 0.1f)
        {
            Vector3 returnDirection = offset.normalized;
            floorRb.linearVelocity = returnDirection * returnSpeed;
        }
        else
        {
            floorRb.linearVelocity = Vector3.zero;
            floorRb.MovePosition(startPosition);
        }
    }
}


