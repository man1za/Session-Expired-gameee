using UnityEngine;

public class FacePlayer : MonoBehaviour
{
    [SerializeField] private float turnSpeed = 5f;
    [SerializeField] private float maxDistance = 20f;
    [SerializeField] private bool isSprite = false;

    private Transform player;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player == null) return;

        Vector3 dir = player.position - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.001f || dir.magnitude > maxDistance) return;

        if (isSprite) dir = -dir;

        Quaternion target = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(
            transform.rotation, target, turnSpeed * Time.deltaTime);
    }
}