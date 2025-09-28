using System;
using System.Collections.Generic;
using UnityEngine;

public class PlanetAlgorithm13 : PlanetAlgorithm
{
	public override void GenerateTerrain(double modX, double modY)
	{
		double num = 0.007 * modX;
		double num2 = 0.007 * modX;
		double num3 = 0.007 * modX;
		SimplexNoise simplexNoise = new SimplexNoise(new DotNet35Random(this.planet.seed).Next());
		PlanetRawData data = this.planet.data;
		for (int i = 0; i < data.dataLength; i++)
		{
			double num4 = (double)(data.vertices[i].x * this.planet.radius);
			double num5 = (double)(data.vertices[i].y * this.planet.radius);
			double num6 = (double)(data.vertices[i].z * this.planet.radius);
			double num7 = this.Remap(-1.0, 1.0, 0.0, 1.0, simplexNoise.Noise3DFBM(num4 * num, num5 * num2, num6 * num3, 6, 0.5, 2.0));
			num7 = Math.Pow(num7, modY) * 3.0625;
			num7 = this.Remap(0.0, 2.0, 0.0, 4.0, num7);
			if (num7 < 1.0)
			{
				num7 = Math.Pow(num7, 2.0);
			}
			num7 -= 0.2;
			double num8 = Math.Min(num7, 4.0);
			Math.Max(1.0 - Math.Abs(1.0 - num8), 0.0);
			if (num8 > 2.0)
			{
				if (num8 > 3.0)
				{
					if (num8 > 3.5)
					{
						num8 = 1.0 + 2.0 * (num8 - 3.5);
					}
					else
					{
						num8 = 1.0;
					}
				}
				else
				{
					num8 = 2.0 - 1.0 * (num8 - 2.0);
				}
			}
			double num9 = num8;
			data.heightData[i] = (ushort)(((double)this.planet.radius + num9 + 0.1) * 100.0);
			data.biomoData[i] = (byte)Mathf.Clamp((float)(num8 * 100.0), 0f, 200f);
		}
	}

	private double Remap(double sourceMin, double sourceMax, double targetMin, double targetMax, double x)
	{
		return (x - sourceMin) / (sourceMax - sourceMin) * (targetMax - targetMin) + targetMin;
	}

	private static float diff(float a, float b)
	{
		if (a <= b)
		{
			return b - a;
		}
		return a - b;
	}

