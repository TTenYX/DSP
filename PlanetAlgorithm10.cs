using System;
using UnityEngine;

public class PlanetAlgorithm10 : PlanetAlgorithm
{
	public override void GenerateTerrain(double modX, double modY)
	{
		double num = 0.007;
		double num2 = 0.007;
		double num3 = 0.007;
		DotNet35Random dotNet35Random = new DotNet35Random(this.planet.seed);
		int num4 = dotNet35Random.Next();
		int num5 = dotNet35Random.Next();
		int num6 = dotNet35Random.Next();
		int num7 = dotNet35Random.Next();
		SimplexNoise simplexNoise = new SimplexNoise(num4);
		SimplexNoise simplexNoise2 = new SimplexNoise(num5);
		SimplexNoise simplexNoise3 = new SimplexNoise(num6);
		SimplexNoise simplexNoise4 = new SimplexNoise(num7);
		int num8 = dotNet35Random.Next();
		for (int i = 0; i < 10; i++)
		{
			VectorLF3 vectorLF = RandomTable.SphericNormal(ref num8, 1.0);
			Vector4 vector = new Vector4((float)vectorLF.x, (float)vectorLF.y, (float)vectorLF.z);
			vector.Normalize();
			vector *= this.planet.radius;
			vector.w = (float)(dotNet35Random.NextDouble() * 10.0 + 40.0);
			this.ellipses[i] = vector;
			if (dotNet35Random.NextDouble() > 0.5)
			{
				this.eccentricities[i] = this.Remap(0.0, 1.0, 3.0, 5.0, dotNet35Random.NextDouble());
			}
			else
			{
				this.eccentricities[i] = this.Remap(0.0, 1.0, 0.2, 0.3333333333333333, dotNet35Random.NextDouble());
			}
			this.heights[i] = this.Remap(0.0, 1.0, 1.0, 2.0, dotNet35Random.NextDouble());
		}
		PlanetRawData data = this.planet.data;
		for (int j = 0; j < data.dataLength; j++)
		{
			double num9 = (double)(data.vertices[j].x * this.planet.radius);
			double num10 = (double)(data.vertices[j].y * this.planet.radius);
			double num11 = (double)(data.vertices[j].z * this.planet.radius);
			double num12 = Maths.Levelize(num9 * 0.007, 1.0, 0.0);
			double num13 = Maths.Levelize(num10 * 0.007, 1.0, 0.0);
			double num14 = Maths.Levelize(num11 * 0.007, 1.0, 0.0);
			num12 += simplexNoise3.Noise(num9 * 0.05, num10 * 0.05, num11 * 0.05) * 0.04;
			num13 += simplexNoise3.Noise(num10 * 0.05, num11 * 0.05, num9 * 0.05) * 0.04;
			num14 += simplexNoise3.Noise(num11 * 0.05, num9 * 0.05, num10 * 0.05) * 0.04;
			double num15 = Math.Abs(simplexNoise4.Noise(num12, num13, num14));
			double num16 = (0.16 - num15) * 10.0;
			num16 = ((num16 > 0.0) ? ((num16 > 1.0) ? 1.0 : num16) : 0.0);
			num16 *= num16;
			double num17 = (simplexNoise3.Noise3DFBM(num10 * 0.005, num11 * 0.005, num9 * 0.005, 4, 0.5, 2.0) + 0.22) * 5.0;
			num17 = ((num17 > 0.0) ? ((num17 > 1.0) ? 1.0 : num17) : 0.0);
			double num18 = Math.Abs(simplexNoise4.Noise3DFBM(num12 * 1.5, num13 * 1.5, num14 * 1.5, 2, 0.5, 2.0));
			double num19 = simplexNoise2.Noise3DFBM(num9 * num * 5.0, num10 * num2 * 5.0, num11 * num3 * 5.0, 4, 0.5, 2.0);
			double num20 = num19 * 0.2;
			double num21 = 0.0;
			for (int k = 0; k < 10; k++)
			{
				double num22 = (double)this.ellipses[k].x - num9;
				double num23 = (double)this.ellipses[k].y - num10;
				double num24 = (double)this.ellipses[k].z - num11;
				double num25 = this.eccentricities[k] * num22 * num22 + num23 * num23 + num24 * num24;
				num25 = this.Remap(-1.0, 1.0, 0.2, 5.0, num19) * num25;
				if (num25 < (double)(this.ellipses[k].w * this.ellipses[k].w))
				{
					double num26 = (double)(1f - Mathf.Sqrt((float)(num25 / (double)(this.ellipses[k].w * this.ellipses[k].w))));
					double num27 = 1.0 - num26;
					double num28 = 1.0 - num27 * num27 * num27 * num27 + num20 * 2.0;
					if (num28 < 0.0)
					{
						num28 = 0.0;
					}
					num21 = this.Max(num21, this.heights[k] * num28);
				}
			}
			num9 += Math.Sin(num10 * 0.15) * 2.0;
			num10 += Math.Sin(num11 * 0.15) * 2.0;
			num11 += Math.Sin(num9 * 0.15) * 2.0;
			num9 *= num;
			num10 *= num2;
			num11 *= num3;
			double num29 = (double)Mathf.Pow((float)((simplexNoise.Noise3DFBM(num9 * 0.6, num10 * 0.6, num11 * 0.6, 4, 0.5, 1.8) + 1.0) * 0.5), 1.3f);
			double num30 = simplexNoise2.Noise3DFBM(num9 * 6.0, num10 * 6.0, num11 * 6.0, 5, 0.5, 2.0);
			num30 = this.Remap(-1.0, 1.0, -0.1, 0.15, num30);
			double num31 = simplexNoise2.Noise3DFBM(num9 * 5.0 * 3.0, num10 * 5.0, num11 * 5.0, 1, 0.5, 2.0);
			double num32 = simplexNoise2.Noise3DFBM(num9 * 5.0 * 3.0 + num31 * 0.3, num10 * 5.0 + num31 * 0.3, num11 * 5.0 + num31 * 0.3, 5, 0.5, 2.0) * 0.1;
			num29 = (double)((float)Maths.Levelize(Maths.Levelize4(num29, 1.0, 0.0), 1.0, 0.0));
			num29 = Math.Min(1.0, num29);
			if (num29 <= 0.8)
			{
				if (num29 > 0.4)
				{
					num29 += num32;
				}
				else
				{
					num29 += num30;
				}
			}
			double num33 = num29 * 2.5 - num29 * num21;
			double num34 = this.Max(num33, num30 * 2.0);
			double num35 = (2.0 - num34) / 2.0;
			num34 -= num16 * 1.2 * num17 * num35;
			if (num34 >= 0.0)
			{
				num34 += (num15 * 0.25 + num18 * 0.6) * num35;
			}
			num34 -= 0.1;
			double num36 = num34;
			num36 = this.Max(num36, -1.0);
			num36 = Math.Abs(num36);
			double num37 = 100.0;
			if (num29 < 0.4)
			{
				num36 += this.Remap(-1.0, 1.0, -0.2, 0.2, simplexNoise.Noise3DFBM(num9 * 2.0 + num37, num10 * 2.0 + num37, num11 * 2.0 + num37, 5, 0.5, 2.0));
			}
			data.heightData[j] = (ushort)(((double)this.planet.radius + num34 + 0.1) * 100.0);
			data.biomoData[j] = (byte)Mathf.Clamp((float)(num36 * 100.0), 0f, 200f);
		}
	}

