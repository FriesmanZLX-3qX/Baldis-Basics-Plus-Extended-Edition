using BaldisBasicsPlusExtendedEdition.Cache;
using BaldisBasicsPlusExtendedEdition.Game.Objects;
using BaldisBasicsPlusExtendedEdition.Game.Objects.Effects;
using BaldisBasicsPlusExtendedEdition.Helpers;
using System.Collections.Generic;
using UnityEngine;
namespace BaldisBasicsPlusExtendedEdition.Game;

public class ViewerMailController : MonoBehaviour
{
    [SerializeField]
    private const float cooldown = 30f;
    private float nextActivation;
    public bool IsPlaying { get; private set; }
    private PlayerManager current;
    private ViewerMail viewerMail;
    private float timer;
    private const float time = 30f;
    private Baldi baldi;
    private CoreGameManager cgm;

    private void Start()
    {
        viewerMail = gameObject.AddComponent<ViewerMail>();
        timer = time;
    }


    public bool TryActivate(PlayerManager player, Baldi baldi)
    {
        if (IsPlaying) return false;
        if (Singleton<StickerManager>.Instance.StickerValue(EnumHolder.ViewerMail) <= 0) return false;
        if (Time.time < nextActivation) return false;
        IsPlaying = true;
        this.baldi = baldi;
        current = player;
        cgm = Singleton<CoreGameManager>.Instance;
        this.BeginRescueLikeAHero();
        cgm.Pause(false);
        cgm.disablePause = true;
        return true;
    }

    private void Update()
    {
        if (current == null) return;
        if (current.invincible == true)
        {
            if (timer > 0f)
            {
                timer -= Time.deltaTime;
            }
            if (timer <= 0f)
            {
                current.invincible = false;
            }
        }
    }

    private void BeginRescueLikeAHero() //snata caluse coming to save the day hohohohohohohoho
    {
        viewerMail.OnPlaybackFinished += OnVideoFinished;
        viewerMail.Play();
    }

    private void OnVideoFinished()
    {
        PlayerManager player = Singleton<CoreGameManager>.Instance.GetPlayer(0);
        EnvironmentController ec = player.ec;
        List<Cell> validCells = player.ec.AllTilesNoGarbage(false, false);
        validCells.RemoveAll(x => !x.IsEntitySafeCell);
        if (validCells.Count == 0) return;
        Cell oneToSend = validCells[Random.Range(0, validCells.Count)];
        player.plm.Entity.Teleport(oneToSend.CenterWorldPosition); //Just like TeleportEffect except for not destroying the gameObject.
        current.invincible = true;
        viewerMail.OnPlaybackFinished -= OnVideoFinished;
        if (baldi is not null)
        {
            baldi.behaviorStateMachine.ChangeState(new Baldi_Chase(baldi, baldi));
            baldi.Distract();
        }
        cgm?.Pause(false);
        cgm.disablePause = false;
        nextActivation = Time.time + cooldown;
        current = null;
        IsPlaying = false;
    }
}
