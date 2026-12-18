using UnityEngine;

public class PlayerMov : MonoBehaviour
{
    [SerializeField] private float upForce;
    private float yInput;
    private Rigidbody2D rb;

    void Start()
    {
       rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        yInput = Input.GetAxisRaw("Vertical");
    }


    // Fisicas o mov de jugador
    private void FixedUpdate()
    {
        //rb.AddForce(new Vector2(0f, yInput * upForce), ForceMode2D.Impulse);
        rb.AddForce(Vector2.up * yInput * upForce);
    }

}
