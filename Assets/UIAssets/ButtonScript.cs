using UnityEngine;

public class ButtonScript : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject poopprefab;
    [SerializeField] private Sprite poop1;
    [SerializeField] private Sprite poop2;
    [SerializeField] private Sprite poop3;
    [SerializeField] private Vector3 offset;
    public void Pressed()
    {
        int rand = Random.Range(0,4);

        GameObject poop = Instantiate(poopprefab, player.transform.position + offset, player.transform.rotation);
        SpriteRenderer poopsr = poop.GetComponent<SpriteRenderer>();
        poopsr.sprite = (rand == 0) ? poop1 : (rand == 1) ? poop2 : poop3;
    }
}
