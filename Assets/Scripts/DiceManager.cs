using System.Collections;
using TMPro;
using UnityEngine;

public class DiceManager : MonoBehaviour
{
    public Dice[] dice;
    public TMP_Text resultText;
    public ParticleSystem jackpotParticles;

    private bool isRolling;
    private int consecutiveLosses;

    public void RollDice()
    {
        if (isRolling)
            return;

        StartCoroutine(RollRoutine());
    }

    IEnumerator RollRoutine()
    {
        isRolling = true;

        resultText.color = Color.blue;
        resultText.text = "Rolling...";

        foreach (Dice d in dice)
        {
            StartCoroutine(d.Roll());
        }

        yield return new WaitForSeconds(2.2f);

        // Guaranteed jackpot after 3 losses
        if (consecutiveLosses >= 3)
        {
            int jackpotValue = Random.Range(1, 7);

            foreach (Dice d in dice)
            {
                d.ForceValue(jackpotValue);
            }
        }

        int v1 = dice[0].CurrentValue;
        int v2 = dice[1].CurrentValue;
        int v3 = dice[2].CurrentValue;

        bool jackpot = (v1 == v2 && v2 == v3);

        if (jackpot)
        {
            resultText.color = Color.green;
            resultText.text = $"JACKPOT!\n{v1} - {v2} - {v3}";

            consecutiveLosses = 0;

            if (jackpotParticles != null)
            {
                jackpotParticles.Play();
            }
        }
        else
        {
            consecutiveLosses++;

            resultText.color = Color.red;
            resultText.text = $"Try Again\n{v1} - {v2} - {v3}";

        }

        Debug.Log($"Dice Results: {v1}, {v2}, {v3}");

        isRolling = false;
    }
}