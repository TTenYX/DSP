using System;

public class ADV_PlanetViewDetail_2 : AdvisorWaitDeterminator
{
	protected override bool OnInit()
	{
		if (!base.OnInit())
		{
			return false;
		}
		if (this.parameters != null && this.parameters.Length >= 1)
		{
			this.waitTick = (int)this.parameters[0];
			return true;
		}
		return false;
	}

	protected override void OnGameTick(long time)
	{
		if (time % 120L == (long)(base.protoId % 120) && UIGame.viewMode == EViewMode.Globe && UIGame.viewModeReady && this.advisorLogic.AdvisorTipUsed(57))
		{
			this.willUnlock = true;
		}
		base.OnGameTick(time);
	}
}
