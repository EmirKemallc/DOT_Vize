using UnityEngine;

public class DestroyBomb : MonoBehaviour
{
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Floor")
        {
            Destroy(this.gameObject);
        }
    }
}
