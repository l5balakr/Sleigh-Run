using UnityEngine;
using UnityEngine.InputSystem;

// TEMPORARY test keys so Person B can test before Person A's catching is done. 
// Component will be removed before the demo.
//   P = catch a present      G = catch a golden present
//   C = hit by coal          V = catch a candy cane
//   N = jump to next level   X = end the round (game over)
public class GameDebugKeys : MonoBehaviour
{
    void Update()
    {
        var kb = Keyboard.current;
        var gm = GameManager.Instance;
        if (kb == null || gm == null) return;

        if (kb.pKey.wasPressedThisFrame) gm.PresentCaught();
        if (kb.gKey.wasPressedThisFrame) gm.GoldenPresentCaught();
        if (kb.cKey.wasPressedThisFrame) gm.CoalHit();
        if (kb.vKey.wasPressedThisFrame) gm.CandyCaneCaught();
        if (kb.nKey.wasPressedThisFrame) gm.SkipLevel();
        if (kb.xKey.wasPressedThisFrame) gm.EndRound();
    }
}