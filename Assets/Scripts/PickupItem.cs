using UnityEngine;

public class PickupItem : MonoBehaviour
{
    public GameObject pickupHint;
    public AudioSource pickupSound;

    private bool playerInside = false;

    void Update()
    {
        if (playerInside && Input.GetKeyDown(KeyCode.E))
        {
            pickupHint.SetActive(false);
            pickupSound.Play();
            ItemCounter.Instance.AddItem();
            Destroy(gameObject, 0.05f);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            pickupHint.SetActive(true);
            playerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            pickupHint.SetActive(false);
            playerInside = false;
        }
    }
}
