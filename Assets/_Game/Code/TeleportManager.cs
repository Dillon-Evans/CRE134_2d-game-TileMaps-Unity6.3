using UnityEngine;

public class TeleportManager : MonoBehaviour
{
    public Transform TopPoint;
    public Transform MiddlePoint;
    public Transform LowerPoint;

    public Transform GetDestination(TeleportType type)
    {
        switch (type)
        {
            case TeleportType.Top: 
                return TopPoint;

            case TeleportType.Middle: 
                return MiddlePoint;

            case TeleportType.Lower: 
                return LowerPoint;
        }
        return null;
    }
    public enum TeleportType
    { Top,
    Middle,
    Lower
    }
}
