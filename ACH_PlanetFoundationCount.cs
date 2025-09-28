using System;

public class ACH_PlanetFoundationCount : AchievementDeterminator
{
	protected override bool OnInit()
	{
		if (!base.OnInit())
		{
			return false;
		}
		if (this.parameters != null && this.parameters.Length >= 2 && this.gameData != null)
		{
			this.theme = (int)this.parameters[0];
			this.count = (int)this.parameters[1];
			return true;
		}
		return false;
	}

	protected override void OnFree()
	{
		this.gameData = null;
	}

	protected override void OnRegEvent()
	{
		this.achievementLogic.onGameBegin += this.OnGameBegin;
		this.achievementLogic.onDoReformOpt += this.OnDoReformOpt;
		this.achievementLogic.onCustomEventTriggered += this.OnEnableOrRefreshAchievement;
		this.achievementLogic.onCustomEventTriggered += this.OnEnableOrRefreshAchievement;
	}

	protected override void OnUnregEvent()
	{
		this.achievementLogic.onGameBegin -= this.OnGameBegin;
		this.achievementLogic.onDoReformOpt -= this.OnDoReformOpt;
		this.achievementLogic.onCustomEventTriggered -= this.OnEnableOrRefreshAchievement;
		this.achievementLogic.onCustomEventTriggered -= this.OnEnableOrRefreshAchievement;
	}

	private void OnGameBegin()
	{
		this.CheckAll(GameMain.gameTick);
	}

	private void OnEnableOrRefreshAchievement(GameScenarioLogic.ECustomEvent type, int param)
	{
		if (type == GameScenarioLogic.ECustomEvent.AchievementEnable || type == GameScenarioLogic.ECustomEvent.AchievementRefresh)
		{
			this.CheckAll(GameMain.gameTick);
		}
	}

	private void OnDoReformOpt(int timing)
	{
		if (timing == 2)
		{
			PlanetData localPlanet = this.gameData.localPlanet;
			if (localPlanet != null && localPlanet.theme == this.theme && localPlanet.factoryLoaded)
			{
				base.SetProgress((long)localPlanet.factory.platformSystem.GetReformedCount());
				if (DSPGame.achievementSystem.IsLocalAchievementUnlocked(base.protoId))
				{
					base.Free();
				}
			}
		}
	}

	private void CheckAll(long gameTick)
	{
		long num = 0L;
		PlanetFactory[] factories = this.gameData.factories;
		for (int i = 0; i < this.gameData.factoryCount; i++)
		{
			if (factories[i] != null && factories[i].planet.theme == this.theme)
			{
				int reformedCount = factories[i].platformSystem.GetReformedCount();
				if ((long)reformedCount > num)
				{
					num = (long)reformedCount;
				}
			}
		}
		base.SetProgress(num);
		if (DSPGame.achievementSystem.IsLocalAchievementUnlocked(base.protoId))
		{
			base.Free();
		}
	}

	private int theme;

	private int count;

	private bool initCheck;
}
