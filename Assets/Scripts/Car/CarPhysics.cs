using UnityEngine;

public class CarPhysics : MonoBehaviour {
    public WheelCollider frontLeftWheel, frontRightWheel;
    public WheelCollider rearLeftWheel, rearRightWheel;
    public float maxMotorTorque = 1500f; // Maximum torque output for the motor
    public float maxSteeringAngle = 30f; // Maximum steering angle
    public float maxSpeed = 100f; // Maximum speed in km/h
    private float currentSpeed;

    void Update() {
        HandleInput();
        currentSpeed = GetComponent<Rigidbody>().velocity.magnitude * 3.6f; // m/s to km/h
    }

    void HandleInput() {
        // Steering
        float steeringInput = Input.GetAxis("Horizontal");
        float motorInput = Input.GetAxis("Vertical");

        // Capping speed
        if (currentSpeed < maxSpeed) {
            frontLeftWheel.motorTorque = motorInput * maxMotorTorque;
            frontRightWheel.motorTorque = motorInput * maxMotorTorque;
        } else {
            frontLeftWheel.motorTorque = 0;
            frontRightWheel.motorTorque = 0;
        }

        // Steering
        frontLeftWheel.steerAngle = steeringInput * maxSteeringAngle;
        frontRightWheel.steerAngle = steeringInput * maxSteeringAngle;
    }

    public float GetCurrentSpeed() {
        return currentSpeed;
    }
}