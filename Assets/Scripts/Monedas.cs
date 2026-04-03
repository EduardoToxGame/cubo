using UnityEngine;

public class Monedas : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision){
        
        if(collision.transform.CompareTag("Player")){

            FindAnyObjectByType<GameManager>().Addmonedas();

            Destroy(gameObject);
        }

    }
}
