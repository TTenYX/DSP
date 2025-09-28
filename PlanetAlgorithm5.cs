using System;
using UnityEngine;

public class PlanetAlgorithm5 : PlanetAlgorithm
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
			double num14 = simplexNoise.Noise3DFBM(num5 * 0.06, num4 * 0.06, num3 * 0.06, 2, 0.5, 2.0);
			num6 -= num11 * 1.2 * num12;
			if (num6 >= 0.0)
			{
				num6 += num10 * 0.25 + num13 * 0.6;
			}
			num6 -= 0.1;
			double num15 = num10 * 2.1;
			if (num15 < 0.0)
			{
				num15 *= 5.0;
			}
			num15 = ((num15 > -1.0) ? ((num15 > 2.0) ? 2.0 : num15) : (-1.0));
			num15 += num14 * 0.6 * num15;
			double num16 = -0.3 - num6;
			if (num16 > 0.0)
			{
				double num17 = simplexNoise2.Noise(num3 * 0.16, num4 * 0.16, num5 * 0.16) - 1.0;
				num16 = ((num16 > 1.0) ? 1.0 : num16);
				num16 = (3.0 - num16 - num16) * num16 * num16;
				num6 = -0.3 - num16 * 3.700000047683716 + num16 * num16 * num16 * num16 * num17 * 0.5;
			}
			data.heightData[i] = (ushort)(((double)this.planet.radius + num6 + 0.2) * 100.0);
			data.biomoData[i] = (byte)Mathf.Clamp((float)(num15 * 100.0), 0f, 200f);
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
		float num2 = -0.2f;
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
		ushort num12 = (ushort)((this.planet.radius + this.planet.waterHeight - 0.25f) * 100f);
		float num13 = this.planet.radius + this.planet.waterHeight + 0.5f;
		for (int i = 0; i < data.dataLength; i++)
		{
			int num14 = i % stride;
			int num15 = i / stride;
			if (num14 > num10)
			{
				num14--;
			}
			if (num15 > num10)
			{
				num15--;
			}
			if (num14 % 3 == 1 && num15 % 3 == 1 && num14 > 3 && num15 > 3 && (num14 < num10 - 4 || num14 > num10 + 4) && (num15 < num10 - 4 || num15 > num10 + 4) && num14 < stride - 4 && num15 < stride - 4)
			{
				Vector3 vector = data.vertices[i];
				double num16 = (double)(data.vertices[i].x * this.planet.radius);
				double num17 = (double)(data.vertices[i].y * this.planet.radius);
				double num18 = (double)(data.vertices[i].z * this.planet.radius);
				float num19 = (float)data.heightData[i] * 0.01f;
				float num20 = (float)data.heightData[i + 1 + stride] * 0.01f;
				float num21 = (float)data.heightData[i - 1 + stride] * 0.01f;
				float num22 = (float)data.heightData[i + 1 - stride] * 0.01f;
				float num23 = (float)data.heightData[i - 1 - stride] * 0.01f;
				float num24 = (float)data.heightData[i + 1] * 0.01f;
				float num25 = (float)data.heightData[i - 1] * 0.01f;
				float num26 = (float)data.heightData[i + stride] * 0.01f;
				float num27 = (float)data.heightData[i - stride] * 0.01f;
				float num28 = (float)data.biomoData[i] * 0.01f;
				bool flag = false;
				if (num19 < this.planet.radius)
				{
					flag = true;
				}
				if (num20 < this.planet.radius)
				{
					flag = true;
				}
				if (num21 < this.planet.radius)
				{
					flag = true;
				}
				if (num22 < this.planet.radius)
				{
					flag = true;
				}
				if (num23 < this.planet.radius)
				{
					flag = true;
				}
				if (num24 < this.planet.radius)
				{
					flag = true;
				}
				if (num25 < this.planet.radius)
				{
					flag = true;
				}
				if (num26 < this.planet.radius)
				{
					flag = true;
				}
				if (num27 < this.planet.radius)
				{
					flag = true;
				}
				bool flag2 = false;
				ushort num29 = data.heightData[i];
				ushort num30 = data.heightData[i + 2 + stride * 2];
				ushort num31 = data.heightData[i - 2 + stride * 2];
				ushort num32 = data.heightData[i + 2 - stride * 2];
				ushort num33 = data.heightData[i - 2 - stride * 2];
				ushort num34 = data.heightData[i + 2];
				ushort num35 = data.heightData[i - 2];
				ushort num36 = data.heightData[i + stride * 2];
				ushort num37 = data.heightData[i - stride * 2];
				if (num29 < num12 && num30 < num12 && num31 < num12 && num32 < num12 && num33 < num12 && num34 < num12 && num35 < num12 && num36 < num12 && num37 < num12)
				{
					flag2 = true;
				}
				bool flag3 = true;
				if (PlanetAlgorithm5.diff((float)num29, (float)num30) > 40f)
				{
					flag3 = false;
				}
				if (PlanetAlgorithm5.diff((float)num29, (float)num31) > 40f)
				{
					flag3 = false;
				}
				if (PlanetAlgorithm5.diff((float)num29, (float)num32) > 40f)
				{
					flag3 = false;
				}
				if (PlanetAlgorithm5.diff((float)num29, (float)num33) > 40f)
				{
					flag3 = false;
				}
				double num38 = dotNet35Random2.NextDouble();
				num38 *= num38;
				double num39 = dotNet35Random2.NextDouble();
				float num40 = (float)dotNet35Random2.NextDouble() - 0.5f;
				float num41 = (float)dotNet35Random2.NextDouble() - 0.5f;
				float num42 = (float)Math.Sqrt(dotNet35Random2.NextDouble());
				float num43 = (float)dotNet35Random2.NextDouble() * 360f;
				float num44 = (float)dotNet35Random2.NextDouble();
				float num45 = (float)dotNet35Random2.NextDouble();
				int[] array;
				float num46;
				float num47;
				float num48;
				if (num28 < 0.8f)
				{
					array = (flag ? vegetables5 : vegetables);
					num46 = num;
					num47 = num2;
					num48 = (flag ? num3 : (num3 * 1.5f));
				}
				else
				{
					array = vegetables2;
					num46 = num4;
					num47 = num5;
					num48 = num6;
				}
				double num49 = simplexNoise.Noise(num16 * 0.07, num17 * 0.07, num18 * 0.07) * (double)num46 + (double)num47 + 0.5;
				double num50 = simplexNoise2.Noise(num16 * 0.4, num17 * 0.4, num18 * 0.4) * (double)num7 + (double)num8 + 0.5;
				double num51 = num50 - 0.2;
				int[] array2;
				double num52;
				int num53;
				if (num28 > 1f)
				{
					array2 = (flag ? vegetables6 : vegetables3);
					num52 = num50;
					num53 = 4;
				}
				else
				{
					array2 = vegetables4;
					num52 = num51;
					num53 = 1;
				}
				if (!flag && flag3 && num39 < num49 && array != null && array.Length != 0)
				{
					vegeData.protoId = (short)array[(int)(num38 * (double)array.Length)];
					Quaternion quaternion = Quaternion.FromToRotation(Vector3.up, vector);
					Vector3 vector2 = quaternion * Vector3.forward;
					Vector3 vector3 = quaternion * Vector3.right;
					Vector4 vector4 = vegeScaleRanges[(int)vegeData.protoId];
					Vector3 vector5 = vector * num19;
					Vector3 normalized = (vector3 * num40 + vector2 * num41).normalized;
					float num54 = num42 * num48;
					Vector3 vector6 = normalized * (num54 * num11);
					float num55 = num45 * (vector4.x + vector4.y) + (1f - vector4.x);
					float num56 = (num44 * (vector4.z + vector4.w) + (1f - vector4.z)) * num55;
					vegeData.pos = (vector5 + vector6).normalized;
					num19 = data.QueryHeight(vegeData.pos);
					vegeData.pos *= num19;
					vegeData.rot = Quaternion.FromToRotation(Vector3.up, vegeData.pos.normalized) * Quaternion.AngleAxis(num43, Vector3.up);
					vegeData.scl = new Vector3(num56, num55, num56);
					vegeData.modelIndex = (short)vegeProtos[(int)vegeData.protoId].ModelIndex;
					vegeData.hash.InitHashBits(vegeData.pos.x, vegeData.pos.y, vegeData.pos.z);
					int num57 = data.AddVegeData(vegeData);
					data.vegeIds[i] = (ushort)num57;
				}
				if (flag && flag2 && num39 < num49 + 0.55 && array != null && array.Length != 0)
				{
					vegeData.protoId = (short)array[(int)(num38 * (double)array.Length)];
					Quaternion quaternion2 = Quaternion.FromToRotation(Vector3.up, vector);
					Vector3 vector7 = quaternion2 * Vector3.forward;
					Vector3 vector8 = quaternion2 * Vector3.right;
					Vector4 vector9 = vegeScaleRanges[(int)vegeData.protoId];
					Vector3 vector10 = vector * num19;
					Vector3 normalized2 = (vector8 * num40 + vector7 * num41).normalized;
					float num58 = num42 * num48;
					Vector3 vector11 = normalized2 * (num58 * num11);
					float num59 = num45 * (vector9.x + vector9.y) + (1f - vector9.x);
					float num60 = (num44 * (vector9.z + vector9.w) + (1f - vector9.z)) * num59;
					vegeData.pos = (vector10 + vector11).normalized;
					vegeData.pos *= num13;
					vegeData.rot = Quaternion.FromToRotation(Vector3.up, vegeData.pos.normalized) * Quaternion.AngleAxis(num43, Vector3.up);
					vegeData.scl = new Vector3(num60, num59, num60);
					vegeData.modelIndex = (short)vegeProtos[(int)vegeData.protoId].ModelIndex;
					vegeData.hash.InitHashBits(vegeData.pos.x, vegeData.pos.y, vegeData.pos.z);
					int num61 = data.AddVegeData(vegeData);
					data.vegeIds[i] = (ushort)num61;
				}
				if (!flag && num39 < num52 && array2 != null && array2.Length != 0)
				{
					vegeData.protoId = (short)array2[(int)(num38 * (double)array2.Length)];
					Quaternion quaternion3 = Quaternion.FromToRotation(Vector3.up, vector);
					Vector3 vector12 = quaternion3 * Vector3.forward;
					Vector3 vector13 = quaternion3 * Vector3.right;
					Vector4 vector14 = vegeScaleRanges[(int)vegeData.protoId];
					for (int j = 0; j < num53; j++)
					{
						float num62 = (float)dotNet35Random2.NextDouble() - 0.5f;
						float num63 = (float)dotNet35Random2.NextDouble() - 0.5f;
						float num64 = (float)Math.Sqrt(dotNet35Random2.NextDouble());
						float num65 = (float)dotNet35Random2.NextDouble() * 360f;
						float num66 = (float)dotNet35Random2.NextDouble();
						float num67 = (float)dotNet35Random2.NextDouble();
						Vector3 vector15 = vector * num19;
						Vector3 normalized3 = (vector13 * num62 + vector12 * num63).normalized;
						float num68 = num64 * num9;
						Vector3 vector16 = normalized3 * (num68 * num11);
						float num69 = num67 * (vector14.x + vector14.y) + (1f - vector14.x);
						float num70 = (num66 * (vector14.z + vector14.w) + (1f - vector14.z)) * num69;
						vegeData.pos = (vector15 + vector16).normalized;
						num19 = data.QueryHeight(vegeData.pos);
						vegeData.pos *= num19;
						vegeData.rot = Quaternion.FromToRotation(Vector3.up, vegeData.pos.normalized) * Quaternion.AngleAxis(num65, Vector3.up);
						vegeData.scl = new Vector3(num70, num69, num70);
						vegeData.modelIndex = (short)vegeProtos[(int)vegeData.protoId].ModelIndex;
						vegeData.hash.InitHashBits(vegeData.pos.x, vegeData.pos.y, vegeData.pos.z);
						int num71 = data.AddVegeData(vegeData);
						data.vegeIds[i] = (ushort)num71;
					}
				}
				if (flag && flag2 && num39 < num52 && array2 != null && array2.Length != 0)
				{
					vegeData.protoId = (short)array2[(int)(num38 * (double)array2.Length)];
					Quaternion quaternion4 = Quaternion.FromToRotation(Vector3.up, vector);
					Vector3 vector17 = quaternion4 * Vector3.forward;
					Vector3 vector18 = quaternion4 * Vector3.right;
					Vector4 vector19 = vegeScaleRanges[(int)vegeData.protoId];
					for (int k = 0; k < num53; k++)
					{
						float num72 = (float)dotNet35Random2.NextDouble() - 0.5f;
						float num73 = (float)dotNet35Random2.NextDouble() - 0.5f;
						float num74 = (float)Math.Sqrt(dotNet35Random2.NextDouble());
						float num75 = (float)dotNet35Random2.NextDouble() * 360f;
						float num76 = (float)dotNet35Random2.NextDouble();
						float num77 = (float)dotNet35Random2.NextDouble();
						Vector3 vector20 = vector * num19;
						Vector3 normalized4 = (vector18 * num72 + vector17 * num73).normalized;
						float num78 = num74 * num9;
						Vector3 vector21 = normalized4 * (num78 * num11);
						float num79 = num77 * (vector19.x + vector19.y) + (1f - vector19.x);
						float num80 = (num76 * (vector19.z + vector19.w) + (1f - vector19.z)) * num79;
						vegeData.pos = (vector20 + vector21).normalized;
						vegeData.pos *= num13;
						vegeData.rot = Quaternion.FromToRotation(Vector3.up, vegeData.pos.normalized) * Quaternion.AngleAxis(num75, Vector3.up);
						vegeData.scl = new Vector3(num80, num79, num80);
						vegeData.modelIndex = (short)vegeProtos[(int)vegeData.protoId].ModelIndex;
						vegeData.hash.InitHashBits(vegeData.pos.x, vegeData.pos.y, vegeData.pos.z);
						int num81 = data.AddVegeData(vegeData);
						data.vegeIds[i] = (ushort)num81;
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
