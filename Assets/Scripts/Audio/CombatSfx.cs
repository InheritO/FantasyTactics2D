/// <summary>
/// 전투 결과(CombatResult)에 맞는 효과음을 재생한다.
/// CombatResolver는 계산만 하므로, 결과가 실제로 적용되는 곳(UnitBase의 공격/반격/기회공격)에서 호출한다.
/// AudioManager가 없는 씬(테스트 등)에서는 아무것도 하지 않는다.
/// </summary>
public static class CombatSfx
{
    public static void Play(CombatResult result)
    {
        AudioManager audio = AudioManager.Instance;
        if (audio == null || audio.library == null)
            return;

        SfxLibrary lib = audio.library;

        if (!result.IsHit)
            audio.PlaySfx(lib.missWhiff);
        else if (result.IsBlocked)
            audio.PlaySfx(lib.blockClang);
        else
            audio.PlaySfx(result.IsCritical ? lib.hitCritical : lib.hitLight);
    }
}
