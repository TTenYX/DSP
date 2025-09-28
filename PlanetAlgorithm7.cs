using System;
using System.Collections.Generic;
using UnityEngine;

public class PlanetAlgorithm7 : PlanetAlgorithm
{
	public override void GenerateTerrain(double modX, double modY)
	{
		double num = 0.008;
		double num2 = 0.01;
		double num3 = 0.01;
		double num4 = 3.0;
		double num5 = -2.4;
		double num6 = 0.9;
		double num7 = 0.5;
		double num8 = 2.5;
		double num9 = 0.3;
		DotNet35Random dotNet35Random = new DotNet35Random(this.planet.seed);
		int num10 = dotNet35Random.Next();
		int num11 = dotNet35Random.Next();
		SimplexNoise simplexNoise = new SimplexNoise(num10);
		SimplexNoise simplexNoise2 = new SimplexNoise(num11);
		PlanetRawData data = this.planet.data;
		for (int i = 0; i < data.dataLength; i++)
		{
			double num12 = (double)(data.vertices[i].x * this.planet.radius);
			double num13 = (double)(data.vertices[i].y * this.planet.radius);
			double num14 = (double)(data.vertices[i].z * this.planet.radius);
			double num15 = simplexNoise.Noise3DFBM(num12 * num, num13 * num2, num14 * num3, 6, 0.5, 2.0) * num4 + num5;
			double num16 = simplexNoise2.Noise3DFBM(num12 * 0.0025, num13 * 0.0025, num14 * 0.0025, 3, 0.5, 2.0) * num4 * num6 + num7;
			double num17 = ((num16 > 0.0) ? (num16 * 0.5) : num16);
			double num18 = num15 + num17;
			double num19 = ((num18 > 0.0) ? (num18 * 0.5) : (num18 * 1.6));
			double num20 = ((num19 > 0.0) ? Maths.Levelize3(num19, 0.7, 0.0) : Maths.Levelize2(num19, 0.5, 0.0));
			double num21 = simplexNoise2.Noise3DFBM(num12 * num * 2.5, num13 * num2 * 8.0, num14 * num3 * 2.5, 2, 0.5, 2.0) * 0.6 - 0.3;
			double num22 = num19 * num8 + num21 + num9;
			double num23 = ((num22 < 1.0) ? num22 : ((num22 - 1.0) * 0.8 + 1.0));
			double num24 = num20;
			double num25 = num23;
			data.heightData[i] = (ushort)(((double)this.planet.radius + num24) * 100.0);
			data.biomoData[i] = (byte)Mathf.Clamp((float)(num25 * 100.0), 0f, 200f);
		}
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
		float num = 1.3f;
		float num2 = -0.5f;
		float num3 = 2.5f;
		float num4 = 4f;
		float num5 = 0.5f;
		float num6 = 1f;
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
				float num22 = (float)data.biomoData[i] * 0.01f;
				bool flag = true;
				if (PlanetAlgorithm7.diff(num17, num18) > 0.2f)
				{
					flag = false;
				}
				if (PlanetAlgorithm7.diff(num17, num19) > 0.2f)
				{
					flag = false;
				}
				if (PlanetAlgorithm7.diff(num17, num20) > 0.2f)
				{
					flag = false;
				}
				if (PlanetAlgorithm7.diff(num17, num21) > 0.2f)
				{
					flag = false;
				}
				double num23 = dotNet35Random2.NextDouble();
				num23 *= num23;
				double num24 = dotNet35Random2.NextDouble();
				float num25 = (float)dotNet35Random2.NextDouble() - 0.5f;
				float num26 = (float)dotNet35Random2.NextDouble() - 0.5f;
				float num27 = (float)Math.Sqrt(dotNet35Random2.NextDouble());
				float num28 = (float)dotNet35Random2.NextDouble() * 360f;
				float num29 = (float)dotNet35Random2.NextDouble();
				float num30 = (float)dotNet35Random2.NextDouble();
				int[] array;
				float num31;
				float num32;
				float num33;
				if (num22 < 0.8f)
				{
					array = vegetables;
					num31 = num;
					num32 = num2;
					num33 = num3;
				}
				else if (num22 < 2f)
				{
					array = vegetables2;
					num31 = num4;
					num32 = num5;
					num33 = num6;
				}
				else
				{
					array = vegetables6;
					num31 = num4;
					num32 = num5;
					num33 = num6;
				}
				double num34 = simplexNoise.Noise(num14 * 0.07, num15 * 0.07, num16 * 0.07) * (double)num31 + (double)num32 + 0.5;
				double num35 = simplexNoise2.Noise(num14 * 0.4, num15 * 0.4, num16 * 0.4) * (double)num7 + (double)num8 + 0.5;
				double num36 = num35 - 0.55;
				int[] array2;
				double num37;
				int num38;
				if (num22 > 1f)
				{
					array2 = vegetables3;
					num37 = num35;
					num38 = 4;
				}
				else if (num22 > 0.5f)
				{
					array2 = vegetables4;
					num37 = num36;
					num38 = 1;
				}
				else if (num22 > 0f)
				{
					array2 = vegetables5;
					num37 = num36;
					num38 = 1;
				}
				else
				{
					array2 = null;
					num37 = num35;
					num38 = 1;
				}
				if (flag && num24 < num34 && array != null && array.Length != 0)
				{
					vegeData.protoId = (short)array[(int)(num23 * (double)array.Length)];
					Quaternion quaternion = Quaternion.FromToRotation(Vector3.up, vector);
					Vector3 vector2 = quaternion * Vector3.forward;
					Vector3 vector3 = quaternion * Vector3.right;
					Vector4 vector4 = vegeScaleRanges[(int)vegeData.protoId];
					Vector3 vector5 = vector * num17;
					Vector3 normalized = (vector3 * num25 + vector2 * num26).normalized;
					float num39 = num27 * num33;
					Vector3 vector6 = normalized * (num39 * num11);
					float num40 = num30 * (vector4.x + vector4.y) + (1f - vector4.x);
					float num41 = (num29 * (vector4.z + vector4.w) + (1f - vector4.z)) * num40;
					vegeData.pos = (vector5 + vector6).normalized;
					num17 = data.QueryHeight(vegeData.pos);
					vegeData.pos *= num17;
					vegeData.rot = Quaternion.FromToRotation(Vector3.up, vegeData.pos.normalized) * Quaternion.AngleAxis(num28, Vector3.up);
					vegeData.scl = new Vector3(num41, num40, num41);
					vegeData.modelIndex = (short)vegeProtos[(int)vegeData.protoId].ModelIndex;
					vegeData.hash.InitHashBits(vegeData.pos.x, vegeData.pos.y, vegeData.pos.z);
					int num42 = data.AddVegeData(vegeData);
					data.vegeIds[i] = (ushort)num42;
				}
				if (num24 < num37 && array2 != null && array2.Length != 0)
				{
					vegeData.protoId = (short)array2[(int)(num23 * (double)array2.Length)];
					Quaternion quaternion2 = Quaternion.FromToRotation(Vector3.up, vector);
					Vector3 vector7 = quaternion2 * Vector3.forward;
					Vector3 vector8 = quaternion2 * Vector3.right;
					Vector4 vector9 = vegeScaleRanges[(int)vegeData.protoId];
					for (int j = 0; j < num38; j++)
					{
						float num43 = (float)dotNet35Random2.NextDouble() - 0.5f;
						float num44 = (float)dotNet35Random2.NextDouble() - 0.5f;
						float num45 = (float)Math.Sqrt(dotNet35Random2.NextDouble());
						float num46 = (float)dotNet35Random2.NextDouble() * 360f;
						float num47 = (float)dotNet35Random2.NextDouble();
						float num48 = (float)dotNet35Random2.NextDouble();
						Vector3 vector10 = vector * num17;
						Vector3 normalized2 = (vector8 * num43 + vector7 * num44).normalized;
						float num49 = num45 * num9;
						Vector3 vector11 = normalized2 * (num49 * num11);
						float num50 = num48 * (vector9.x + vector9.y) + (1f - vector9.x);
						float num51 = (num47 * (vector9.z + vector9.w) + (1f - vector9.z)) * num50;
						vegeData.pos = (vector10 + vector11).normalized;
						num17 = data.QueryHeight(vegeData.pos);
						vegeData.pos *= num17;
						vegeData.rot = Quaternion.FromToRotation(Vector3.up, vegeData.pos.normalized) * Quaternion.AngleAxis(num46, Vector3.up);
						vegeData.scl = new Vector3(num51, num50, num51);
						vegeData.modelIndex = (short)vegeProtos[(int)vegeData.protoId].ModelIndex;
						vegeData.hash.InitHashBits(vegeData.pos.x, vegeData.pos.y, vegeData.pos.z);
						int num52 = data.AddVegeData(vegeData);
						data.vegeIds[i] = (ushort)num52;
					}
				}
			}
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
				dotNet35Random.Next();
				DotNet35Random dotNet35Random2 = new DotNet35Random(dotNet35Random.Next());
				PlanetRawData data = this.planet.data;
				float num = 2.1f / this.planet.radius;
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
				float num2 = 1f;
				ESpectrType spectr = this.planet.star.spectr;
				EStarType type = this.planet.star.type;
				if (type == EStarType.MainSeqStar)
				{
					if (spectr == ESpectrType.M)
					{
						num2 = 2.5f;
					}
					else if (spectr == ESpectrType.K)
					{
						num2 = 1f;
					}
					else if (spectr == ESpectrType.G)
					{
						num2 = 0.7f;
					}
					else if (spectr == ESpectrType.F)
					{
						num2 = 0.6f;
					}
					else if (spectr == ESpectrType.A)
					{
						num2 = 1f;
					}
					else if (spectr == ESpectrType.B)
					{
						num2 = 0.4f;
					}
					else if (spectr == ESpectrType.O)
					{
						num2 = 1.6f;
					}
				}
				else if (type == EStarType.GiantStar)
				{
					num2 = 2.5f;
				}
				else if (type == EStarType.WhiteDwarf)
				{
					num2 = 3.5f;
					array[9]++;
					array[9]++;
					int num3 = 1;
					while (num3 < 12 && dotNet35Random.NextDouble() < 0.44999998807907104)
					{
						array[9]++;
						num3++;
					}
					array2[9] = 0.7f;
					array3[9] = 1f;
					array[10]++;
					array[10]++;
					int num4 = 1;
					while (num4 < 12 && dotNet35Random.NextDouble() < 0.44999998807907104)
					{
						array[10]++;
						num4++;
					}
					array2[10] = 0.7f;
					array3[10] = 1f;
					array[12]++;
					int num5 = 1;
					while (num5 < 12 && dotNet35Random.NextDouble() < 0.5)
					{
						array[12]++;
						num5++;
					}
					array2[12] = 0.7f;
					array3[12] = 0.3f;
				}
				else if (type == EStarType.NeutronStar)
				{
					num2 = 4.5f;
					array[14]++;
					int num6 = 1;
					while (num6 < 12 && dotNet35Random.NextDouble() < 0.6499999761581421)
					{
						array[14]++;
						num6++;
					}
					array2[14] = 0.7f;
					array3[14] = 0.3f;
				}
				else if (type == EStarType.BlackHole)
				{
					num2 = 5f;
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
				for (int i = 0; i < themeProto.RareVeins.Length; i++)
				{
					int num8 = themeProto.RareVeins[i];
					float num9 = ((this.planet.star.index == 0) ? themeProto.RareSettings[i * 4] : themeProto.RareSettings[i * 4 + 1]);
					float num10 = themeProto.RareSettings[i * 4 + 2];
					float num11 = themeProto.RareSettings[i * 4 + 3];
					float num12 = num11;
					num9 = 1f - Mathf.Pow(1f - num9, num2);
					num11 = 1f - Mathf.Pow(1f - num11, num2);
					num12 = 1f - Mathf.Pow(1f - num12, num2);
					if (dotNet35Random.NextDouble() < (double)num9)
					{
						array[num8]++;
						array2[num8] = num11;
						array3[num8] = num11;
						int num13 = 1;
						while (num13 < 12 && dotNet35Random.NextDouble() < (double)num10)
						{
							array[num8]++;
							num13++;
						}
					}
				}
				bool flag2 = this.planet.galaxy.birthPlanetId == this.planet.id;
				float num14 = this.planet.star.resourceCoef;
				bool isInfiniteResource = GameMain.data.gameDesc.isInfiniteResource;
				bool isRareResource = GameMain.data.gameDesc.isRareResource;
				if (flag2)
				{
					num14 *= 0.6666667f;
				}
				else if (isRareResource)
				{
					if (num14 > 1f)
					{
						num14 = Mathf.Pow(num14, 0.8f);
					}
					num14 *= 0.7f;
				}
				float num15 = 1f;
				num15 *= 1.1f;
				Array.Clear(this.veinVectors, 0, this.veinVectors.Length);
				Array.Clear(this.veinVectorTypes, 0, this.veinVectorTypes.Length);
				this.veinVectorCount = 0;
				Vector3 vector;
				if (this.planet.galaxy.birthPlanetId == this.planet.id)
				{
					Pose pose = this.planet.PredictPose(120.0);
					vector = Maths.QInvRotateLF(pose.rotation, this.planet.star.uPosition - pose.position * 40000.0);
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
				int num16 = 1;
				while (num16 < 15 && this.veinVectorCount < this.veinVectors.Length)
				{
					EVeinType eveinType = (EVeinType)num16;
					int num17 = array[num16];
					if (num17 > 1)
					{
						num17 += dotNet35Random2.Next(-1, 2);
					}
					for (int j = 0; j < num17; j++)
					{
						int num18 = 0;
						Vector3 vector2 = Vector3.zero;
						bool flag3 = false;
						while (num18++ < 200)
						{
							vector2.x = (float)dotNet35Random2.NextDouble() * 2f - 1f;
							vector2.y = (float)dotNet35Random2.NextDouble() * 2f - 1f;
							vector2.z = (float)dotNet35Random2.NextDouble() * 2f - 1f;
							if (eveinType != EVeinType.Oil)
							{
								vector2 += vector;
							}
							vector2.Normalize();
							if (eveinType != EVeinType.Bamboo || data.QueryHeight(vector2) <= this.planet.realRadius - 4f)
							{
								bool flag4 = false;
								float num19 = ((eveinType == EVeinType.Oil) ? 100f : 196f);
								for (int k = 0; k < this.veinVectorCount; k++)
								{
									if ((this.veinVectors[k] - vector2).sqrMagnitude < num * num * num19)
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
					num16++;
				}
				data.veinCursor = 1;
				this.tmp_vecs.Clear();
				VeinData veinData = default(VeinData);
				for (int l = 0; l < this.veinVectorCount; l++)
				{
					this.tmp_vecs.Clear();
					Vector3 normalized = this.veinVectors[l].normalized;
					EVeinType eveinType2 = this.veinVectorTypes[l];
					int num20 = (int)eveinType2;
					Quaternion quaternion = Quaternion.FromToRotation(Vector3.up, normalized);
					Vector3 vector3 = quaternion * Vector3.right;
					Vector3 vector4 = quaternion * Vector3.forward;
					this.tmp_vecs.Add(Vector2.zero);
					int num21 = Mathf.RoundToInt(array2[num20] * (float)dotNet35Random2.Next(20, 25));
					if (eveinType2 == EVeinType.Oil)
					{
						num21 = 1;
					}
					int num22 = 0;
					while (num22++ < 20)
					{
						int count = this.tmp_vecs.Count;
						int num23 = 0;
						while (num23 < count && this.tmp_vecs.Count < num21)
						{
							if (this.tmp_vecs[num23].sqrMagnitude <= 36f)
							{
								double num24 = dotNet35Random2.NextDouble() * 3.141592653589793 * 2.0;
								Vector2 vector5 = new Vector2((float)Math.Cos(num24), (float)Math.Sin(num24));
								vector5 += this.tmp_vecs[num23] * 0.2f;
								vector5.Normalize();
								Vector2 vector6 = this.tmp_vecs[num23] + vector5;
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
							num23++;
						}
						if (this.tmp_vecs.Count >= num21)
						{
							break;
						}
					}
					float num25 = num14;
					if (eveinType2 == EVeinType.Oil)
					{
						num25 = Mathf.Pow(num14, 0.5f);
					}
					int num26 = Mathf.RoundToInt(array3[num20] * 100000f * num25);
					if (num26 < 20)
					{
						num26 = 20;
					}
					int num27 = ((num26 < 16000) ? Mathf.FloorToInt((float)num26 * 0.9375f) : 15000);
					int num28 = num26 - num27;
					int num29 = num26 + num27 + 1;
					for (int n = 0; n < this.tmp_vecs.Count; n++)
					{
						Vector3 vector7 = (this.tmp_vecs[n].x * vector3 + this.tmp_vecs[n].y * vector4) * num;
						veinData.type = eveinType2;
						veinData.groupIndex = (short)(l + 1);
						veinData.modelIndex = (short)dotNet35Random2.Next(veinModelIndexs[num20], veinModelIndexs[num20] + veinModelCounts[num20]);
						veinData.amount = Mathf.RoundToInt((float)dotNet35Random2.Next(num28, num29) * num15);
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
						veinData.productId = veinProducts[num20];
						veinData.pos = normalized + vector7;
						if (veinData.type == EVeinType.Oil)
						{
							veinData.pos = this.planet.aux.RawSnap(veinData.pos);
						}
						veinData.minerCount = 0;
						float num30 = data.QueryHeight(veinData.pos);
						data.EraseVegetableAtPoint(veinData.pos);
						veinData.pos = veinData.pos.normalized * num30;
						data.AddVeinData(veinData);
					}
				}
				this.tmp_vecs.Clear();
			}
		}
	}

	private static float diff(float a, float b)
	{
		if (a <= b)
		{
			return b - a;
		}
		return a - b;
	}

	private Vector3[] veinVectors = new Vector3[512];

	private EVeinType[] veinVectorTypes = new EVeinType[512];

	private int veinVectorCount;

	private List<Vector2> tmp_vecs = new List<Vector2>(100);
}
