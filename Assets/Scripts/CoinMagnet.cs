using UnityEngine;

public class CoinMagnet : MonoBehaviour
{
    public float duration = 5f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMagnet magnet = other.GetComponent<PlayerMagnet>();
            if (magnet != null)
            {
                magnet.ActivateMagnet(duration);
            }

            Destroy(gameObject); // remove power-up
        }
    }
}