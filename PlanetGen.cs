using System;
using System.Collections.Generic;
using UnityEngine;

public static class PlanetGen
{
	public static PlanetData CreatePlanet(GalaxyData galaxy, StarData star, int[] themeIds, int index, int orbitAround, int orbitIndex, int number, bool gasGiant, int info_seed, int gen_seed)
	{
		PlanetData planetData = new PlanetData();
		DotNet35Random dotNet35Random = new DotNet35Random(info_seed);
		planetData.index = index;
		planetData.galaxy = star.galaxy;
		planetData.star = star;
		planetData.seed = gen_seed;
		planetData.infoSeed = info_seed;
		planetData.orbitAround = orbitAround;
		planetData.orbitIndex = orbitIndex;
		planetData.number = number;
		planetData.id = star.astroId + index + 1;
		StarData[] stars = galaxy.stars;
		int num = 0;
		for (int i = 0; i < star.index; i++)
		{
			num += stars[i].planetCount;
		}
		num += index;
		if (orbitAround > 0)
		{
			int j = 0;
			while (j < star.planetCount)
			{
				if (orbitAround == star.planets[j].number && star.planets[j].orbitAround == 0)
				{
					planetData.orbitAroundPlanet = star.planets[j];
					if (orbitIndex > 1)
					{
						planetData.orbitAroundPlanet.singularity |= EPlanetSingularity.MultipleSatellites;
						break;
					}
					break;
				}
				else
				{
					j++;
				}
			}
			Assert.NotNull(planetData.orbitAroundPlanet);
		}
		string text;
		if (star.planetCount <= 20)
		{
			text = NameGen.roman[index + 1];
		}
		else
		{
			text = (index + 1).ToString();
		}
		planetData.name = star.name + " " + text + "号星".Translate();
		double num2 = dotNet35Random.NextDouble();
		double num3 = dotNet35Random.NextDouble();
		double num4 = dotNet35Random.NextDouble();
		double num5 = dotNet35Random.NextDouble();
		double num6 = dotNet35Random.NextDouble();
		double num7 = dotNet35Random.NextDouble();
		double num8 = dotNet35Random.NextDouble();
		double num9 = dotNet35Random.NextDouble();
		double num10 = dotNet35Random.NextDouble();
		double num11 = dotNet35Random.NextDouble();
		double num12 = dotNet35Random.NextDouble();
		double num13 = dotNet35Random.NextDouble();
		double num14 = dotNet35Random.NextDouble();
		double num15 = dotNet35Random.NextDouble();
		double num16 = dotNet35Random.NextDouble();
		double num17 = dotNet35Random.NextDouble();
		double num18 = dotNet35Random.NextDouble();
		int num19 = dotNet35Random.Next();
		float num20 = Mathf.Pow(1.2f, (float)(num2 * (num3 - 0.5) * 0.5));
		float num21;
		if (orbitAround == 0)
		{
			num21 = StarGen.orbitRadius[orbitIndex] * star.orbitScaler;
			float num22 = (num20 - 1f) / Mathf.Max(1f, num21) + 1f;
			num21 *= num22;
		}
		else
		{
			num21 = (float)((double)((1600f * (float)orbitIndex + 200f) * Mathf.Pow(star.orbitScaler, 0.3f) * Mathf.Lerp(num20, 1f, 0.5f) + planetData.orbitAroundPlanet.realRadius) / 40000.0);
		}
		planetData.orbitRadius = num21;
		planetData.orbitInclination = (float)(num4 * 16.0 - 8.0);
		if (orbitAround > 0)
		{
			planetData.orbitInclination *= 2.2f;
		}
		planetData.orbitLongitude = (float)(num5 * 360.0);
		if (star.type >= EStarType.NeutronStar)
		{
			if (planetData.orbitInclination > 0f)
			{
				planetData.orbitInclination += 3f;
			}
			else
			{
				planetData.orbitInclination -= 3f;
			}
		}
		if (planetData.orbitAroundPlanet == null)
		{
			planetData.orbitalPeriod = Math.Sqrt(39.47841760435743 * (double)num21 * (double)num21 * (double)num21 / (1.3538551990520382E-06 * (double)star.mass));
		}
		else
		{
			planetData.orbitalPeriod = Math.Sqrt(39.47841760435743 * (double)num21 * (double)num21 * (double)num21 / 1.0830842106853677E-08);
		}
		planetData.orbitPhase = (float)(num6 * 360.0);
		if (num15 < 0.03999999910593033)
		{
			planetData.obliquity = (float)(num7 * (num8 - 0.5) * 39.9);
			if (planetData.obliquity < 0f)
			{
				planetData.obliquity -= 70f;
			}
			else
			{
				planetData.obliquity += 70f;
			}
			planetData.singularity |= EPlanetSingularity.LaySide;
		}
		else if (num15 < 0.10000000149011612)
		{
			planetData.obliquity = (float)(num7 * (num8 - 0.5) * 80.0);
			if (planetData.obliquity < 0f)
			{
				planetData.obliquity -= 30f;
			}
			else
			{
				planetData.obliquity += 30f;
			}
		}
		else
		{
			planetData.obliquity = (float)(num7 * (num8 - 0.5) * 60.0);
		}
		planetData.rotationPeriod = (num9 * num10 * 1000.0 + 400.0) * (double)((orbitAround == 0) ? Mathf.Pow(num21, 0.25f) : 1f) * (double)(gasGiant ? 0.2f : 1f);
		if (!gasGiant)
		{
			if (star.type == EStarType.WhiteDwarf)
			{
				planetData.rotationPeriod *= 0.5;
			}
			else if (star.type == EStarType.NeutronStar)
			{
				planetData.rotationPeriod *= 0.20000000298023224;
			}
			else if (star.type == EStarType.BlackHole)
			{
				planetData.rotationPeriod *= 0.15000000596046448;
			}
		}
		planetData.rotationPhase = (float)(num11 * 360.0);
		planetData.sunDistance = ((orbitAround == 0) ? planetData.orbitRadius : planetData.orbitAroundPlanet.orbitRadius);
		planetData.scale = 1f;
		double num23 = ((orbitAround == 0) ? planetData.orbitalPeriod : planetData.orbitAroundPlanet.orbitalPeriod);
		planetData.rotationPeriod = 1.0 / (1.0 / num23 + 1.0 / planetData.rotationPeriod);
		if (orbitAround == 0 && orbitIndex <= 4 && !gasGiant)
		{
			if (num15 > 0.9599999785423279)
			{
				planetData.obliquity *= 0.01f;
				planetData.rotationPeriod = planetData.orbitalPeriod;
				planetData.singularity |= EPlanetSingularity.TidalLocked;
			}
			else if (num15 > 0.9300000071525574)
			{
				planetData.obliquity *= 0.1f;
				planetData.rotationPeriod = planetData.orbitalPeriod * 0.5;
				planetData.singularity |= EPlanetSingularity.TidalLocked2;
			}
			else if (num15 > 0.8999999761581421)
			{
				planetData.obliquity *= 0.2f;
				planetData.rotationPeriod = planetData.orbitalPeriod * 0.25;
				planetData.singularity |= EPlanetSingularity.TidalLocked4;
			}
		}
		if (num15 > 0.85 && num15 <= 0.9)
		{
			planetData.rotationPeriod = -planetData.rotationPeriod;
			planetData.singularity |= EPlanetSingularity.ClockwiseRotate;
		}
		planetData.runtimeOrbitRotation = Quaternion.AngleAxis(planetData.orbitLongitude, Vector3.up) * Quaternion.AngleAxis(planetData.orbitInclination, Vector3.forward);
		if (planetData.orbitAroundPlanet != null)
		{
			planetData.runtimeOrbitRotation = planetData.orbitAroundPlanet.runtimeOrbitRotation * planetData.runtimeOrbitRotation;
		}
		planetData.runtimeSystemRotation = planetData.runtimeOrbitRotation * Quaternion.AngleAxis(planetData.obliquity, Vector3.forward);
		float habitableRadius = star.habitableRadius;
		if (gasGiant)
		{
			planetData.type = EPlanetType.Gas;
			planetData.radius = 80f;
			planetData.scale = 10f;
			planetData.habitableBias = 100f;
		}
		else
		{
			float num24 = Mathf.Ceil((float)star.galaxy.starCount * 0.29f);
			if (num24 < 11f)
			{
				num24 = 11f;
			}
			float num25 = num24 - (float)star.galaxy.habitableCount;
			float num26 = (float)(star.galaxy.starCount - star.index);
			float sunDistance = planetData.sunDistance;
			float num27 = 1000f;
			float num28 = 1000f;
			if (habitableRadius > 0f && sunDistance > 0f)
			{
				num28 = sunDistance / habitableRadius;
				num27 = Mathf.Abs(Mathf.Log(num28));
			}
			float num29 = Mathf.Clamp(Mathf.Sqrt(habitableRadius), 1f, 2f) - 0.04f;
			float num30 = num25 / num26;
			num30 = Mathf.Lerp(num30, 0.35f, 0.5f);
			num30 = Mathf.Clamp(num30, 0.08f, 0.8f);
			planetData.habitableBias = num27 * num29;
			planetData.temperatureBias = 1.2f / (num28 + 0.2f) - 1f;
			float num31 = Mathf.Clamp01(planetData.habitableBias / num30);
			float num32 = num30 * 10f;
			num31 = Mathf.Pow(num31, num32);
			if ((num12 > (double)num31 && star.index > 0) || (planetData.orbitAround > 0 && planetData.orbitIndex == 1 && star.index == 0))
			{
				planetData.type = EPlanetType.Ocean;
				star.galaxy.habitableCount++;
			}
			else if (num28 < 0.833333f)
			{
				float num33 = Mathf.Max(0.15f, num28 * 2.5f - 0.85f);
				if (num13 < (double)num33)
				{
					planetData.type = EPlanetType.Desert;
				}
				else
				{
					planetData.type = EPlanetType.Vocano;
				}
			}
			else if (num28 < 1.2f)
			{
				planetData.type = EPlanetType.Desert;
			}
			else
			{
				float num34 = 0.9f / num28 - 0.1f;
				if (num13 < (double)num34)
				{
					planetData.type = EPlanetType.Desert;
				}
				else
				{
					planetData.type = EPlanetType.Ice;
				}
			}
			planetData.radius = 200f;
		}
		if (planetData.type != EPlanetType.Gas && planetData.type != EPlanetType.None)
		{
			planetData.precision = 200;
			planetData.segment = 5;
		}
		else
		{
			planetData.precision = 64;
			planetData.segment = 2;
		}
		planetData.luminosity = Mathf.Pow(planetData.star.lightBalanceRadius / (planetData.sunDistance + 0.01f), 0.6f);
		if (planetData.luminosity > 1f)
		{
			planetData.luminosity = Mathf.Log(planetData.luminosity) + 1f;
			planetData.luminosity = Mathf.Log(planetData.luminosity) + 1f;
			planetData.luminosity = Mathf.Log(planetData.luminosity) + 1f;
		}
		planetData.luminosity = Mathf.Round(planetData.luminosity * 100f) / 100f;
		PlanetGen.SetPlanetTheme(planetData, themeIds, num14, num16, num17, num18, num19);
		star.galaxy.astrosData[planetData.id].id = planetData.id;
		star.galaxy.astrosData[planetData.id].type = EAstroType.Planet;
		star.galaxy.astrosData[planetData.id].parentId = planetData.star.astroId;
		star.galaxy.astrosData[planetData.id].uRadius = planetData.realRadius;
		return planetData;
	}

