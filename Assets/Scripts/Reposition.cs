
using UnityEngine;

public class Reposition : MonoBehaviour
{
    [SerializeField] private Transform otherSprite;

    private float spriteWidth;

    private void Start()
    {
        spriteWidth = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    private void Update()
    {
        if (transform.position.x < -spriteWidth)
        {
            RepositionSprite();
        }
    }

    private void RepositionSprite()
    {
        float newPositionX = otherSprite.position.x + spriteWidth;

        transform.position = new Vector3(
            newPositionX,
            transform.position.y,
            transform.position.z
        );
    }
}
