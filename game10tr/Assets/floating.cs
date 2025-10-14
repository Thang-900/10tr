using UnityEngine;

public class ArrowFloat : MonoBehaviour
{
    public float floatAmplitude = 0.3f; // độ cao dao động
    public float floatSpeed = 2f;       // tốc độ lên xuống
    public float lifeTime = 2f;         // thời gian tồn tại (giây)

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
        Destroy(gameObject, lifeTime); // tự hủy sau lifeTime giây
    }

    void Update()
    {
        float offsetY = Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.position = new Vector3(startPos.x, startPos.y + offsetY, startPos.z);
    }
}
