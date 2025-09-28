using System;
using System.IO;

[Generic(12, "行星护盾统计项")]
public class PlanetATFieldStatPlan : StatPlan
{
	public long damageBlock
	{
		get
		{
			if (this.field != null)
			{
				return this.field.energy / GameMain.history.planetaryATFieldEnergyRate / 100L;
			}
			return 0L;
		}
	}

	public double coveryRatio
	{
		get
		{
			if (this.field != null)
			{
				return this.field.globeDefenceCoveryRatio;
			}
			return 0.0;
		}
	}

	public double fillRatio
	{
		get
		{
			if (this.field != null)
			{
				return this.field.globeFillRatio;
			}
			return 0.0;
		}
	}

	public long energy
	{
		get
		{
			if (this.field != null)
			{
				return this.field.energy;
			}
			return 0L;
		}
	}

	public long energyMax
	{
		get
		{
			if (this.field != null)
			{
				return this.field.energyMax;
			}
			return 0L;
		}
	}

	public long resistRecoverRate
	{
		get
		{
			if (this.field != null)
			{
				return this.field.atFieldRechargeCurrent / GameMain.history.planetaryATFieldEnergyRate / 100L;
			}
			return 0L;
		}
	}

	public long rechargeCurrent
	{
		get
		{
			if (this.field != null)
			{
				return this.field.atFieldRechargeCurrent;
			}
			return 0L;
		}
	}

	public float barFillRatio
	{
		get
		{
			if (this.field == null)
			{
				return 0f;
			}
			if (this.field.energyMax <= 0L)
			{
				return 0f;
			}
			return (float)this.field.globeFillRatio * (float)this.field.energy / (float)this.field.energyMax;
		}
	}

	public int astroFilter
	{
		get
		{
			return this._astroFilter;
		}
		set
		{
			this._astroFilter = value;
			this.ResetStatData();
			this.field = null;
		}
	}

	public PlanetATField field
	{
		get
		{
			if (this._field == null)
			{
				if (this.astroFilter == 0 && this.gameData.localPlanet != null)
				{
					PlanetData planetData = this.gameData.galaxy.PlanetById(this.gameData.localPlanet.astroId);
					PlanetATField planetATField;
					if (planetData == null)
					{
						planetATField = null;
					}
					else
					{
						PlanetFactory factory = planetData.factory;
						planetATField = ((factory != null) ? factory.planetATField : null);
					}
					this._field = planetATField;
				}
				else if (this.astroFilter != -1 && this.astroFilter != 0)
				{
					PlanetData planetData2 = this.gameData.galaxy.PlanetById(this.astroFilter);
					PlanetATField planetATField2;
					if (planetData2 == null)
					{
						planetATField2 = null;
					}
					else
					{
						PlanetFactory factory2 = planetData2.factory;
						planetATField2 = ((factory2 != null) ? factory2.planetATField : null);
					}
					this._field = planetATField2;
				}
			}
			return this._field;
		}
		set
		{
			this._field = value;
		}
	}

	public override bool valid
	{
		get
		{
			return this.field != null && this.field.generatorCount > 0;
		}
	}

	public override void OnInit()
	{
		this.astroFilter = 0;
		this.field = null;
		this.ResetStatData();
	}

	public override void OnFree()
	{
		this.astroFilter = 0;
		this.field = null;
		this.ResetStatData();
	}

	public override void ResetStatData()
	{
	}

	public override void GameTick()
	{
		bool valid = this.valid;
	}

	public override void Export(BinaryWriter w)
	{
		w.Write(0);
		w.Write(this.astroFilter);
		base.Export(w);
	}

	public override void Import(BinaryReader r)
	{
		r.ReadInt32();
		this.astroFilter = r.ReadInt32();
		base.Import(r);
	}

	private int _astroFilter;

	private PlanetATField _field;
}
