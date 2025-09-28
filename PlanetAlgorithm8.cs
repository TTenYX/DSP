using System;
using UnityEngine;

public class PlanetAlgorithm8 : PlanetAlgorithm
{
	public override void GenerateTerrain(double modX, double modY)
	{
		double num = 0.002 * modX;
		double num2 = 0.002 * modX * modX * 6.66667;
		double num3 = 0.002 * modX;
		SimplexNoise simplexNoise = new SimplexNoise(new DotNet35Random(this.planet.seed).Next());
		PlanetRawData data = this.planet.data;
		for (int i = 0; i < data.dataLength; i++)
		{
			double num4 = (double)(data.vertices[i].x * this.planet.radius);
			double num5 = (double)(data.vertices[i].y * this.planet.radius);
			double num6 = (double)(data.vertices[i].z * this.planet.radius);
			float num7 = Mathf.Clamp((float)simplexNoise.Noise3DFBM(num4 * num, num5 * num2, num6 * num3, 6, 0.45, 1.8) + 1f + (float)modY * 0.01f, 0f, 2f);
			float num9;
			if ((double)num7 < 1.0)
			{
				float num8 = Mathf.Cos(num7 * 3.1415927f) * 1.1f;
				num8 = Mathf.Sign(num8) * Mathf.Pow(num8, 4f);
				num8 = Mathf.Clamp(num8, -1f, 1f);
				num9 = 1f - (num8 + 1f) * 0.5f;
			}
			else
			{
				float num10 = Mathf.Cos((num7 - 1f) * 3.1415927f) * 1.1f;
				num10 = Mathf.Sign(num10) * Mathf.Pow(num10, 4f);
				num10 = Mathf.Clamp(num10, -1f, 1f);
				num9 = 2f - (num10 + 1f) * 0.5f;
			}
			double num11 = (double)num9;
			double num12 = (double)num9;
			num12 = ((num12 < 1.0) ? (Math.Max(num12 - 0.2, 0.0) * 1.25) : num12);
			num12 = ((num12 > 1.0) ? Math.Min(num12 * num12, 2.0) : num12);
			num12 = Maths.Levelize2(num12, 1.0, 0.0);
			data.heightData[i] = (ushort)(((double)this.planet.radius + num11 + 0.1) * 100.0);
			data.biomoData[i] = (byte)Mathf.Clamp((float)(num12 * 100.0), 0f, 200f);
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
		double num = 0.02;
		double num2 = 0.035;
		double num3 = 0.02;
		float num4 = 0.4f;
		float num5 = -0.4f;
		float num6 = 2.5f;
		DotNet35Random dotNet35Random = new DotNet35Random(this.planet.seed);
		dotNet35Random.Next();
		dotNet35Random.Next();
		dotNet35Random.Next();
		DotNet35Random dotNet35Random2 = new DotNet35Random(dotNet35Random.Next());
		SimplexNoise simplexNoise = new SimplexNoise(dotNet35Random2.Next());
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
				byte b = data.biomoData[i];
				double num15 = dotNet35Random2.NextDouble();
				num15 *= num15;
				double num16 = dotNet35Random2.NextDouble();
				float num17 = (float)dotNet35Random2.NextDouble() - 0.5f;
				float num18 = (float)dotNet35Random2.NextDouble() - 0.5f;
				float num19 = (float)Math.Sqrt(dotNet35Random2.NextDouble());
				float num20 = (float)dotNet35Random2.NextDouble() * 360f;
				float num21 = (float)dotNet35Random2.NextDouble();
				float num22 = (float)dotNet35Random2.NextDouble();
				int[] array = vegetables;
				float num23 = num4;
				float num24 = num5;
				float num25 = num6;
				double num26 = simplexNoise.Noise3DFBM(num11 * num, num12 * num2, num13 * num3, 2, 0.5, 2.0) * (double)num23 + (double)num24 + 0.5;
				if (num16 <= num26 && array != null && array.Length != 0)
				{
					vegeData.protoId = (short)array[(int)(num15 * (double)array.Length)];
					Quaternion quaternion = Quaternion.FromToRotation(Vector3.up, vector);
					Vector3 vector2 = quaternion * Vector3.forward;
					Vector3 vector3 = quaternion * Vector3.right;
					Vector3 vector4 = vector * num14;
					Vector3 normalized = (vector3 * num17 + vector2 * num18).normalized;
					float num27 = num19 * num25;
					Vector3 vector5 = normalized * (num27 * num8);
					Vector4 vector6 = vegeScaleRanges[(int)vegeData.protoId];
					float num28 = num22 * (vector6.x + vector6.y) + (1f - vector6.x);
					float num29 = (num21 * (vector6.z + vector6.w) + (1f - vector6.z)) * num28;
					vegeData.pos = (vector4 + vector5).normalized;
					num14 = data.QueryHeight(vegeData.pos);
					vegeData.pos *= num14;
					vegeData.rot = Quaternion.FromToRotation(Vector3.up, vegeData.pos.normalized) * Quaternion.AngleAxis(num20, Vector3.up);
					vegeData.scl = new Vector3(num29, num28, num29);
					vegeData.modelIndex = (short)vegeProtos[(int)vegeData.protoId].ModelIndex;
					vegeData.hash.InitHashBits(vegeData.pos.x, vegeData.pos.y, vegeData.pos.z);
					int num30 = data.AddVegeData(vegeData);
					data.vegeIds[i] = (ushort)num30;
				}
			}
		}
	}
}
