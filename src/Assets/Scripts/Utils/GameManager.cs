using UnityEngine;

[DefaultExecutionOrder(-100)]
public partial class GameManager : MonoBehaviour
{
    public void Awake()
    {
        var (events, logger) = SetupBasicServices();

        SubscribeQuitEvent(events, logger);
        SetupGameServices(events, logger);
    }
}
