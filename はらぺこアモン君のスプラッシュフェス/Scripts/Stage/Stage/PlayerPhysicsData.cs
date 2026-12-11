using UnityEngine;

public struct PlayerPhysicsData
{
    public Vector3 Position { get; set; }
    public Vector3 LinearVelocity { get; set; }
    public Vector3 AngularVelocity { get; set; }

    public PlayerPhysicsData(Vector3 position, Vector3 linearVelocity, Vector3 angularVelocity)
    {
        Position = position;
        LinearVelocity = linearVelocity;
        AngularVelocity = angularVelocity;
    }

    public static PlayerPhysicsData FromCollisionAndDetector(Collider collider, SpeedDetector detector)
    {
        return new PlayerPhysicsData(
            collider.transform.position,
            detector.PlayerLinearVelocity,
            detector.PlayerAngularVelocity
        );
    }
}
