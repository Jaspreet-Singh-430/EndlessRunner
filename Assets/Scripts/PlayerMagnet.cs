using UnityEngine;
using UnityEngine.UI;
public class PlayerMagnet : MonoBehaviour
{
    public float magnetRange = 5f;
    public float magnetForce = 10f;
    public Image magnetBar;
    public Slider magnetSlider;
    private bool magnetActive = false;
    private float magnetTimer = 0f;

    void Update()
    {
        if (!PlayerMove.isBumped) {
        if (magnetActive)
        {
            magnetTimer -= Time.deltaTime;
            magnetSlider.value = magnetTimer;

            if (magnetTimer <= 0)
            {
                magnetActive = false;
                magnetBar.gameObject.SetActive(false);
            }
        }
        }
    }

    public void ActivateMagnet(float duration)
    {
        magnetActive = true;
        magnetTimer = duration;
        magnetSlider.value = magnetTimer;
        magnetBar.gameObject.SetActive(true);
    }

    public bool IsMagnetActive()
    {
        return magnetActive;
    }
}