	public override void GenerateVegetables()
	{
		ThemeProto themeProto = LDB.themes.Select(this.planet.theme);
		if (themeProto == null)
		{
			return;
		}
		int[] vegetables = themeProto.Vegetables0;
		int[] vegetables2 = themeProto.Vegetables1;
		int[] vegetables3 = themeProto.Vegetables2;
		int[] vegetables4 = themeProto.Vegetables3;
		int[] vegetables5 = themeProto.Vegetables4;
		int[] vegetables6 = themeProto.Vegetables5;
		double num = 0.005;
		double num2 = 0.02;
		double num3 = 0.005;
		float num4 = 0.18f;
		float num5 = -0.34f;
		float num6 = 2.5f;
		float num7 = 2f;
		float num8 = -0.2f;
		float num9 = 1.4f;
		DotNet35Random dotNet35Random = new DotNet35Random(this.planet.seed);
		dotNet35Random.Next();
		dotNet35Random.Next();
		dotNet35Random.Next();
		DotNet35Random dotNet35Random2 = new DotNet35Random(dotNet35Random.Next());
		SimplexNoise simplexNoise = new SimplexNoise(dotNet35Random2.Next());
		SimplexNoise simplexNoise2 = new SimplexNoise(dotNet35Random2.Next());
		PlanetRawData data = this.planet.data;
		int stride = data.stride;
		int num10 = stride / 2;
		float num11 = this.planet.radius * 3.14159f * 2f / ((float)data.precision * 4f);
		VegeData vegeData = default(VegeData);
		VegeProto[] vegeProtos = PlanetModelingManager.vegeProtos;
		Vector4[] vegeScaleRanges = PlanetModelingManager.vegeScaleRanges;
		short[] vegeHps = PlanetModelingManager.vegeHps;
		this.ComputeRawBiomo();
		for (int i = 0; i < data.dataLength; i++)
		{
			int num12 = i % stride;
			int num13 = i / stride;
			if (num12 > num10)
			{
				num12--;
			}
			if (num13 > num10)
			{
				num13--;
			}
			if (num12 % 2 == 1 && num13 % 2 == 1)
			{
				Vector3 vector = data.vertices[i];
				double num14 = (double)(data.vertices[i].x * this.planet.radius);
				double num15 = (double)(data.vertices[i].y * this.planet.radius);
				double num16 = (double)(data.vertices[i].z * this.planet.radius);
				float num17 = (float)data.heightData[i] * 0.01f;
				float num18 = (float)data.heightData[i + 1 + stride] * 0.01f;
				float num19 = (float)data.heightData[i - 1 + stride] * 0.01f;
				float num20 = (float)data.heightData[i + 1 - stride] * 0.01f;
				float num21 = (float)data.heightData[i - 1 - stride] * 0.01f;
				ushort num22 = data.heightData[i + 1];
				ushort num23 = data.heightData[i - 1];
				ushort num24 = data.heightData[i + stride];
				ushort num25 = data.heightData[i - stride];
				float num26 = (float)data.biomoData[i] * 0.01f;
				float num27 = this.notClampedBiomo[i];
				float num28 = this.planet.radius + 0.15f;
				bool flag = false;
				bool flag2 = true;
				if (PlanetAlgorithm13.diff(num17, num18) > 0.2f)
				{
					flag2 = false;
				}
				if (PlanetAlgorithm13.diff(num17, num19) > 0.2f)
				{
					flag2 = false;
				}
				if (PlanetAlgorithm13.diff(num17, num20) > 0.2f)
				{
					flag2 = false;
				}
				if (PlanetAlgorithm13.diff(num17, num21) > 0.2f)
				{
					flag2 = false;
				}
				double num29 = dotNet35Random2.NextDouble();
				num29 *= num29;
				double num30 = dotNet35Random2.NextDouble();
				float num31 = (float)dotNet35Random2.NextDouble() - 0.5f;
				float num32 = (float)dotNet35Random2.NextDouble() - 0.5f;
				float num33 = (float)Math.Sqrt(dotNet35Random2.NextDouble());
				float num34 = (float)dotNet35Random2.NextDouble() * 360f;
				float num35 = (float)dotNet35Random2.NextDouble();
				float num36 = (float)dotNet35Random2.NextDouble();
				float num37 = 1f;
				float num38 = 0.5f;
				float num39 = 1f;
				int[] array;
				if (!flag)
				{
					if (num27 < 0.3f)
					{
						array = vegetables;
						num37 = num4;
						num38 = num5;
						num39 = num6;
						num = 0.005;
						num2 = 0.02;
						num3 = 0.005;
					}
					else if (num27 >= 2.5f)
					{
						array = vegetables4;
						num37 = num4;
						num38 = num5 + 0.1f;
						num39 = num6;
						num = 0.005;
						num2 = 0.005;
						num3 = 0.005;
					}
					else if (num27 < 0.7f)
					{
						array = vegetables5;
						num37 = num4;
						num38 = num5 + 0.05f;
						num39 = num6;
						num = 0.005;
						num2 = 0.005;
						num3 = 0.005;
					}
					else
					{
						array = vegetables2;
						num37 = num4;
						num38 = num5 + 0.05f;
						num39 = num6;
						num = 0.005;
						num2 = 0.005;
						num3 = 0.005;
					}
				}
				else
				{
					array = null;
				}
				double num40 = simplexNoise.Noise(num14 * num, num15 * num2, num16 * num3) * (double)num37 + (double)num38 + 0.5;
				double num41 = simplexNoise2.Noise(num14 * 0.4, num15 * 0.4, num16 * 0.4) * (double)num7 + (double)num8 + 0.5;
				double num42 = num41 - 0.55;
				double num43 = num41 - 1.1;
				int[] array2;
				double num44;
				int num45;
				if (!flag)
				{
					if (num26 > 1f)
					{
						array2 = vegetables3;
						num44 = num41;
						num45 = ((vegetables6 == null || vegetables6.Length == 0) ? 4 : 2);
					}
					else if (num26 > 0.5f)
					{
						array2 = null;
						num44 = num42;
						num45 = 1;
					}
					else if (num26 > 0f)
					{
						array2 = null;
						num44 = num42;
						num45 = 1;
					}
					else
					{
						array2 = null;
						num44 = num41;
						num45 = 1;
					}
				}
				else
				{
					if (num17 >= num28 - 1f || num17 <= num28 - 2.2f)
					{
						goto IL_09B6;
					}
					array2 = vegetables6;
					num44 = num43;
					num45 = 1;
				}
				if (flag2 && num30 < num40 && array != null && array.Length != 0)
				{
					vegeData.protoId = (short)array[(int)(num29 * (double)array.Length)];
					Quaternion quaternion = Quaternion.FromToRotation(Vector3.up, vector);
					Vector3 vector2 = quaternion * Vector3.forward;
					Vector3 vector3 = quaternion * Vector3.right;
					Vector4 vector4 = vegeScaleRanges[(int)vegeData.protoId];
					Vector3 vector5 = vector * num17;
					Vector3 normalized = (vector3 * num31 + vector2 * num32).normalized;
					float num46 = num33 * num39;
					Vector3 vector6 = normalized * (num46 * num11);
					float num47 = num36 * (vector4.x + vector4.y) + (1f - vector4.x);
					float num48 = (num35 * (vector4.z + vector4.w) + (1f - vector4.z)) * num47;
					vegeData.pos = (vector5 + vector6).normalized;
					num17 = data.QueryHeight(vegeData.pos);
					vegeData.pos *= num17;
					vegeData.rot = Quaternion.FromToRotation(Vector3.up, vegeData.pos.normalized) * Quaternion.AngleAxis(num34, Vector3.up);
					vegeData.scl = new Vector3(num48, num47, num48);
					vegeData.modelIndex = (short)vegeProtos[(int)vegeData.protoId].ModelIndex;
					vegeData.hash.InitHashBits(vegeData.pos.x, vegeData.pos.y, vegeData.pos.z);
					int num49 = data.AddVegeData(vegeData);
					data.vegeIds[i] = (ushort)num49;
				}
				if (num30 < num44 && array2 != null && array2.Length != 0)
				{
					vegeData.protoId = (short)array2[(int)(num29 * (double)array2.Length)];
					Quaternion quaternion2 = Quaternion.FromToRotation(Vector3.up, vector);
					Vector3 vector7 = quaternion2 * Vector3.forward;
					Vector3 vector8 = quaternion2 * Vector3.right;
					Vector4 vector9 = vegeScaleRanges[(int)vegeData.protoId];
					for (int j = 0; j < num45; j++)
					{
						float num50 = (float)dotNet35Random2.NextDouble() - 0.5f;
						float num51 = (float)dotNet35Random2.NextDouble() - 0.5f;
						float num52 = (float)Math.Sqrt(dotNet35Random2.NextDouble());
						float num53 = (float)dotNet35Random2.NextDouble() * 360f;
						float num54 = (float)dotNet35Random2.NextDouble();
						float num55 = (float)dotNet35Random2.NextDouble();
						Vector3 vector10 = vector * num17;
						Vector3 normalized2 = (vector8 * num50 + vector7 * num51).normalized;
						float num56 = num52 * num9;
						Vector3 vector11 = normalized2 * (num56 * num11);
						float num57 = num55 * (vector9.x + vector9.y) + (1f - vector9.x);
						float num58 = (num54 * (vector9.z + vector9.w) + (1f - vector9.z)) * num57;
						vegeData.pos = (vector10 + vector11).normalized;
						num17 = (flag ? num28 : data.QueryHeight(vegeData.pos));
						vegeData.pos *= num17;
						vegeData.rot = Quaternion.FromToRotation(Vector3.up, vegeData.pos.normalized) * Quaternion.AngleAxis(num53, Vector3.up);
						vegeData.scl = new Vector3(num58, num57, num58);
						vegeData.modelIndex = (short)vegeProtos[(int)vegeData.protoId].ModelIndex;
						vegeData.hash.InitHashBits(vegeData.pos.x, vegeData.pos.y, vegeData.pos.z);
						int num59 = data.AddVegeData(vegeData);
						data.vegeIds[i] = (ushort)num59;
					}
				}
			}
			IL_09B6:;
		}
	}

