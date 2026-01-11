using UnityEngine;

public class DoorController : MonoBehaviour
{
    private HingeJoint hinge;
    private bool isOpen = false;

    void Start()
    {
        hinge = GetComponent<HingeJoint>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            JointSpring spring = hinge.spring;
            spring.spring = 300f;
            spring.damper = 10f;

            spring.targetPosition = isOpen ? 0f : -90f;

            hinge.spring = spring;
            hinge.useSpring = true;

            isOpen = !isOpen;
        }
    }
}
