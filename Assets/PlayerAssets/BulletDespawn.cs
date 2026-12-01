using UnityEngine;

public class BulletDespawn : MonoBehaviour
{

    private float counter = 0f;
    [SerializeField] private float threshold = 100f;
    private SpriteRenderer sr;
    private Color c;
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        if(threshold != -1){
            counter += Time.deltaTime;
            if(counter > threshold * 0.7f)
            {
                c = sr.color;
                c.a = Mathf.Max(1f - (counter - threshold * 0.7f) / (threshold * 0.3f), 0f);
                sr.color = c;
            }
            if(counter >= threshold)
            {
                Destroy(gameObject);
            }
        }
    }
}
