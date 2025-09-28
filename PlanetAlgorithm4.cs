using System;
using UnityEngine;

public class PlanetAlgorithm4 : PlanetAlgorithm
{
	public override void GenerateTerrain(double modX, double modY)
	{
		double num = 0.007;
		double num2 = 0.007;
		double num3 = 0.007;
		DotNet35Random dotNet35Random = new DotNet35Random(this.planet.seed);
		int num4 = dotNet35Random.Next();
		int num5 = dotNet35Random.Next();
		SimplexNoise simplexNoise = new SimplexNoise(num4);
		SimplexNoise simplexNoise2 = new SimplexNoise(num5);
		int num6 = dotNet35Random.Next();
		for (int i = 0; i < 80; i++)
		{
			VectorLF3 vectorLF = RandomTable.SphericNormal(ref num6, 1.0);
			Vector4 vector = new Vector4((float)vectorLF.x, (float)vectorLF.y, (float)vectorLF.z);
			vector.Normalize();
			vector *= this.planet.radius;
			vector.w = (float)vectorLF.magnitude * 8f + 8f;
			vector.w *= vector.w;
			this.circles[i] = vector;
			this.heights[i] = dotNet35Random.NextDouble() * 0.4 + 0.20000000298023224;
		}
		PlanetRawData data = this.planet.data;
		for (int j = 0; j < data.dataLength; j++)
		{
			double num7 = (double)(data.vertices[j].x * this.planet.radius);
			double num8 = (double)(data.vertices[j].y * this.planet.radius);
			double num9 = (double)(data.vertices[j].z * this.planet.radius);
			double num10 = simplexNoise.Noise3DFBM(num7 * num, num8 * num2, num9 * num3, 4, 0.45, 1.8);
			double num11 = simplexNoise2.Noise3DFBM(num7 * num * 5.0, num8 * num2 * 5.0, num9 * num3 * 5.0, 4, 0.5, 2.0);
			double num12 = num10 * 1.5;
			double num13 = num11 * 0.2;
			double num14 = num12 * 0.08 + num13 * 2.0;
			double num15 = 0.0;
			for (int k = 0; k < 80; k++)
			{
				double num16 = (double)this.circles[k].x - num7;
				double num17 = (double)this.circles[k].y - num8;
				double num18 = (double)this.circles[k].z - num9;
				double num19 = num16 * num16 + num17 * num17 + num18 * num18;
				if (num19 <= (double)this.circles[k].w)
				{
					double num20 = num19 / (double)this.circles[k].w + num13 * 1.2;
					if (num20 < 0.0)
					{
						num20 = 0.0;
					}
					double num21 = num20 * num20;
					double num22 = num21 * num20;
					double num23 = -15.0 * num22 + 21.833333333334 * num21 - 7.533333333333 * num20 + 0.7 + num13;
					if (num23 < 0.0)
					{
						num23 = 0.0;
					}
					num23 *= num23;
					num23 *= this.heights[k];
					num15 = ((num15 > num23) ? num15 : num23);
				}
			}
			double num24 = num15 + num14 + 0.2;
			double num25 = num12 * 2.0 + 0.8;
			num25 = ((num25 > 2.0) ? 2.0 : ((num25 < 0.0) ? 0.0 : num25));
			num25 += ((num25 > 1.5) ? (-num15) : num15) * 0.5;
			num25 += num11 * 0.63;
			data.heightData[j] = (ushort)(((double)this.planet.radius + num24 + 0.1) * 100.0);
			data.biomoData[j] = (byte)Mathf.Clamp((float)(num25 * 100.0), 0f, 200f);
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
		double num = 0.005;
		double num2 = 0.02;
		double num3 = 0.005;
		float num4 = 0.18f;
		float num5 = -0.45f;
		float num6 = 2.5f;
		float num7 = 0.25f;
		float num8 = -0.45f;
		float num9 = 1f;
		DotNet35Random dotNet35Random = new DotNet35Random(this.planet.seed);
		dotNet35Random.Next();
		dotNet35Random.Next();
		dotNet35Random.Next();
		DotNet35Random dotNet35Random2 = new DotNet35Random(dotNet35Random.Next());
		SimplexNoise simplexNoise = new SimplexNoise(dotNet35Random2.Next());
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
				float num18 = (float)data.biomoData[i] * 0.01f;
				double num19 = dotNet35Random2.NextDouble();
				num19 *= num19;
				double num20 = dotNet35Random2.NextDouble();
				float num21 = (float)dotNet35Random2.NextDouble() - 0.5f;
				float num22 = (float)dotNet35Random2.NextDouble() - 0.5f;
				float num23 = (float)Math.Sqrt(dotNet35Random2.NextDouble());
				float num24 = (float)dotNet35Random2.NextDouble() * 360f;
				float num25 = (float)dotNet35Random2.NextDouble();
				float num26 = (float)dotNet35Random2.NextDouble();
				int[] array;
				float num27;
				float num28;
				float num29;
				if (num18 < 0.8f)
				{
					array = vegetables;
					num27 = num4;
					num28 = num5;
					num29 = num6;
				}
				else
				{
					array = vegetables2;
					num27 = num7;
					num28 = num8;
					num29 = num9;
				}
				double num30 = simplexNoise.Noise3DFBM(num14 * num, num15 * num2, num16 * num3, 2, 0.5, 2.0) * (double)num27 + (double)num28 + 0.5;
				if (num20 <= num30 && array != null && array.Length != 0)
				{
					vegeData.protoId = (short)array[(int)(num19 * (double)array.Length)];
					Quaternion quaternion = Quaternion.FromToRotation(Vector3.up, vector);
					Vector3 vector2 = quaternion * Vector3.forward;
					Vector3 vector3 = quaternion * Vector3.right;
					Vector3 vector4 = vector * num17;
					Vector3 normalized = (vector3 * num21 + vector2 * num22).normalized;
					float num31 = num23 * num29;
					Vector3 vector5 = normalized * (num31 * num11);
					Vector4 vector6 = vegeScaleRanges[(int)vegeData.protoId];
					float num32 = num26 * (vector6.x + vector6.y) + (1f - vector6.x);
					float num33 = (num25 * (vector6.z + vector6.w) + (1f - vector6.z)) * num32;
					vegeData.pos = (vector4 + vector5).normalized;
					num17 = data.QueryHeight(vegeData.pos);
					vegeData.pos *= num17;
					vegeData.rot = Quaternion.FromToRotation(Vector3.up, vegeData.pos.normalized) * Quaternion.AngleAxis(num24, Vector3.up);
					vegeData.scl = new Vector3(num33, num32, num33);
					vegeData.modelIndex = (short)vegeProtos[(int)vegeData.protoId].ModelIndex;
					vegeData.hash.InitHashBits(vegeData.pos.x, vegeData.pos.y, vegeData.pos.z);
					int num34 = data.AddVegeData(vegeData);
					data.vegeIds[i] = (ushort)num34;
				}
			}
		}
	}

	private const int kCircleCount = 80;

	private Vector4[] circles = new Vector4[80];

	private double[] heights = new double[80];
}
