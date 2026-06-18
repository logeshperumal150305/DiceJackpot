using System.Collections;
using UnityEngine;

public class Dice : MonoBehaviour
{
    public int CurrentValue { get; private set; }

    public IEnumerator Roll()
    {
        float duration = Random.Range(1f, 2f);
        float timer = 0f;

        Vector3 randomAxis = Random.onUnitSphere;

        while (timer < duration)
        {
            transform.Rotate(randomAxis * 1000f * Time.deltaTime, Space.World);
            timer += Time.deltaTime;
            yield return null;
        }

        CurrentValue = Random.Range(1, 7);

        SetFace(CurrentValue);
    }

    public void ForceValue(int value)
    {
        CurrentValue = value;
        SetFace(value);
    }

    private void SetFace(int value)
    {
        switch (value)
        {
            case 1:
                transform.rotation = Quaternion.Euler(0, 0, 0);
                break;

            case 2:
                transform.rotation = Quaternion.Euler(-90, 0, 0);
                break;

            case 3:
                transform.rotation = Quaternion.Euler(0, 90, 0);
                break;

            case 4:
                transform.rotation = Quaternion.Euler(0, -90, 0);
                break;

            case 5:
                transform.rotation = Quaternion.Euler(90, 0, 0);
                break;

            case 6:
                transform.rotation = Quaternion.Euler(180, 0, 0);
                break;
        }
    }
}