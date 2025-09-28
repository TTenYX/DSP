using System;

public class ADV_PlanetViewDetail_1 : AdvisorDeterminator
{
	protected override void OnGameTick(long time)
	{
		if (time % 120L == (long)(base.protoId % 120) && UIGame.viewMode == EViewMode.Globe && UIGame.viewModeReady)
		{
			base.UnlockTip();
			base.Free();
		}
	}
}
