using UnityEngine;

public class CameraSuivi2D : MonoBehaviour
{
    [Header("Cible")]
    public Transform cible;

    [Header("Paramètres")]
    public Vector3 decalage = new Vector3(0f, 1f, -10f);
    public float vitesseSuivi = 5f;

    void LateUpdate()
    {
        if (cible == null) return;

        // Position désirée = position du joueur + décalage
        Vector3 positionDesiree = cible.position + decalage;

        // Suivi en douceur
        transform.position = Vector3.Lerp(transform.position, positionDesiree, vitesseSuivi * Time.deltaTime);
    }
}