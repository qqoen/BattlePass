using UnityEngine;

namespace BattlePass
{
    public static class TransformExtensions
    {
        public static void DestroyChildren(this Transform tr)
        {
            for (var i = 0; i < tr.childCount; i++)
            {
                Object.Destroy(tr.GetChild(i).gameObject);
            }
        }
    }
}
