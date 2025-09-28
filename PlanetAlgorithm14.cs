using System;
using UnityEngine;

public class PlanetAlgorithm14 : PlanetAlgorithm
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
		PlanetRawData data = this.planet.data;
		for (int i = 0; i < data.dataLength; i++)
		{
			double num8 = (double)(data.vertices[i].x * this.planet.radius);
			double num9 = (double)(data.vertices[i].y * this.planet.radius);
			double num10 = (double)(data.vertices[i].z * this.planet.radius);
			double num11 = Maths.Levelize(num8 * 0.007 / 2.0, 1.0, 0.0);
			double num12 = Maths.Levelize(num9 * 0.007 / 2.0, 1.0, 0.0);
			double num13 = Maths.Levelize(num10 * 0.007 / 2.0, 1.0, 0.0);
			num11 += simplexNoise3.Noise(num8 * 0.05, num9 * 0.05, num10 * 0.05) * 0.04;
			num12 += simplexNoise3.Noise(num9 * 0.05, num10 * 0.05, num8 * 0.05) * 0.04;
			num13 += simplexNoise3.Noise(num10 * 0.05, num8 * 0.05, num9 * 0.05) * 0.04;
			double num14 = Math.Abs(simplexNoise4.Noise(num11, num12, num13));
			double num15 = (0.12 - num14) * 10.0;
			num15 = ((num15 > 0.0) ? ((num15 > 1.0) ? 1.0 : num15) : 0.0);
			num15 *= num15;
			double num16 = (simplexNoise3.Noise3DFBM(num9 * 0.005, num10 * 0.005, num8 * 0.005, 4, 0.5, 2.0) + 0.22) * 5.0;
			num16 = ((num16 > 0.0) ? ((num16 > 1.0) ? 1.0 : num16) : 0.0);
			Math.Abs(simplexNoise4.Noise3DFBM(num11 * 1.5, num12 * 1.5, num13 * 1.5, 2, 0.5, 2.0));
			num8 += Math.Sin(num9 * 0.15) * 3.0;
			num9 += Math.Sin(num10 * 0.15) * 3.0;
			num10 += Math.Sin(num8 * 0.15) * 3.0;
			double num17 = 0.0;
			double num18 = simplexNoise.Noise3DFBM(num8 * num * 1.0, num9 * num2 * 1.1, num10 * num3 * 1.0, 6, 0.5, 1.8);
			double num19 = simplexNoise2.Noise3DFBM(num8 * num * 1.3 + 0.5, num9 * num2 * 2.8 + 0.2, num10 * num3 * 1.3 + 0.7, 3, 0.5, 2.0) * 2.0;
			double num20 = simplexNoise2.Noise3DFBM(num8 * num * 6.0, num9 * num2 * 12.0, num10 * num3 * 6.0, 2, 0.5, 2.0) * 2.0;
			double num21 = simplexNoise2.Noise3DFBM(num8 * num * 0.8, num9 * num2 * 0.8, num10 * num3 * 0.8, 2, 0.5, 2.0) * 2.0;
			double num22 = num18 * 2.0 + 0.92;
			double num23 = num19 * (double)Mathf.Abs((float)num21 + 0.5f);
			num22 += (double)Mathf.Clamp01((float)(num23 - 0.35) * 1f);
			if (num22 < 0.0)
			{
				num22 = 0.0;
			}
			double num24 = Maths.Levelize2(num22, 1.0, 0.0);
			if (num24 > 0.0)
			{
				num24 = Maths.Levelize2(num22, 1.0, 0.0);
				num24 = Maths.Levelize4(num24, 1.0, 0.0);
			}
			double num25 = ((num24 > 0.0) ? ((num24 > 1.0) ? ((num24 > 2.0) ? ((double)Mathf.Lerp(1.4f, 2.7f, (float)num24 - 2f) + num20 * 0.12) : ((double)Mathf.Lerp(0.3f, 1.4f, (float)num24 - 1f) + num20 * 0.12)) : ((double)Mathf.Lerp(0f, 0.3f, (float)num24) + num20 * 0.1)) : ((double)Mathf.Lerp(-4f, 0f, (float)num24 + 1f)));
			if (num22 < 0.0)
			{
				num22 *= 2.0;
			}
			if (num22 < 1.0)
			{
				num22 = Maths.Levelize(num22, 1.0, 0.0);
			}
			num17 -= num15 * 1.2 * num16;
			if (num17 >= 0.0)
			{
				num17 = num25;
			}
			num17 -= 0.1;
			double num26 = (double)Mathf.Abs((float)num22);
			double num27 = (double)Mathf.Clamp01((float)((-(float)num17 + 2.0) / 2.5));
			num27 = Math.Pow(num27, 10.0);
			num26 = (1.0 - num27) * num26 + num27 * 2.0;
			num26 = ((num26 > 0.0) ? ((num26 > 2.0) ? 2.0 : num26) : 0.0);
			num26 += ((num26 > 1.8) ? (-num20 * 0.8) : (num20 * 0.2)) * (1.0 - num27);
			double num28 = -0.3 - num17;
			if (num28 > 0.0)
			{
				double num29 = simplexNoise2.Noise(num8 * 0.16, num9 * 0.16, num10 * 0.16) - 1.0;
				num28 = ((num28 > 1.0) ? 1.0 : num28);
				num28 = (3.0 - num28 - num28) * num28 * num28;
				num17 = -0.3 - num28 * 10.0 + num28 * num28 * num28 * num28 * num29 * 0.5;
			}
			data.heightData[i] = (ushort)(((double)this.planet.radius + num17 + 0.2) * 100.0);
			data.biomoData[i] = (byte)Mathf.Clamp((float)(num26 * 100.0), 0f, 200f);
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
		float num = 1f;
		float x = themeProto.ModY.x;
		float num2 = 2.5f;
		float num3 = 1f;
		float x2 = themeProto.ModY.x;
		float num4 = 1f;
		float num5 = 0.7f;
		float y = themeProto.ModY.y;
		float num6 = 1.4f;
		DotNet35Random dotNet35Random = new DotNet35Random(this.planet.seed);
		dotNet35Random.Next();
		dotNet35Random.Next();
		dotNet35Random.Next();
		DotNet35Random dotNet35Random2 = new DotNet35Random(dotNet35Random.Next());
		SimplexNoise simplexNoise = new SimplexNoise(dotNet35Random2.Next());
		SimplexNoise simplexNoise2 = new SimplexNoise(dotNet35Random2.Next());
		PlanetRawData data = this.planet.data;
		int stride = data.stride;
		int num7 = stride / 2;
		float num8 = this.planet.radius * 3.14159f * 2f / ((float)data.precision * 4f);
		VegeData vegeData = default(VegeData);
		VegeProto[] vegeProtos = PlanetModelingManager.vegeProtos;
		Vector4[] vegeScaleRanges = PlanetModelingManager.vegeScaleRanges;
		short[] vegeHps = PlanetModelingManager.vegeHps;
		for (int i = 0; i < data.dataLength; i++)
		{
			int num9 = i % stride;
			int num10 = i / stride;
			if (num9 > num7)
			{
				num9--;
			}
			if (num10 > num7)
			{
				num10--;
			}
			if (num9 % 2 == 1 && num10 % 2 == 1)
			{
				Vector3 vector = data.vertices[i];
				double num11 = (double)(data.vertices[i].x * this.planet.radius);
				double num12 = (double)(data.vertices[i].y * this.planet.radius);
				double num13 = (double)(data.vertices[i].z * this.planet.radius);
				float num14 = (float)data.heightData[i] * 0.01f;
				float num15 = (float)data.biomoData[i] * 0.01f;
				double num16 = dotNet35Random2.NextDouble();
				num16 *= num16;
				double num17 = dotNet35Random2.NextDouble() * 1.5;
				double num18 = dotNet35Random2.NextDouble() * 1.5;
				float num19 = (float)dotNet35Random2.NextDouble() - 0.5f;
				float num20 = (float)dotNet35Random2.NextDouble() - 0.5f;
				float num21 = (float)Math.Sqrt(dotNet35Random2.NextDouble());
				float num22 = (float)dotNet35Random2.NextDouble() * 360f;
				float num23 = (float)dotNet35Random2.NextDouble();
				float num24 = (float)dotNet35Random2.NextDouble();
				int[] array;
				float num25;
				float num26;
				float num27;
				if (num15 < 0.8f)
				{
					array = vegetables;
					num25 = num;
					num26 = x;
					num27 = num2;
				}
				else
				{
					array = vegetables2;
					num25 = num3;
					num26 = x2;
					num27 = num4;
				}
				double num28 = simplexNoise.Noise3DFBM(num11 * 0.016, num12 * 0.016, num13 * 0.016, 2, 0.5, 2.0) * (double)num25 + (double)num26;
				double num29 = simplexNoise2.Noise(num11 * 0.016, num12 * 0.016, num13 * 0.016) * (double)num5 + (double)y;
				if (num28 < 0.0)
				{
					num28 = 0.0;
				}
				else if (num28 > 1.0)
				{
					num28 = 1.0;
				}
				if (num29 < 0.0)
				{
					num29 = 0.0;
				}
				else if (num29 > 1.0)
				{
					num29 = 1.0;
				}
				num28 *= num28;
				num29 *= num29;
				num28 = Maths.Levelize(num28, 1.0, 0.0);
				num29 = Maths.Levelize(num29, 1.0, 0.0);
				int[] array2;
				int num30;
				if (num15 < 0.8f)
				{
					array2 = vegetables3;
					num30 = 1;
				}
				else
				{
					array2 = vegetables4;
					num30 = 1;
				}
				if (num17 <= num28 && array != null && array.Length != 0)
				{
					vegeData.protoId = (short)array[(int)(num16 * (double)array.Length)];
					Quaternion quaternion = Quaternion.FromToRotation(Vector3.up, vector);
					Vector3 vector2 = quaternion * Vector3.forward;
					Vector3 vector3 = quaternion * Vector3.right;
					Vector3 vector4 = vector * num14;
					Vector3 normalized = (vector3 * num19 + vector2 * num20).normalized;
					float num31 = num21 * num27;
					Vector3 vector5 = normalized * (num31 * num8);
					Vector4 vector6 = vegeScaleRanges[(int)vegeData.protoId];
					float num32 = num24 * (vector6.x + vector6.y) + (1f - vector6.x);
					float num33 = (num23 * (vector6.z + vector6.w) + (1f - vector6.z)) * num32;
					vegeData.pos = (vector4 + vector5).normalized;
					num14 = data.QueryHeight(vegeData.pos);
					vegeData.pos *= num14;
					vegeData.rot = Quaternion.FromToRotation(Vector3.up, vegeData.pos.normalized) * Quaternion.AngleAxis(num22, Vector3.up);
					vegeData.scl = new Vector3(num33, num32, num33);
					vegeData.modelIndex = (short)vegeProtos[(int)vegeData.protoId].ModelIndex;
					vegeData.hash.InitHashBits(vegeData.pos.x, vegeData.pos.y, vegeData.pos.z);
					int num34 = data.AddVegeData(vegeData);
					data.vegeIds[i] = (ushort)num34;
				}
				if (num18 < num29 && array2 != null && array2.Length != 0)
				{
					vegeData.protoId = (short)array2[(int)(num16 * (double)array2.Length)];
					Quaternion quaternion2 = Quaternion.FromToRotation(Vector3.up, vector);
					Vector3 vector7 = quaternion2 * Vector3.forward;
					Vector3 vector8 = quaternion2 * Vector3.right;
					Vector4 vector9 = vegeScaleRanges[(int)vegeData.protoId];
					for (int j = 0; j < num30; j++)
					{
						float num35 = (float)dotNet35Random2.NextDouble() - 0.5f;
						float num36 = (float)dotNet35Random2.NextDouble() - 0.5f;
						float num37 = (float)Math.Sqrt(dotNet35Random2.NextDouble());
						float num38 = (float)dotNet35Random2.NextDouble() * 360f;
						float num39 = (float)dotNet35Random2.NextDouble();
						float num40 = (float)dotNet35Random2.NextDouble();
						Vector3 vector10 = vector * num14;
						Vector3 normalized2 = (vector8 * num35 + vector7 * num36).normalized;
						float num41 = num37 * num6;
						Vector3 vector11 = normalized2 * (num41 * num8);
						float num42 = num40 * (vector9.x + vector9.y) + (1f - vector9.x);
						float num43 = (num39 * (vector9.z + vector9.w) + (1f - vector9.z)) * num42;
						vegeData.pos = (vector10 + vector11).normalized;
						num14 = data.QueryHeight(vegeData.pos);
						vegeData.pos *= num14;
						vegeData.rot = Quaternion.FromToRotation(Vector3.up, vegeData.pos.normalized) * Quaternion.AngleAxis(num38, Vector3.up);
						vegeData.scl = new Vector3(num43, num42, num43);
						vegeData.modelIndex = (short)vegeProtos[(int)vegeData.protoId].ModelIndex;
						vegeData.hash.InitHashBits(vegeData.pos.x, vegeData.pos.y, vegeData.pos.z);
						int num44 = data.AddVegeData(vegeData);
						data.vegeIds[i] = (ushort)num44;
					}
				}
			}
		}
	}

	private const double LAVAWIDTH = 0.12;
}
