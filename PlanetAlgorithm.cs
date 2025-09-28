using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class PlanetAlgorithm
{
	public void Reset(int _seed, PlanetData _planet)
	{
		this.seed = _seed;
		this.planet = _planet;
	}

	public abstract void GenerateTerrain(double modX, double modY);

	public abstract void GenerateVegetables();

	public virtual void CalcWaterPercent()
	{
		if (this.planet.type == EPlanetType.Gas)
		{
			this.planet.windStrength = 0f;
		}
		PlanetAlgorithm.CalcLandPercent(this.planet);
	}

	public virtual void GenerateVeins()
	{
		PlanetData planetData = this.planet;
		lock (planetData)
		{
			ThemeProto themeProto = LDB.themes.Select(this.planet.theme);
			if (themeProto != null)
			{
				DotNet35Random dotNet35Random = new DotNet35Random(this.planet.seed);
				dotNet35Random.Next();
				dotNet35Random.Next();
				dotNet35Random.Next();
				dotNet35Random.Next();
				int num = dotNet35Random.Next();
				DotNet35Random dotNet35Random2 = new DotNet35Random(dotNet35Random.Next());
				PlanetRawData data = this.planet.data;
				float num2 = 2.1f / this.planet.radius;
				VeinProto[] veinProtos = PlanetModelingManager.veinProtos;
				int[] veinModelIndexs = PlanetModelingManager.veinModelIndexs;
				int[] veinModelCounts = PlanetModelingManager.veinModelCounts;
				int[] veinProducts = PlanetModelingManager.veinProducts;
				int[] array = new int[veinProtos.Length];
				float[] array2 = new float[veinProtos.Length];
				float[] array3 = new float[veinProtos.Length];
				if (themeProto.VeinSpot != null)
				{
					Array.Copy(themeProto.VeinSpot, 0, array, 1, Math.Min(themeProto.VeinSpot.Length, array.Length - 1));
				}
				if (themeProto.VeinCount != null)
				{
					Array.Copy(themeProto.VeinCount, 0, array2, 1, Math.Min(themeProto.VeinCount.Length, array2.Length - 1));
				}
				if (themeProto.VeinOpacity != null)
				{
					Array.Copy(themeProto.VeinOpacity, 0, array3, 1, Math.Min(themeProto.VeinOpacity.Length, array3.Length - 1));
				}
				float num3 = 1f;
				ESpectrType spectr = this.planet.star.spectr;
				EStarType type = this.planet.star.type;
				if (type == EStarType.MainSeqStar)
				{
					if (spectr == ESpectrType.M)
					{
						num3 = 2.5f;
					}
					else if (spectr == ESpectrType.K)
					{
						num3 = 1f;
					}
					else if (spectr == ESpectrType.G)
					{
						num3 = 0.7f;
					}
					else if (spectr == ESpectrType.F)
					{
						num3 = 0.6f;
					}
					else if (spectr == ESpectrType.A)
					{
						num3 = 1f;
					}
					else if (spectr == ESpectrType.B)
					{
						num3 = 0.4f;
					}
					else if (spectr == ESpectrType.O)
					{
						num3 = 1.6f;
					}
				}
				else if (type == EStarType.GiantStar)
				{
					num3 = 2.5f;
				}
				else if (type == EStarType.WhiteDwarf)
				{
					num3 = 3.5f;
					array[9]++;
					array[9]++;
					int num4 = 1;
					while (num4 < 12 && dotNet35Random.NextDouble() < 0.44999998807907104)
					{
						array[9]++;
						num4++;
					}
					array2[9] = 0.7f;
					array3[9] = 1f;
					array[10]++;
					array[10]++;
					int num5 = 1;
					while (num5 < 12 && dotNet35Random.NextDouble() < 0.44999998807907104)
					{
						array[10]++;
						num5++;
					}
					array2[10] = 0.7f;
					array3[10] = 1f;
					array[12]++;
					int num6 = 1;
					while (num6 < 12 && dotNet35Random.NextDouble() < 0.5)
					{
						array[12]++;
						num6++;
					}
					array2[12] = 0.7f;
					array3[12] = 0.3f;
				}
				else if (type == EStarType.NeutronStar)
				{
					num3 = 4.5f;
					array[14]++;
					int num7 = 1;
					while (num7 < 12 && dotNet35Random.NextDouble() < 0.6499999761581421)
					{
						array[14]++;
						num7++;
					}
					array2[14] = 0.7f;
					array3[14] = 0.3f;
				}
				else if (type == EStarType.BlackHole)
				{
					num3 = 5f;
					array[14]++;
					int num8 = 1;
					while (num8 < 12 && dotNet35Random.NextDouble() < 0.6499999761581421)
					{
						array[14]++;
						num8++;
					}
					array2[14] = 0.7f;
					array3[14] = 0.3f;
				}
				for (int i = 0; i < themeProto.RareVeins.Length; i++)
				{
					int num9 = themeProto.RareVeins[i];
					float num10 = ((this.planet.star.index == 0) ? themeProto.RareSettings[i * 4] : themeProto.RareSettings[i * 4 + 1]);
					float num11 = themeProto.RareSettings[i * 4 + 2];
					float num12 = themeProto.RareSettings[i * 4 + 3];
					float num13 = num12;
					num10 = 1f - Mathf.Pow(1f - num10, num3);
					num12 = 1f - Mathf.Pow(1f - num12, num3);
					num13 = 1f - Mathf.Pow(1f - num13, num3);
					if (dotNet35Random.NextDouble() < (double)num10)
					{
						array[num9]++;
						array2[num9] = num12;
						array3[num9] = num12;
						int num14 = 1;
						while (num14 < 12 && dotNet35Random.NextDouble() < (double)num11)
						{
							array[num9]++;
							num14++;
						}
					}
				}
				bool flag2 = this.planet.galaxy.birthPlanetId == this.planet.id;
				if (flag2)
				{
					this.planet.GenBirthPoints(data, num);
				}
				float num15 = this.planet.star.resourceCoef;
				bool isInfiniteResource = GameMain.data.gameDesc.isInfiniteResource;
				bool isRareResource = GameMain.data.gameDesc.isRareResource;
				if (flag2)
				{
					num15 *= 0.6666667f;
				}
				else if (isRareResource)
				{
					if (num15 > 1f)
					{
						num15 = Mathf.Pow(num15, 0.8f);
					}
					num15 *= 0.7f;
				}
				float num16 = 1f;
				num16 *= 1.1f;
				Array.Clear(this.veinVectors, 0, this.veinVectors.Length);
				Array.Clear(this.veinVectorTypes, 0, this.veinVectorTypes.Length);
				this.veinVectorCount = 0;
				Vector3 vector;
				if (flag2)
				{
					vector = this.planet.birthPoint;
					vector.Normalize();
					vector *= 0.75f;
				}
				else
				{
					vector.x = (float)dotNet35Random2.NextDouble() * 2f - 1f;
					vector.y = (float)dotNet35Random2.NextDouble() - 0.5f;
					vector.z = (float)dotNet35Random2.NextDouble() * 2f - 1f;
					vector.Normalize();
					vector *= (float)(dotNet35Random2.NextDouble() * 0.4 + 0.2);
				}
				this.planet.veinBiasVector = vector;
				if (flag2)
				{
					this.veinVectorTypes[0] = EVeinType.Iron;
					this.veinVectors[0] = this.planet.birthResourcePoint0;
					this.veinVectorTypes[1] = EVeinType.Copper;
					this.veinVectors[1] = this.planet.birthResourcePoint1;
					this.veinVectorCount = 2;
				}
				int num17 = 1;
				while (num17 < 15 && this.veinVectorCount < this.veinVectors.Length)
				{
					EVeinType eveinType = (EVeinType)num17;
					int num18 = array[num17];
					if (num18 > 1)
					{
						num18 += dotNet35Random2.Next(-1, 2);
					}
					for (int j = 0; j < num18; j++)
					{
						int num19 = 0;
						Vector3 vector2 = Vector3.zero;
						bool flag3 = false;
						while (num19++ < 200)
						{
							vector2.x = (float)dotNet35Random2.NextDouble() * 2f - 1f;
							vector2.y = (float)dotNet35Random2.NextDouble() * 2f - 1f;
							vector2.z = (float)dotNet35Random2.NextDouble() * 2f - 1f;
							if (eveinType != EVeinType.Oil)
							{
								vector2 += vector;
							}
							vector2.Normalize();
							float num20 = data.QueryHeight(vector2);
							if (num20 >= this.planet.radius && (eveinType != EVeinType.Oil || num20 >= this.planet.radius + 0.5f))
							{
								bool flag4 = false;
								float num21 = ((eveinType == EVeinType.Oil) ? 100f : 196f);
								for (int k = 0; k < this.veinVectorCount; k++)
								{
									if ((this.veinVectors[k] - vector2).sqrMagnitude < num2 * num2 * num21)
									{
										flag4 = true;
										break;
									}
								}
								if (!flag4)
								{
									flag3 = true;
									break;
								}
							}
						}
						if (flag3)
						{
							this.veinVectors[this.veinVectorCount] = vector2;
							this.veinVectorTypes[this.veinVectorCount] = eveinType;
							this.veinVectorCount++;
							if (this.veinVectorCount == this.veinVectors.Length)
							{
								break;
							}
						}
					}
					num17++;
				}
				data.veinCursor = 1;
				this.tmp_vecs.Clear();
				VeinData veinData = default(VeinData);
				for (int l = 0; l < this.veinVectorCount; l++)
				{
					this.tmp_vecs.Clear();
					Vector3 normalized = this.veinVectors[l].normalized;
					EVeinType eveinType2 = this.veinVectorTypes[l];
					int num22 = (int)eveinType2;
					Quaternion quaternion = Quaternion.FromToRotation(Vector3.up, normalized);
					Vector3 vector3 = quaternion * Vector3.right;
					Vector3 vector4 = quaternion * Vector3.forward;
					this.tmp_vecs.Add(Vector2.zero);
					int num23 = Mathf.RoundToInt(array2[num22] * (float)dotNet35Random2.Next(20, 25));
					if (eveinType2 == EVeinType.Oil)
					{
						num23 = 1;
					}
					float num24 = array3[num22];
					if (flag2 && l < 2)
					{
						num23 = 6;
						num24 = 0.2f;
					}
					int num25 = 0;
					while (num25++ < 20)
					{
						int count = this.tmp_vecs.Count;
						int num26 = 0;
						while (num26 < count && this.tmp_vecs.Count < num23)
						{
							if (this.tmp_vecs[num26].sqrMagnitude <= 36f)
							{
								double num27 = dotNet35Random2.NextDouble() * 3.141592653589793 * 2.0;
								Vector2 vector5 = new Vector2((float)Math.Cos(num27), (float)Math.Sin(num27));
								vector5 += this.tmp_vecs[num26] * 0.2f;
								vector5.Normalize();
								Vector2 vector6 = this.tmp_vecs[num26] + vector5;
								bool flag5 = false;
								for (int m = 0; m < this.tmp_vecs.Count; m++)
								{
									if ((this.tmp_vecs[m] - vector6).sqrMagnitude < 0.85f)
									{
										flag5 = true;
										break;
									}
								}
								if (!flag5)
								{
									this.tmp_vecs.Add(vector6);
								}
							}
							num26++;
						}
						if (this.tmp_vecs.Count >= num23)
						{
							break;
						}
					}
					float num28 = num15;
					if (eveinType2 == EVeinType.Oil)
					{
						num28 = Mathf.Pow(num15, 0.5f);
					}
					int num29 = Mathf.RoundToInt(num24 * 100000f * num28);
					if (num29 < 20)
					{
						num29 = 20;
					}
					int num30 = ((num29 < 16000) ? Mathf.FloorToInt((float)num29 * 0.9375f) : 15000);
					int num31 = num29 - num30;
					int num32 = num29 + num30 + 1;
					for (int n = 0; n < this.tmp_vecs.Count; n++)
					{
						Vector3 vector7 = (this.tmp_vecs[n].x * vector3 + this.tmp_vecs[n].y * vector4) * num2;
						veinData.type = eveinType2;
						veinData.groupIndex = (short)(l + 1);
						veinData.modelIndex = (short)dotNet35Random2.Next(veinModelIndexs[num22], veinModelIndexs[num22] + veinModelCounts[num22]);
						veinData.amount = Mathf.RoundToInt((float)dotNet35Random2.Next(num31, num32) * num16);
						if (eveinType2 != EVeinType.Oil)
						{
							veinData.amount = Mathf.RoundToInt((float)veinData.amount * DSPGame.GameDesc.resourceMultiplier);
						}
						else
						{
							veinData.amount = Mathf.RoundToInt((float)veinData.amount * DSPGame.GameDesc.oilAmountMultiplier);
						}
						if (veinData.amount < 1)
						{
							veinData.amount = 1;
						}
						if (isInfiniteResource && veinData.type != EVeinType.Oil)
						{
							veinData.amount = 1000000000;
						}
						veinData.productId = veinProducts[num22];
						veinData.pos = normalized + vector7;
						if (veinData.type == EVeinType.Oil)
						{
							veinData.pos = this.planet.aux.RawSnap(veinData.pos);
						}
						veinData.minerCount = 0;
						float num33 = data.QueryHeight(veinData.pos);
						data.EraseVegetableAtPoint(veinData.pos);
						veinData.pos = veinData.pos.normalized * num33;
						if (this.planet.waterItemId == 0 || num33 >= this.planet.radius)
						{
							data.AddVeinData(veinData);
						}
					}
				}
				this.tmp_vecs.Clear();
			}
		}
	}

	public static void CalcLandPercent(PlanetData _planet)
	{
		if (_planet == null)
		{
			return;
		}
		if (_planet.type == EPlanetType.Gas)
		{
			_planet.landPercent = 0f;
			return;
		}
		if (_planet.waterItemId == -2)
		{
			_planet.landPercent = 1f;
			return;
		}
		PlanetRawData data = _planet.data;
		if (data == null)
		{
			return;
		}
		int stride = data.stride;
		int num = stride / 2;
		int dataLength = data.dataLength;
		ushort[] heightData = data.heightData;
		if (heightData == null)
		{
			return;
		}
		float num2 = _planet.radius * 100f - 20f;
		int num3 = 0;
		int num4 = 0;
		for (int i = 0; i < dataLength; i++)
		{
			int num5 = i % stride;
			int num6 = i / stride;
			if (num5 > num)
			{
				num5--;
			}
			if (num6 > num)
			{
				num6--;
			}
			if ((num5 & 1) == 1 && (num6 & 1) == 1)
			{
				if ((float)heightData[i] >= num2)
				{
					num4++;
				}
				else if (data.GetModLevel(i) == 3)
				{
					num4++;
				}
				num3++;
			}
		}
		_planet.landPercent = ((num3 > 0) ? ((float)num4 / (float)num3) : 0f);
		_planet.landPercentDirtyFlag = false;
	}

	protected int seed;

	protected PlanetData planet;

	private Vector3[] veinVectors = new Vector3[512];

	private EVeinType[] veinVectorTypes = new EVeinType[512];

	private int veinVectorCount;

	private List<Vector2> tmp_vecs = new List<Vector2>(100);
}
