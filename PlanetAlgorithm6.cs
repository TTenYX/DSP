using System;
using UnityEngine;

public class PlanetAlgorithm6 : PlanetAlgorithm
{
	public override void GenerateTerrain(double modX, double modY)
	{
		DotNet35Random dotNet35Random = new DotNet35Random(this.planet.seed);
		int num = dotNet35Random.Next();
		int num2 = dotNet35Random.Next();
		SimplexNoise simplexNoise = new SimplexNoise(num);
		SimplexNoise simplexNoise2 = new SimplexNoise(num2);
		PlanetRawData data = this.planet.data;
		for (int i = 0; i < data.dataLength; i++)
		{
			double num3 = (double)(data.vertices[i].x * this.planet.radius);
			double num4 = (double)(data.vertices[i].y * this.planet.radius);
			double num5 = (double)(data.vertices[i].z * this.planet.radius);
			double num6 = 0.0;
			double num7 = Maths.Levelize(num3 * 0.007, 1.0, 0.0);
			double num8 = Maths.Levelize(num4 * 0.007, 1.0, 0.0);
			double num9 = Maths.Levelize(num5 * 0.007, 1.0, 0.0);
			num7 += simplexNoise.Noise(num3 * 0.05, num4 * 0.05, num5 * 0.05) * 0.04;
			num8 += simplexNoise.Noise(num4 * 0.05, num5 * 0.05, num3 * 0.05) * 0.04;
			num9 += simplexNoise.Noise(num5 * 0.05, num3 * 0.05, num4 * 0.05) * 0.04;
			double num10 = Math.Abs(simplexNoise2.Noise(num7, num8, num9));
			double num11 = (0.16 - num10) * 10.0;
			num11 = ((num11 > 0.0) ? ((num11 > 1.0) ? 1.0 : num11) : 0.0);
			num11 *= num11;
			double num12 = (simplexNoise.Noise3DFBM(num4 * 0.005, num5 * 0.005, num3 * 0.005, 4, 0.5, 2.0) + 0.22) * 5.0;
			num12 = ((num12 > 0.0) ? ((num12 > 1.0) ? 1.0 : num12) : 0.0);
			double num13 = Math.Abs(simplexNoise2.Noise3DFBM(num7 * 1.5, num8 * 1.5, num9 * 1.5, 2, 0.5, 2.0));
			num6 -= num11 * 1.2 * num12;
			if (num6 >= 0.0)
			{
				num6 += num10 * 0.25 + num13 * 0.6;
			}
			num6 -= 0.1;
			double num14 = -0.3 - num6;
			if (num14 > 0.0)
			{
				num14 = ((num14 > 1.0) ? 1.0 : num14);
				num14 = (3.0 - num14 - num14) * num14 * num14;
				num6 = -0.3 - num14 * 3.700000047683716;
			}
			double num15 = ((num11 > 0.30000001192092896) ? num11 : 0.30000001192092896);
			num15 = Maths.Levelize(num15, 0.7, 0.0);
			num6 = ((num6 > -0.800000011920929) ? num6 : ((-num15 - num10) * 0.8999999761581421));
			num6 = ((num6 > -1.2000000476837158) ? num6 : (-1.2000000476837158));
			double num16 = num6 * num11;
			num16 += num10 * 2.1 + 0.800000011920929;
			if (num16 > 1.7000000476837158 && num16 < 2.0)
			{
				num16 = 2.0;
			}
			data.heightData[i] = (ushort)(((double)this.planet.radius + num6 + 0.2) * 100.0);
			data.biomoData[i] = (byte)Mathf.Clamp((float)(num16 * 100.0), 0f, 200f);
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
				float num27 = this.planet.radius + 0.2f;
				if (num17 >= num27 && num18 >= num27 && num19 >= num27 && num20 >= num27 && num21 >= num27 && num22 >= num27 && num23 >= num27 && num24 >= num27 && num25 >= num27)
				{
					bool flag = true;
					if (PlanetAlgorithm6.diff(num17, num18) > 0.2f)
					{
						flag = false;
					}
					if (PlanetAlgorithm6.diff(num17, num19) > 0.2f)
					{
						flag = false;
					}
					if (PlanetAlgorithm6.diff(num17, num20) > 0.2f)
					{
						flag = false;
					}
					if (PlanetAlgorithm6.diff(num17, num21) > 0.2f)
					{
						flag = false;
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
					int[] array;
					float num36;
					float num37;
					float num38;
					if (num26 < 0.8f)
					{
						array = vegetables;
						num36 = num;
						num37 = num2;
						num38 = num3;
					}
					else if (num26 < 2f)
					{
						array = vegetables2;
						num36 = num4;
						num37 = num5;
						num38 = num6;
					}
					else
					{
						array = vegetables6;
						num36 = num4;
						num37 = num5;
						num38 = num6;
					}
					double num39 = simplexNoise.Noise(num14 * 0.07, num15 * 0.07, num16 * 0.07) * (double)num36 + (double)num37 + 0.5;
					double num40 = simplexNoise2.Noise(num14 * 0.4, num15 * 0.4, num16 * 0.4) * (double)num7 + (double)num8 + 0.5;
					double num41 = num40 - 0.55;
					int[] array2;
					double num42;
					int num43;
					if (num26 > 1f)
					{
						array2 = vegetables3;
						num42 = num40;
						num43 = 4;
					}
					else if (num26 > 0.5f)
					{
						array2 = vegetables4;
						num42 = num41;
						num43 = 1;
					}
					else if (num26 > 0f)
					{
						array2 = vegetables5;
						num42 = num41;
						num43 = 1;
					}
					else
					{
						array2 = null;
						num42 = num40;
						num43 = 1;
					}
					if (flag && num29 < num39 && array != null && array.Length != 0)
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
							num17 = data.QueryHeight(vegeData.pos);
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
