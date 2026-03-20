using System.Collections;
using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] bool collectedCoin;
    private GameObject player;
    private PlayerMagnet magnet;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        magnet = player.GetComponent<PlayerMagnet>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 2, 0,Space.World);
        if(collectedCoin)
        {
            transform.Translate(Vector3.up*Time.deltaTime*6, Space.World);

        }
        if(player.transform.position.z>transform.position.z+1)
            Destroy(this.gameObject);
        if (magnet != null && magnet.IsMagnetActive())
        {
            float distance = Vector3.Distance(transform.position, player.transform.position);

            if (distance <= magnet.magnetRange)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    player.transform.position,
                    magnet.magnetForce * Time.deltaTime
                );
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        collectedCoin = true;
        StatControl.coinCount=StatControl.coinCount+1;
        this.gameObject.GetComponent<Animator>().Play("coinShrink");
        StartCoroutine(DeleteCoin());
    }
    IEnumerator DeleteCoin()
    {
        yield return new WaitForSeconds(1f);
        this.gameObject.SetActive(false);
        //Destroy(this.gameObject);
    }
}
