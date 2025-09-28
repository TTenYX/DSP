using System;
using UnityEngine;

public class PlanetAlgorithm9 : PlanetAlgorithm
{
	public override void GenerateTerrain(double modX, double modY)
	{
		double num = 0.01;
		double num2 = 0.012;
		double num3 = 0.01;
		double num4 = 3.0;
		double num5 = -0.2;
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
			double num15 = simplexNoise.Noise3DFBM(num12 * num * 0.75, num13 * num2 * 0.5, num14 * num3 * 0.75, 6, 0.5, 2.0) * num4 + num5;
			double num16 = simplexNoise2.Noise3DFBM(num12 * 0.0025, num13 * 0.0025, num14 * 0.0025, 3, 0.5, 2.0) * num4 * num6 + num7;
			double num17 = ((num16 > 0.0) ? (num16 * 0.5) : num16);
			double num18 = num15 + num17;
			double num19 = ((num18 > 0.0) ? (num18 * 0.5) : (num18 * 1.6));
			double num20 = ((num19 > 0.0) ? Maths.Levelize3(num19, 0.7, 0.0) : Maths.Levelize2(num19, 0.5, 0.0));
			num20 += 0.618;
			num20 = ((num20 > -1.0) ? (num20 * 1.5) : (num20 * 4.0));
			double num21 = simplexNoise2.Noise3DFBM(num12 * num * 2.5, num13 * num2 * 8.0, num14 * num3 * 2.5, 2, 0.5, 2.0) * 0.6 - 0.3;
			double num22 = num19 * num8 + num21 + num9;
			double num23 = Maths.Levelize(num19 + 0.7, 1.0, 0.0);
			double num24 = simplexNoise.Noise3DFBM(num12 * num * modX, num13 * num2 * modX, num14 * num3 * modX, 6, 0.5, 2.0) * num4 + num5;
			double num25 = simplexNoise2.Noise3DFBM(num12 * 0.0025, num13 * 0.0025, num14 * 0.0025, 3, 0.5, 2.0) * num4 * num6 + num7;
			double num26 = ((num25 > 0.0) ? (num25 * 0.5) : num25);
			double num27 = (num24 + num26 + 5.0) * 0.13;
			num27 = Math.Pow(num27, 6.0) * 24.0 - 24.0;
			double num28 = ((num20 >= -modY) ? 0.0 : Math.Pow(Math.Min(Math.Abs(num20 + modY) / 5.0, 1.0), 1.0));
			double num29 = num20 * (1.0 - num28) + num27 * num28;
			num29 = ((num29 > 0.0) ? (num29 * 0.5) : num29);
			double num30 = simplexNoise2.Noise3DFBM(num12 * num * 1.5, num13 * num2 * 2.0, num14 * num3 * 1.5, 6, 0.5, 2.0) * num4 + num5;
			num30 = Math.Max(num30 + 1.0, -0.99);
			num30 = ((num30 > 0.0) ? (num30 * 0.25) : num30);
			double num31 = Math.Max(num23, 0.0);
			double num32 = (double)Mathf.Clamp01((float)(num31 - 1.0));
			num31 = ((num31 > 1.0) ? (num32 * num30 * 1.15 + 1.0) : num31);
			num31 = Math.Min(num31, 2.0);
			data.heightData[i] = (ushort)(((double)this.planet.radius + num29 + 0.2) * 100.0);
			data.biomoData[i] = (byte)Mathf.Clamp((float)(num31 * 100.0), 0f, 200f);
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
				float num22 = (float)data.heightData[i + 1] * 0.01f;
				float num23 = (float)data.heightData[i - 1] * 0.01f;
				float num24 = (float)data.heightData[i + stride] * 0.01f;
				float num25 = (float)data.heightData[i - stride] * 0.01f;
				float num26 = (float)data.biomoData[i] * 0.01f;
				float num27 = this.planet.radius + 0.15f;
				bool flag = false;
				if (num17 < num27)
				{
					flag = true;
				}
				else if (num18 < num27)
				{
					flag = true;
				}
				else if (num19 < num27)
				{
					flag = true;
				}
				else if (num20 < num27)
				{
					flag = true;
				}
				else if (num21 < num27)
				{
					flag = true;
				}
				else if (num22 < num27)
				{
					flag = true;
				}
				else if (num23 < num27)
				{
					flag = true;
				}
				else if (num24 < num27)
				{
					flag = true;
				}
				else if (num25 < num27)
				{
					flag = true;
				}
				if (!flag || (vegetables6 != null && vegetables6.Length != 0))
				{
					bool flag2 = true;
					if (PlanetAlgorithm9.diff(num17, num18) > 0.2f)
					{
						flag2 = false;
					}
					if (PlanetAlgorithm9.diff(num17, num19) > 0.2f)
					{
						flag2 = false;
					}
					if (PlanetAlgorithm9.diff(num17, num20) > 0.2f)
					{
						flag2 = false;
					}
					if (PlanetAlgorithm9.diff(num17, num21) > 0.2f)
					{
						flag2 = false;
					}
					double num28 = dotNet35Random2.NextDouble();
					num28 *= num28;
					double num29 = dotNet35Random2.NextDouble() + 2.0;
					float num30 = (float)dotNet35Random2.NextDouble() - 0.5f;
					float num31 = (float)dotNet35Random2.NextDouble() - 0.5f;
					float num32 = (float)Math.Sqrt(dotNet35Random2.NextDouble());
					float num33 = (float)dotNet35Random2.NextDouble() * 360f;
					float num34 = (float)dotNet35Random2.NextDouble();
					float num35 = (float)dotNet35Random2.NextDouble();
					float num36 = 1f;
					float num37 = 0.5f;
					float num38 = 1f;
					int[] array;
					if (!flag)
					{
						if (num26 < 0.8f)
						{
							array = vegetables;
							num36 = num;
							num37 = num2;
							num38 = num3;
						}
						else
						{
							array = vegetables2;
							num36 = num4;
							num37 = num5;
							num38 = num6;
						}
					}
					else
					{
						array = null;
					}
					double num39 = simplexNoise.Noise(num14 * 0.07, num15 * 0.07, num16 * 0.07) * (double)num36 + (double)num37 + 0.5;
					double num40 = simplexNoise2.Noise(num14 * 0.4, num15 * 0.4, num16 * 0.4) * (double)num7 + (double)num8 + 0.5;
					double num41 = num40 - 0.55;
					double num42 = num40 - 1.1;
					int[] array2;
					double num43;
					int num44;
					if (!flag)
					{
						if (num26 > 1f)
						{
							array2 = vegetables3;
							num43 = num40;
							num44 = ((vegetables6 == null || vegetables6.Length == 0) ? 4 : 2);
						}
						else if (num26 > 0.5f)
						{
							array2 = vegetables4;
							num43 = num41;
							num44 = 1;
						}
						else if (num26 > 0f)
						{
							array2 = vegetables5;
							num43 = num41;
							num44 = 1;
						}
						else
						{
							array2 = null;
							num43 = num40;
							num44 = 1;
						}
					}
					else
					{
						if (num17 >= num27 - 1f || num17 <= num27 - 2.2f)
						{
							goto IL_097C;
						}
						array2 = vegetables6;
						num43 = num42;
						num44 = 1;
					}
					if (flag2 && num29 < num39 && array != null && array.Length != 0)
					{
						vegeData.protoId = (short)array[(int)(num28 * (double)array.Length)];
						Quaternion quaternion = Quaternion.FromToRotation(Vector3.up, vector);
						Vector3 vector2 = quaternion * Vector3.forward;
						Vector3 vector3 = quaternion * Vector3.right;
						Vector4 vector4 = vegeScaleRanges[(int)vegeData.protoId];
						Vector3 vector5 = vector * num17;
						Vector3 normalized = (vector3 * num30 + vector2 * num31).normalized;
						float num45 = num32 * num38;
						Vector3 vector6 = normalized * (num45 * num11);
						float num46 = num35 * (vector4.x + vector4.y) + (1f - vector4.x);
						float num47 = (num34 * (vector4.z + vector4.w) + (1f - vector4.z)) * num46;
						vegeData.pos = (vector5 + vector6).normalized;
						num17 = data.QueryHeight(vegeData.pos);
						vegeData.pos *= num17;
						vegeData.rot = Quaternion.FromToRotation(Vector3.up, vegeData.pos.normalized) * Quaternion.AngleAxis(num33, Vector3.up);
						vegeData.scl = new Vector3(num47, num46, num47);
						vegeData.modelIndex = (short)vegeProtos[(int)vegeData.protoId].ModelIndex;
						vegeData.hash.InitHashBits(vegeData.pos.x, vegeData.pos.y, vegeData.pos.z);
						int num48 = data.AddVegeData(vegeData);
						data.vegeIds[i] = (ushort)num48;
					}
					if (num29 < num43 && array2 != null && array2.Length != 0)
					{
						vegeData.protoId = (short)array2[(int)(num28 * (double)array2.Length)];
						Quaternion quaternion2 = Quaternion.FromToRotation(Vector3.up, vector);
						Vector3 vector7 = quaternion2 * Vector3.forward;
						Vector3 vector8 = quaternion2 * Vector3.right;
						Vector4 vector9 = vegeScaleRanges[(int)vegeData.protoId];
						for (int j = 0; j < num44; j++)
						{
							float num49 = (float)dotNet35Random2.NextDouble() - 0.5f;
							float num50 = (float)dotNet35Random2.NextDouble() - 0.5f;
							float num51 = (float)Math.Sqrt(dotNet35Random2.NextDouble());
							float num52 = (float)dotNet35Random2.NextDouble() * 360f;
							float num53 = (float)dotNet35Random2.NextDouble();
							float num54 = (float)dotNet35Random2.NextDouble();
							Vector3 vector10 = vector * num17;
							Vector3 normalized2 = (vector8 * num49 + vector7 * num50).normalized;
							float num55 = num51 * num9;
							Vector3 vector11 = normalized2 * (num55 * num11);
							float num56 = num54 * (vector9.x + vector9.y) + (1f - vector9.x);
							float num57 = (num53 * (vector9.z + vector9.w) + (1f - vector9.z)) * num56;
							vegeData.pos = (vector10 + vector11).normalized;
							num17 = (flag ? num27 : data.QueryHeight(vegeData.pos));
							vegeData.pos *= num17;
							vegeData.rot = Quaternion.FromToRotation(Vector3.up, vegeData.pos.normalized) * Quaternion.AngleAxis(num52, Vector3.up);
							vegeData.scl = new Vector3(num57, num56, num57);
							vegeData.modelIndex = (short)vegeProtos[(int)vegeData.protoId].ModelIndex;
							vegeData.hash.InitHashBits(vegeData.pos.x, vegeData.pos.y, vegeData.pos.z);
							int num58 = data.AddVegeData(vegeData);
							data.vegeIds[i] = (ushort)num58;
						}
					}
				}
			}
			IL_097C:;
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
}