	public override void GenerateVeins()
	{
		PlanetData planet = this.planet;
		lock (planet)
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
							if (num20 >= this.planet.radius && (eveinType != EVeinType.Oil || num20 >= this.planet.radius + 0.5f) && (eveinType > EVeinType.Titanium || num20 <= this.planet.radius + 0.7f))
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

	public void ComputeRawBiomo()
	{
		double num = 0.007 * this.planet.mod_x;
		double num2 = 0.007 * this.planet.mod_x;
		double num3 = 0.007 * this.planet.mod_x;
		SimplexNoise simplexNoise = new SimplexNoise(new DotNet35Random(this.planet.seed).Next());
		this.notClampedBiomo = new float[this.planet.data.dataLength];
		PlanetRawData data = this.planet.data;
		for (int i = 0; i < data.dataLength; i++)
		{
			double num4 = (double)(data.vertices[i].x * this.planet.radius);
			double num5 = (double)(data.vertices[i].y * this.planet.radius);
			double num6 = (double)(data.vertices[i].z * this.planet.radius);
			double num7 = this.Remap(-1.0, 1.0, 0.0, 1.0, simplexNoise.Noise3DFBM(num4 * num, num5 * num2, num6 * num3, 6, 0.5, 2.0));
			num7 = Math.Pow(num7, this.planet.mod_y) * 3.0625;
			num7 = this.Remap(0.0, 2.0, 0.0, 4.0, num7);
			if (num7 < 1.0)
			{
				num7 = Math.Pow(num7, 2.0);
			}
			num7 -= 0.2;
			double num8 = Math.Min(num7, 4.0);
			this.notClampedBiomo[i] = (float)num8;
		}
	}

	private Vector3[] veinVectors = new Vector3[512];

	private EVeinType[] veinVectorTypes = new EVeinType[512];

	private int veinVectorCount;

	private List<Vector2> tmp_vecs = new List<Vector2>(100);

	private float[] notClampedBiomo;
}