	public static void SetPlanetTheme(PlanetData planet, int[] themeIds, double rand1, double rand2, double rand3, double rand4, int theme_seed)
	{
		if (PlanetGen.tmp_theme == null)
		{
			PlanetGen.tmp_theme = new List<int>();
		}
		else
		{
			PlanetGen.tmp_theme.Clear();
		}
		if (themeIds == null)
		{
			themeIds = ThemeProto.themeIds;
		}
		int num = themeIds.Length;
		for (int i = 0; i < num; i++)
		{
			ThemeProto themeProto = LDB.themes.Select(themeIds[i]);
			bool flag = false;
			if (planet.star.index == 0 && planet.type == EPlanetType.Ocean)
			{
				if (themeProto.Distribute == EThemeDistribute.Birth)
				{
					flag = true;
				}
			}
			else
			{
				bool flag2 = themeProto.Temperature * planet.temperatureBias >= -0.1f;
				if (Mathf.Abs(themeProto.Temperature) < 0.5f && themeProto.PlanetType == EPlanetType.Desert)
				{
					flag2 = Mathf.Abs(planet.temperatureBias) < Mathf.Abs(themeProto.Temperature) + 0.1f;
				}
				if (themeProto.PlanetType == planet.type && flag2)
				{
					if (planet.star.index == 0)
					{
						if (themeProto.Distribute == EThemeDistribute.Default)
						{
							flag = true;
						}
					}
					else if (themeProto.Distribute == EThemeDistribute.Default || themeProto.Distribute == EThemeDistribute.Interstellar)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				for (int j = 0; j < planet.index; j++)
				{
					if (planet.star.planets[j].theme == themeProto.ID)
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				PlanetGen.tmp_theme.Add(themeProto.ID);
			}
		}
		if (PlanetGen.tmp_theme.Count == 0)
		{
			for (int k = 0; k < num; k++)
			{
				ThemeProto themeProto2 = LDB.themes.Select(themeIds[k]);
				bool flag3 = false;
				if (themeProto2.PlanetType == EPlanetType.Desert)
				{
					flag3 = true;
				}
				if (flag3)
				{
					for (int l = 0; l < planet.index; l++)
					{
						if (planet.star.planets[l].theme == themeProto2.ID)
						{
							flag3 = false;
							break;
						}
					}
				}
				if (flag3)
				{
					PlanetGen.tmp_theme.Add(themeProto2.ID);
				}
			}
		}
		if (PlanetGen.tmp_theme.Count == 0)
		{
			for (int m = 0; m < num; m++)
			{
				ThemeProto themeProto3 = LDB.themes.Select(themeIds[m]);
				if (themeProto3.PlanetType == EPlanetType.Desert)
				{
					PlanetGen.tmp_theme.Add(themeProto3.ID);
				}
			}
		}
		planet.theme = PlanetGen.tmp_theme[(int)(rand1 * (double)PlanetGen.tmp_theme.Count) % PlanetGen.tmp_theme.Count];
		ThemeProto themeProto4 = LDB.themes.Select(planet.theme);
		planet.algoId = 0;
		if (themeProto4 != null && themeProto4.Algos != null && themeProto4.Algos.Length != 0)
		{
			planet.algoId = themeProto4.Algos[(int)(rand2 * (double)themeProto4.Algos.Length) % themeProto4.Algos.Length];
			planet.mod_x = (double)themeProto4.ModX.x + rand3 * (double)(themeProto4.ModX.y - themeProto4.ModX.x);
			planet.mod_y = (double)themeProto4.ModY.x + rand4 * (double)(themeProto4.ModY.y - themeProto4.ModY.x);
		}
		if (themeProto4 != null)
		{
			planet.style = theme_seed % 60;
			planet.type = themeProto4.PlanetType;
			planet.ionHeight = themeProto4.IonHeight;
			planet.windStrength = themeProto4.Wind;
			planet.waterHeight = themeProto4.WaterHeight;
			planet.waterItemId = themeProto4.WaterItemId;
			planet.levelized = themeProto4.UseHeightForBuild;
			planet.iceFlag = themeProto4.IceFlag;
			if (planet.type == EPlanetType.Gas)
			{
				int num2 = themeProto4.GasItems.Length;
				int num3 = themeProto4.GasSpeeds.Length;
				int[] array = new int[num2];
				float[] array2 = new float[num3];
				float[] array3 = new float[num2];
				for (int n = 0; n < num2; n++)
				{
					array[n] = themeProto4.GasItems[n];
				}
				double num4 = 0.0;
				DotNet35Random dotNet35Random = new DotNet35Random(theme_seed);
				for (int num5 = 0; num5 < num3; num5++)
				{
					float num6 = themeProto4.GasSpeeds[num5];
					num6 *= (float)dotNet35Random.NextDouble() * 0.19090915f + 0.9090909f;
					num6 *= PlanetGen.gasCoef;
					array2[num5] = num6 * Mathf.Pow(planet.star.resourceCoef, 0.3f);
					ItemProto itemProto = LDB.items.Select(array[num5]);
					array3[num5] = (float)itemProto.HeatValue;
					num4 += (double)(array3[num5] * array2[num5]);
				}
				planet.gasItems = array;
				planet.gasSpeeds = array2;
				planet.gasHeatValues = array3;
				planet.gasTotalHeat = num4;
			}
		}
	}

	public const double GRAVITY = 1.3538551990520382E-06;

	public const double PI = 3.141592653589793;

	public const double kGravitationalConst = 346586930.95732176;

	public const float kPlanetMass = 0.006f;

	public const float kGiantMassCoef = 3.33333f;

	public const float kGiantMass = 0.019999979f;

	public static float gasCoef = 1f;

	private static List<int> tmp_theme;
}