	private double Remap(double sourceMin, double sourceMax, double targetMin, double targetMax, double x)
	{
		return (x - sourceMin) / (sourceMax - sourceMin) * (targetMax - targetMin) + targetMin;
	}

	private double Max(double a, double b)
	{
		if (a <= b)
		{
			return b;
		}
		return a;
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
		float num = 1.3f;
		float num2 = -1f;
		float num3 = 2.5f;
		float num4 = 0.25f;
		float num5 = -0.45f;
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
				float num27 = this.planet.radius - 0.1f;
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
					if (PlanetAlgorithm10.diff(num17, num18) > 0.2f)
					{
						flag2 = false;
					}
					if (PlanetAlgorithm10.diff(num17, num19) > 0.2f)
					{
						flag2 = false;
					}
					if (PlanetAlgorithm10.diff(num17, num20) > 0.2f)
					{
						flag2 = false;
					}
					if (PlanetAlgorithm10.diff(num17, num21) > 0.2f)
					{
						flag2 = false;
					}
					double num28 = dotNet35Random2.NextDouble();
					num28 *= num28;
					double num29 = dotNet35Random2.NextDouble();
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
					double num41 = num40 - 1.1;
					int[] array2;
					double num42;
					int num43;
					if (!flag)
					{
						if (num26 > 1f)
						{
							array2 = null;
							num42 = num40;
							num43 = ((vegetables6 == null || vegetables6.Length == 0) ? 4 : 2);
						}
						else if (num26 > 0.6f)
						{
							array2 = vegetables3;
							num42 = num40 - 0.55;
							num43 = 1;
						}
						else if (num26 > 0f)
						{
							array2 = vegetables4;
							num42 = num40;
							num43 = 2;
						}
						else
						{
							array2 = null;
							num42 = num40;
							num43 = 1;
						}
					}
					else
					{
						if (num17 >= num27 - 1f || num17 <= num27 - 2.2f)
						{
							goto IL_096C;
						}
						array2 = vegetables6;
						num42 = num41;
						num43 = 1;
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
						float num44 = num32 * num38;
						Vector3 vector6 = normalized * (num44 * num11);
						float num45 = num35 * (vector4.x + vector4.y) + (1f - vector4.x);
						float num46 = (num34 * (vector4.z + vector4.w) + (1f - vector4.z)) * num45;
						vegeData.pos = (vector5 + vector6).normalized;
						num17 = data.QueryHeight(vegeData.pos);
						vegeData.pos *= num17;
						vegeData.rot = Quaternion.FromToRotation(Vector3.up, vegeData.pos.normalized) * Quaternion.AngleAxis(num33, Vector3.up);
						vegeData.scl = new Vector3(num46, num45, num46);
						vegeData.modelIndex = (short)vegeProtos[(int)vegeData.protoId].ModelIndex;
						vegeData.hash.InitHashBits(vegeData.pos.x, vegeData.pos.y, vegeData.pos.z);
						int num47 = data.AddVegeData(vegeData);
						data.vegeIds[i] = (ushort)num47;
					}
					if (num29 < num42 && array2 != null && array2.Length != 0)
					{
						vegeData.protoId = (short)array2[(int)(num28 * (double)array2.Length)];
						Quaternion quaternion2 = Quaternion.FromToRotation(Vector3.up, vector);
						Vector3 vector7 = quaternion2 * Vector3.forward;
						Vector3 vector8 = quaternion2 * Vector3.right;
						Vector4 vector9 = vegeScaleRanges[(int)vegeData.protoId];
						for (int j = 0; j < num43; j++)
						{
							float num48 = (float)dotNet35Random2.NextDouble() - 0.5f;
							float num49 = (float)dotNet35Random2.NextDouble() - 0.5f;
							float num50 = (float)Math.Sqrt(dotNet35Random2.NextDouble());
							float num51 = (float)dotNet35Random2.NextDouble() * 360f;
							float num52 = (float)dotNet35Random2.NextDouble();
							float num53 = (float)dotNet35Random2.NextDouble();
							Vector3 vector10 = vector * num17;
							Vector3 normalized2 = (vector8 * num48 + vector7 * num49).normalized;
							float num54 = num50 * num9;
							Vector3 vector11 = normalized2 * (num54 * num11);
							float num55 = num53 * (vector9.x + vector9.y) + (1f - vector9.x);
							float num56 = (num52 * (vector9.z + vector9.w) + (1f - vector9.z)) * num55;
							vegeData.pos = (vector10 + vector11).normalized;
							num17 = (flag ? num27 : data.QueryHeight(vegeData.pos));
							vegeData.pos *= num17;
							vegeData.rot = Quaternion.FromToRotation(Vector3.up, vegeData.pos.normalized) * Quaternion.AngleAxis(num51, Vector3.up);
							vegeData.scl = new Vector3(num56, num55, num56);
							vegeData.modelIndex = (short)vegeProtos[(int)vegeData.protoId].ModelIndex;
							vegeData.hash.InitHashBits(vegeData.pos.x, vegeData.pos.y, vegeData.pos.z);
							int num57 = data.AddVegeData(vegeData);
							data.vegeIds[i] = (ushort)num57;
						}
					}
				}
			}
			IL_096C:;
		}
	}

	private const int kCircleCount = 10;

	private Vector4[] ellipses = new Vector4[10];

	private double[] eccentricities = new double[10];

	private double[] heights = new double[10];
}
