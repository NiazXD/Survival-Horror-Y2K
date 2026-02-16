using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public float interactDistance = 3f;
    public LayerMask interactLayer;

    void Update()
    {
        Ray ray=new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;
        float radius = 0.5f;

        if (Physics.SphereCast(ray, radius, out hit, interactDistance, interactLayer))
        {
            Radio interactable= hit.collider.gameObject.GetComponent<Radio>();

            if (interactable != null && interactable.playerInside && !interactable.isMusicPlaying)
            {
                interactable.text.enabled = true;

                if (Input.GetKeyDown(KeyCode.E))
                {
                    interactable.Interact();
                }
            }


        }
    }




}
