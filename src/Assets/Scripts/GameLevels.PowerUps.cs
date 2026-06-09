using System.Collections.Generic;
using UnityEngine;

public readonly struct PowerUpProbability
{
    public float Probability { get; }
    public PowerUpType PowerUp { get; }

    public PowerUpProbability(float probability, PowerUpType powerUp)
    {
        Probability = probability;
        PowerUp = powerUp;
    }

    public static List<PowerUpSpawn> Generate(PowerUpProbability[] powerUps)
    {
        var list = new List<PowerUpSpawn>();

        foreach (var pw in powerUps)
        {
            if (!(Random.value < pw.Probability))
            {
                continue;
            }

            list.Add(new PowerUpSpawn(pw));
        }

        return list;
    }
}

public readonly struct PowerUpSpawn
{
    public float TimelinePercent { get; }
    public PowerUpType Type { get; }

    public PowerUpSpawn(PowerUpProbability pw)
    {
        TimelinePercent = Random.value;
        Type = pw.PowerUp;
    }
}

public enum PowerUpType
{
    JUGUITO,
    TOILET,
}
