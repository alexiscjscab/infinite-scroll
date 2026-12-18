using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{

    [SerializeField] private float scrollSpeed;
 
    void Update()
    {
       transform.Translate(Vector2.left * scrollSpeed * Time.deltaTime);
    }
}
