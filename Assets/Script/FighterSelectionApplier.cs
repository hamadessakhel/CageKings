using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

[DefaultExecutionOrder(-1000)]
public class FighterSelectionApplier : MonoBehaviour
{
    public Transform player;
    public Transform opponent;

    public TMP_Text playerName;
    public TMP_Text opponentName;

    public Image playerHealthFill;
    public Image opponentHealthFill;

    public bool testBeastSelection = false;

    private bool beastSelected;

    void Awake()
    {
        if (player == null || opponent == null)
            return;

        beastSelected =
            testBeastSelection ||
            PlayerPrefs.GetInt(
                "CK_SelectedFighter", 0
            ) == 1;

        if (beastSelected)
        {
            beastSelected = SwapFighters();
        }

        ApplyStats();
    }

    bool SwapFighters()
    {
        Animator playerAnimator =
            player.GetComponent<Animator>();

        Animator opponentAnimator =
            opponent.GetComponent<Animator>();

        Transform playerMesh =
            player.Find("Ch24");

        Transform playerSkeleton =
            player.Find("mixamorig:Hips");

        Transform opponentMesh =
            opponent.Find("Ch06");

        Transform opponentSkeleton =
            opponent.Find("mixamorig9:Hips");

        if (playerAnimator == null ||
            opponentAnimator == null ||
            playerMesh == null ||
            playerSkeleton == null ||
            opponentMesh == null ||
            opponentSkeleton == null ||
            playerAnimator.avatar == null ||
            opponentAnimator.avatar == null)
        {
            Debug.LogWarning(
                "Fighter swap failed. Check hierarchy."
            );

            return false;
        }

        Avatar kingAvatar =
            playerAnimator.avatar;

        Avatar beastAvatar =
            opponentAnimator.avatar;

        playerAnimator.enabled = false;
        opponentAnimator.enabled = false;

        playerMesh.SetParent(opponent, false);
        playerSkeleton.SetParent(opponent, false);

        opponentMesh.SetParent(player, false);
        opponentSkeleton.SetParent(player, false);

        playerAnimator.avatar = beastAvatar;
        opponentAnimator.avatar = kingAvatar;

        playerAnimator.enabled = true;
        opponentAnimator.enabled = true;

        playerAnimator.Rebind();
        opponentAnimator.Rebind();

        return true;
    }

    void ApplyStats()
    {
        PlayerCombat combat =
            player.GetComponent<PlayerCombat>();

        if (combat != null)
        {
            if (beastSelected)
            {
                combat.punchDamage = 10f;
                combat.kickDamage = 25f;
                combat.punchDuration = 0.85f;
                combat.kickDuration = 1.1f;
            }
            else
            {
                combat.punchDamage = 14f;
                combat.kickDamage = 18f;
                combat.punchDuration = 0.65f;
                combat.kickDuration = 1.2f;
            }
        }
    }

    IEnumerator Start()
    {
        yield return null;

        Color red = new Color32(
            227, 52, 64, 255
        );

        Color blue = new Color32(
            52, 120, 231, 255
        );

        if (playerName != null)
            playerName.text = beastSelected ?
                "THE BEAST" : "THE KING";

        if (opponentName != null)
            opponentName.text = beastSelected ?
                "THE KING" : "THE BEAST";

        if (playerHealthFill != null)
            playerHealthFill.color =
                beastSelected ? blue : red;

        if (opponentHealthFill != null)
            opponentHealthFill.color =
                beastSelected ? red : blue;
    }
}