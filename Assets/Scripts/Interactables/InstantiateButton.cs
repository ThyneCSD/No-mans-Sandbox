using UnityEngine;

public class InstantiateButton : MonoBehaviour
{
    public enum ButtonAction { Nothing, SpawnKeyCard, SpawnCube, TurnGreen }

    [SerializeField] private ButtonAction action = ButtonAction.Nothing;

    [SerializeField] private PressButton button;
    [SerializeField] private GameObject keyCard;

    [SerializeField] private GameObject cube;

    private bool hasSpawned = false;

    private void Update()
    {
        if (button == null) return;

        if (button.wasPressed && !hasSpawned)
        {
            switch (action)
            {
                case ButtonAction.SpawnKeyCard:
                    if (keyCard != null)
                        Instantiate(keyCard, transform.position + Vector3.up, transform.rotation);
                    break;

                case ButtonAction.SpawnCube:
                    if (cube != null)
                        Instantiate(cube, transform.position + Vector3.up, transform.rotation);
                    break;

                case ButtonAction.TurnGreen:
                    GetComponent<MeshRenderer>().material.color = Color.green;
                    break;

                case ButtonAction.Nothing:
                default:
                    break;
            }

            hasSpawned = true;
        }
    }
}