using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] float movespeed = 4f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(!PlayerMove.isBumped)
        transform.Translate(Vector3.forward*movespeed*Time.deltaTime,Space.World);
    }
}
