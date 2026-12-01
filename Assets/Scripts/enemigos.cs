using UnityEngine;

public class enemigos : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    private Vector3 posicionInicial;
    private bool yendo = true; 
    
    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
       if (yendo)
        {
            transform.position = Vector3.MoveTowards(transform.position, posicionInicial + new Vector3(5f, 0f, 0f), speed * Time.deltaTime);
            if (transform.position == posicionInicial + new Vector3(5f, 0f, 0f))
            {
                yendo = false;
            }
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, posicionInicial - new Vector3(5f, 0f, 0f), speed * Time.deltaTime);
            if (transform.position == posicionInicial - new Vector3(5f, 0f, 0f))
            {
                yendo = true;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(collision.gameObject);
        }
    }
}
