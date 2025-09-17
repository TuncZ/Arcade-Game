using UnityEngine;

public class Enemies : MonoBehaviour
{
    [SerializeField] float Move;
    int Movement = -1;
    SpriteRenderer sr;

    private void Start()
    {

        sr = gameObject.GetComponent<SpriteRenderer>();

    }



    void Update()
    {
        gameObject.transform.Translate(Movement * Move * Time.deltaTime, 0, 0);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Barrier"))
            {
if (Movement == -1)
        {
            sr.flipX = false;
            Movement = 1;
        }

        else if (Movement == 1)
        {
            sr.flipX = true;
            Movement = -1;
        }
        }

        
    }

}
