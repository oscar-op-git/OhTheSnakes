using System.Collections.Generic;
using UnityEngine;

public class Food : MonoBehaviour
{
    public int minX = -8;
    public int maxX = 8;
    public int minY = -4;
    public int maxY = 4;

    void Start()
    {
        Debug.Log("Food creada");
        
    }

    public void RandomizePosition(List<Transform> bodyParts, Vector3 headPosition)
    {
        Vector3 newPosition;
        bool validPosition;

        do
        {
            validPosition = true;

            int x = Random.Range(-8, 8);
            int y = Random.Range(-4, 4);

            newPosition = new Vector3(x, y, 0);

            // Revisar cabeza
            if (newPosition == headPosition)
                validPosition = false;

            // Revisar cuerpo
            foreach (Transform part in bodyParts)
            {
                if (part.position == newPosition)
                {
                    validPosition = false;
                    break;
                }
            }

        } while (!validPosition);

        transform.position = newPosition;
    }

    internal void RandomizePosition()
    {
        throw new System.NotImplementedException();
    }
}
