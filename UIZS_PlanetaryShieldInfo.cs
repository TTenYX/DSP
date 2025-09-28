using System;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class UIZS_PlanetaryShieldInfo : ManualBehaviour
{
	public PlanetData planet
	{
		get
		{
			return this._planet;
		}
		set
		{
			if (value != this._planet)
			{
				this._planet = value;
			}
		}
	}

	protected override bool _OnInit()
	{
		this.energySB = new StringBuilder("         J", 10);
		this.energySB_1 = new StringBuilder("         J", 10);
		this.damageSB = new StringBuilder("         ", 10);
		this.maxRecoverRateSB = new StringBuilder("          ", 10);
		return true;
	}

	protected override void _OnFree()
	{
		base._OnFree();
	}

	protected override void _OnRegEvent()
	{
	}

	protected override void _OnUnregEvent()
	{
	}

	protected override void _OnCreate()
	{
		this.uiGame = UIRoot.instance.uiGame;
	}

	protected override void _OnDestroy()
	{
		this.uiGame = null;
	}

	protected override void _OnOpen()
	{
		if (this.planet == null)
		{
			base._Close();
			return;
		}
	}

	protected override void _OnClose()
	{
		if (this.factoryModel != null)
		{
			this.factoryModel.drawATFieldShape = false;
		}
		this.factory = null;
		this.field = null;
		this.powerSystem = null;
		this.defenseSystem = null;
		this.factoryModel = null;
		this.planet = null;
		this.dfMonitorConflict = false;
	}

	protected override void _OnUpdate()
	{
		this.Refresh();
	}

	public void Refresh()
	{
		long energy = this.field.energy;
		long energyMax = this.field.energyMax;
		if (UIGame.viewMode == EViewMode.Globe)
		{
			this.isShowShield = this.factoryModel.drawATFieldShape;
		}
		if (this.planet.factory.defenseSystem.fieldGenerators.count == 0)
		{
			base._Close();
			return;
		}
		double num = this.field.physicsArgs[0] / ((double)this.field.physicsMeshVertsOriginal.Length * 1000.0);
		this.value_1.text = num.ToString("0.00%");
		StringBuilderUtility.WriteKMG(this.energySB, 8, energy, true);
		StringBuilderUtility.WriteKMG(this.energySB_1, 8, energyMax, true);
		if (energy > 0L)
		{
			this.value_2.text = string.Format("<color='#92E4FFA8'>{0}</color><color='#FFFFFF4B'>\u2009/\u2009{1}</color>", this.energySB, this.energySB_1.ToString().TrimStart());
		}
		else
		{
			this.value_2.text = string.Format("<color='#FFFFFF4B'>{0}</color><color='#FFFFFF4B'>\u2009/\u2009{1}</color>", this.energySB, this.energySB_1.ToString().TrimStart());
		}
		long num2 = energy / GameMain.history.planetaryATFieldEnergyRate;
		num2 /= 100L;
		if (num2 > 99999L)
		{
			StringBuilderUtility.WriteKMG(this.damageSB, 8, num2, true);
			this.value_4.text = string.Format("Z可抵御伤害单位".Translate(), this.damageSB.ToString());
		}
		else
		{
			this.value_4.text = string.Format("Z可抵御伤害单位".Translate(), num2.ToString());
		}
		PowerNetwork[] netPool = this.factory.powerSystem.netPool;
		int netCursor = this.factory.powerSystem.netCursor;
		long num3 = 0L;
		long num4 = 0L;
		long num5 = 0L;
		for (int i = 1; i < netCursor; i++)
		{
			PowerNetwork powerNetwork = netPool[i];
			if (powerNetwork != null && powerNetwork.id == i && powerNetwork.energyExport > 0L)
			{
				num3 += powerNetwork.energyCapacity * 60L;
				num4 += powerNetwork.energyRequired * 60L;
				num5 += powerNetwork.energyExchangedOutputTotal * 60L;
			}
		}
		long num6 = num3 - num4 + num5;
		if (num6 < 0L)
		{
			num6 = 0L;
		}
		num6 /= GameMain.history.planetaryATFieldEnergyRate;
		num6 /= 100L;
		StringBuilderUtility.WriteKMG(this.maxRecoverRateSB, 8, num6, true);
		this.value_5.text = "+ " + string.Format("Z最大回复速度单位".Translate(), this.maxRecoverRateSB.ToString().Trim());
		this.value_5.color = ((num6 > 0L) ? this.powerFullTextColor : this.powerOutTextColor);
		this.value_1.color = ((num > 0.0) ? this.powerInColor : this.powerOutTextColor);
		this.value_4.color = ((num2 > 0L) ? this.powerInColor : this.powerOutTextColor);
	}

	public void DetermineVisible()
	{
		if (this.planet == null || this.planet.type == EPlanetType.Gas || this.planet.factory == null || this.planet.factoryModel == null || this.planet.factory.defenseSystem == null || this.planet.factory.defenseSystem.fieldGenerators.count == 0)
		{
			base._Close();
			return;
		}
		this.factory = this.planet.factory;
		this.field = this.factory.planetATField;
		this.powerSystem = this.factory.powerSystem;
		this.defenseSystem = this.factory.defenseSystem;
		this.factoryModel = this.factory.planet.factoryModel;
		if (this.factoryModel != null)
		{
			this.isShowShield = this.factoryModel.drawATFieldShape;
		}
		base._Open();
		this.Refresh();
	}

	private UIGame uiGame;

	[SerializeField]
	public RectTransform rectTrans;

	[SerializeField]
	public Text value_1;

	[SerializeField]
	public Text value_2;

	[SerializeField]
	public Text value_4;

	[SerializeField]
	public Text value_5;

	[SerializeField]
	public Color powerInColor;

	[SerializeField]
	public Color powerOutTextColor;

	[SerializeField]
	public Color powerFullTextColor;

	[SerializeField]
	public Color powerLowTextColor;

	public PlanetFactory factory;

	public PlanetATField field;

	public PowerSystem powerSystem;

	public DefenseSystem defenseSystem;

	public FactoryModel factoryModel;

	public bool isShowShield;

	[NonSerialized]
	public bool dfMonitorConflict;

	private PlanetData _planet;

	private StringBuilder energySB;

	private StringBuilder energySB_1;

	private StringBuilder damageSB;

	private StringBuilder maxRecoverRateSB;
}
