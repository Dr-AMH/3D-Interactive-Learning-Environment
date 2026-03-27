using UnityEngine;
using UnityEngine.UI;

public class InteractionManager : MonoBehaviour
{
    public Text infoPanelText;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                ObjectInteraction obj = hit.transform.GetComponent<ObjectInteraction>();
                hit.transform.GetComponent<Renderer>().material.color = Color.yellow;
                infoPanelText.text = obj.infoText;

                /*if (obj != null)
                {
                    infoPanelText.text = obj.infoText;
                }*/
            }
        }
    }
}