using UnityEngine;
using UnityEngine.SceneManagement;

public class EndTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Playerss"))
        {
            Debug.Log("Portal Tersentuh");

            SceneManager.LoadScene("MyScene 1");
        }
    }
}