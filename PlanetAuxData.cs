using System;
using System.Collections.Generic;
using UnityEngine;

public class PlanetAuxData
{
	public PlanetAuxData(PlanetData _planet)
	{
		this.planet = _planet;
		this.mainGrid = new PlanetGrid(EGridType.LatitudeLongitude, (int)(this.planet.radius / 4f + 0.1f) * 4, Quaternion.identity);
		this.customGrids = new List<PlanetGrid>(8);
		this.customGrids.Add(this.mainGrid);
		this.activeGridIndex = 0;
	}

	public PlanetGrid activeGrid
	{
		get
		{
			if (this.activeGridIndex < this.customGrids.Count)
			{
				return this.customGrids[this.activeGridIndex];
			}
			return null;
		}
	}

	public void Free()
	{
		this.planet = null;
		this.mainGrid = null;
		if (this.customGrids != null)
		{
			this.customGrids.Clear();
		}
		this.customGrids = null;
		this.activeGridIndex = 0;
	}

	public Vector3 Snap(Vector3 pos, bool onTerrain)
	{
		if (this.activeGridIndex < this.customGrids.Count)
		{
			Vector3 vector = this.customGrids[this.activeGridIndex].SnapTo(pos);
			float num = this.planet.realRadius + 0.2f;
			if (!onTerrain)
			{
				num = Mathf.Max(this.planet.radius, Mathf.Floor((pos.magnitude - this.planet.radius) / 1.3333333f) * 1.3333333f + this.planet.radius) + 0.2f;
			}
			pos = vector * num;
		}
		return pos;
	}

	public Vector3 Snap(Vector3 pos, bool onTerrain, int gridSize)
	{
		if (this.activeGridIndex < this.customGrids.Count)
		{
			Vector3 vector = this.customGrids[this.activeGridIndex].SnapTo(pos, gridSize);
			float num = this.planet.realRadius + 0.2f;
			if (!onTerrain)
			{
				num = Mathf.Max(this.planet.radius, Mathf.Floor((pos.magnitude - this.planet.radius) / 1.3333333f) * 1.3333333f + this.planet.radius) + 0.2f;
			}
			pos = vector * num;
		}
		return pos;
	}

	public int ReformSnap(Vector3 pos, int reformSize, int reformType, int reformColor, Vector3[] reformPoints, int[] reformIndices, PlatformSystem platform, out Vector3 reformCenter)
	{
		int num = this.mainGrid.ReformSnapTo(pos, reformSize, reformType, reformColor, reformPoints, reformIndices, platform, out reformCenter);
		float num2 = this.planet.radius + 0.2f;
		for (int i = 0; i < num; i++)
		{
			int num3 = i;
			reformPoints[num3].x = reformPoints[num3].x * num2;
			int num4 = i;
			reformPoints[num4].y = reformPoints[num4].y * num2;
			int num5 = i;
			reformPoints[num5].z = reformPoints[num5].z * num2;
		}
		reformCenter *= num2;
		return num;
	}

	public int ReformSnapExceptDisableCircle(Vector3 pos, int reformSize, int reformType, int reformColor, Vector3 disableOrExtraCenter, float disableOrExtraSqrRadius, Vector3[] reformPoints, int[] reformIndices, PlatformSystem platform, out Vector3 reformCenter)
	{
		int num = this.mainGrid.ReformSnapToExceptDisableCircle(pos, reformSize, reformType, reformColor, disableOrExtraCenter, disableOrExtraSqrRadius, reformPoints, reformIndices, platform, out reformCenter);
		float num2 = this.planet.radius + 0.2f;
		for (int i = 0; i < num; i++)
		{
			int num3 = i;
			reformPoints[num3].x = reformPoints[num3].x * num2;
			int num4 = i;
			reformPoints[num4].y = reformPoints[num4].y * num2;
			int num5 = i;
			reformPoints[num5].z = reformPoints[num5].z * num2;
		}
		reformCenter *= num2;
		return num;
	}

	public int ReformSnapCircle(int reformSize, int reformType, int reformColor, Vector3 center, float sqrRadius, Vector3[] reformPoints, int[] reformIndices, int[] existIndices, PlatformSystem platform)
	{
		int num = this.mainGrid.ReformSnapCircle(reformSize, reformType, reformColor, center, sqrRadius, reformPoints, reformIndices, existIndices, platform);
		float num2 = this.planet.radius + 0.2f;
		for (int i = 0; i < num; i++)
		{
			int num3 = i;
			reformPoints[num3].x = reformPoints[num3].x * num2;
			int num4 = i;
			reformPoints[num4].y = reformPoints[num4].y * num2;
			int num5 = i;
			reformPoints[num5].z = reformPoints[num5].z * num2;
		}
		return num;
	}

	public Vector3 RawSnap(Vector3 pos)
	{
		if (this.activeGridIndex < this.customGrids.Count)
		{
			return this.customGrids[this.activeGridIndex].SnapTo(pos);
		}
		return pos;
	}

	public int SnapDotsNonAlloc(Vector3 begin, Vector3 end, Vector2 interval, float yaw, float gap, Vector3[] snaps)
	{
		int num = 0;
		float magnitude = begin.magnitude;
		if (this.activeGrid != null)
		{
			num = this.activeGrid.SnapDotsNonAlloc(begin, end, interval, yaw, this.planet.realRadius, gap, snaps);
			for (int i = 0; i < num; i++)
			{
				snaps[i] *= magnitude;
			}
		}
		else
		{
			snaps[num++] = this.Snap(begin, false);
		}
		return num;
	}

	public int SnapDotsByGridNonAlloc(Vector3 begin, Vector3 end, IntVector2 interval, float yaw, float gap, Vector3[] snaps)
	{
		int num = 0;
		float magnitude = begin.magnitude;
		if (this.activeGrid != null)
		{
			num = this.activeGrid.SnapDotsByGridNonAlloc(begin, end, interval, yaw, gap, snaps);
			for (int i = 0; i < num; i++)
			{
				snaps[i] *= magnitude;
			}
		}
		else
		{
			snaps[num++] = this.Snap(begin, false);
		}
		return num;
	}

	public int SnapDotsByGratBoxNonAlloc(Vector3 begin, Vector3 end, BPGratBox gratBox, IntVector2 dot_size, bool alwaysHorz, float yaw, int gap, Vector3[] snaps)
	{
		int num = 0;
		float magnitude = begin.magnitude;
		if (this.activeGrid != null)
		{
			num = this.activeGrid.SnapDotsByGratBoxNonAlloc(begin, end, gratBox, dot_size, alwaysHorz, yaw, this.planet.realRadius, gap, snaps);
			for (int i = 0; i < num; i++)
			{
				snaps[i] *= magnitude;
			}
		}
		else
		{
			snaps[num++] = this.Snap(begin, false);
		}
		return num;
	}

	public int SnapLineNonAlloc(Vector3 begin, Vector3 end, int path, bool geodesic, bool begin_flat, Vector3[] snaps, bool forceVertical, ref float maxGridSlope, bool useOldPath)
	{
		int num = 0;
		int num2 = snaps.Length - 10;
		if (num2 == 0)
		{
			return 0;
		}
		Array.Clear(snaps, 0, snaps.Length);
		if (this.activeGrid == null)
		{
			geodesic = true;
		}
		int num3 = 0;
		if (!geodesic)
		{
			num = this.activeGrid.SnapLineNonAlloc(begin, end, path, snaps, out num3);
		}
		else
		{
			VectorLF3 vectorLF = begin;
			VectorLF3 vectorLF2 = end;
			VectorLF3 vectorLF3 = vectorLF2 - vectorLF;
			vectorLF = vectorLF.normalized;
			vectorLF2 = vectorLF2.normalized;
			vectorLF3 = vectorLF3.normalized;
			float num4 = ((this.activeGrid != null) ? this.activeGrid.CalcLocalGridSize(vectorLF, vectorLF3) : 0.0062831854f);
			float num5 = ((this.activeGrid != null) ? this.activeGrid.CalcLocalGridSize((vectorLF * 0.7 + vectorLF2 * 0.3).normalized, vectorLF3) : 0.0062831854f);
			float num6 = ((this.activeGrid != null) ? this.activeGrid.CalcLocalGridSize((vectorLF * 0.3 + vectorLF2 * 0.7).normalized, -vectorLF3) : 0.0062831854f);
			float num7 = ((this.activeGrid != null) ? this.activeGrid.CalcLocalGridSize(vectorLF2, -vectorLF3) : 0.0062831854f);
			float num8 = (num4 + num5 + num6 + num7) / 4f;
			if (num8 < 0.004f)
			{
				num8 = 0.004f;
			}
			double num9;
			if ((num9 = (vectorLF2 - vectorLF).magnitude) > 0.01)
			{
				num9 = Math.Acos(VectorLF3.Dot(vectorLF, vectorLF2));
			}
			int num10 = Mathf.RoundToInt((float)(num9 / (double)num8));
			if (num10 == 0)
			{
				snaps[num++] = vectorLF;
			}
			else
			{
				int num11 = 0;
				while (num11 <= num10 && num < num2)
				{
					float num12 = (float)num11 / (float)num10;
					snaps[num++] = Vector3.Slerp(vectorLF, vectorLF2, num12).normalized;
					num11++;
				}
			}
		}
		float magnitude = begin.magnitude;
		float num13 = end.magnitude;
		if (num == 1 && Mathf.Abs(magnitude - num13) > 0.001f)
		{
			num13 = Mathf.Max(0f, Mathf.Floor((num13 - this.planet.radius) / 1.3333333f)) * 1.3333333f + this.planet.radius + 0.2f;
			num = 2;
			snaps[1] = end;
			snaps[0] = begin;
			if (Mathf.Abs(magnitude - num13) < 1.334f)
			{
				return num;
			}
		}
		float num14 = Mathf.Abs(num13 - magnitude) / 1.3333333f;
		int num15 = (begin_flat ? 1 : 0);
		int num16 = ((num3 == 1 + num15) ? 1 : 0);
		num3 = ((num3 > 1 + num15) ? num3 : num);
		int num17 = 0;
		if (num3 < num)
		{
			num17 = num - num3;
			Array.Copy(snaps, num3, snaps, num2 - num17, num17);
			num = num3;
		}
		if (num16 == 1)
		{
			num15 = ((num == 2 + num15) ? num15 : (num15 + 1));
		}
		float num18 = (num14 - 0.01f) / ((num > 2 + num15) ? ((float)(num - 2 - num15)) : 0.01f);
		if (num14 < 0.3f && num <= 2 + num15)
		{
			num18 = num14;
		}
		int num19 = ((magnitude > num13) ? (-1) : 1);
		float num20 = (float)num19 * 1.3333333f;
		if (useOldPath && Mathf.Abs(num14 * 2f - (float)num + 1f) < 0.001f)
		{
			num18 = 0.49f;
		}
		int num22;
		if (forceVertical || num18 >= 2f)
		{
			if (forceVertical)
			{
				maxGridSlope = float.MaxValue;
				int num21 = (int)(num14 + 0.75f);
				if (num21 <= 0)
				{
					num21 = 1;
				}
				num22 = num21 + 1;
				Vector3 normalized = (snaps[num15] + 1E-05f * num14 * (snaps[num16] - snaps[num15]).normalized).normalized;
				Vector3 vector = snaps[num15];
				for (int i = num; i > num15; i--)
				{
					snaps[i + num21] = snaps[i];
				}
				num += num21;
				for (int j = 0; j <= num21; j++)
				{
					float num23 = (float)j / (float)num21;
					snaps[j + num15] = Vector3.Slerp(normalized, vector, num23).normalized;
				}
			}
			else if (num > num15 + 1)
			{
				int num24 = (int)(num14 + 0.75f);
				if (num24 <= 0)
				{
					num24 = 1;
				}
				num22 = num24 + 1;
				Vector3 vector2 = snaps[num15];
				Vector3 vector3 = snaps[num - 2];
				if (num - 2 > num15)
				{
					maxGridSlope = num14 / (float)(num - 2 - num15);
				}
				else
				{
					maxGridSlope = float.MaxValue;
				}
				if ((double)(vector2 - vector3).sqrMagnitude < 1E-12)
				{
					vector2 = (vector2 + 1E-05f * num14 * (snaps[num16] - vector2).normalized).normalized;
				}
				snaps[num22 + num15] = snaps[num - 1];
				num = num15;
				for (int k = 0; k <= num24; k++)
				{
					float num25 = (float)k / (float)num24;
					snaps[num++] = Vector3.Slerp(vector2, vector3, num25).normalized;
				}
				num++;
			}
			else
			{
				maxGridSlope = num14;
				int num26 = (int)(num14 + 0.75f);
				num22 = num26 + 1;
				Vector3 vector4 = snaps[0];
				Vector3 vector5 = snaps[1];
				if ((double)(vector4 - vector5).sqrMagnitude < 1E-10)
				{
					maxGridSlope = float.MaxValue;
				}
				num = 1;
				for (int l = 1; l <= num26; l++)
				{
					if (num >= num2)
					{
						break;
					}
					float num27 = (float)l / (float)num26;
					snaps[num++] = Vector3.Slerp(vector4, vector5, num27).normalized;
				}
			}
		}
		else if (num18 >= 1f)
		{
			num22 = (int)(num14 + 1.75f);
			int num28 = (int)(num14 + 0.75f) / 2 + num;
			int num29 = num28 - 1;
			while ((float)num29 > (float)num15 + num14)
			{
				snaps[num29] = snaps[--num];
				num29--;
			}
			for (int m = num22 / 2; m > 0; m--)
			{
				if (2 * m < num22)
				{
					snaps[num15 + 2 * m] = snaps[num15 + m];
					snaps[num15 + 2 * m - 1] = Vector3.Slerp(snaps[num15 + m - 1], snaps[num15 + m], 0.5f).normalized;
				}
				else
				{
					snaps[num15 + 2 * m - 1] = snaps[num15 + m];
				}
			}
			num = num28;
			maxGridSlope = 2f;
		}
		else if ((double)num18 >= 0.5)
		{
			num22 = (int)(num14 + 0.75f) + 1;
			maxGridSlope = 1f;
		}
		else
		{
			num22 = (int)(num14 * 2f + 1.5f);
			num20 /= 2f;
			maxGridSlope = 0.5f;
		}
		if ((double)num14 < 0.1)
		{
			maxGridSlope = 0f;
		}
		num22--;
		if (num22 <= 0)
		{
			num22 = 1;
		}
		num15 = ((num > num22 + 1) ? num15 : 0);
		for (int n = 0; n < num; n++)
		{
			float num30 = magnitude + ((n > num15) ? ((float)(n - num15) * num20) : 0f);
			if (num30 * (float)num19 > num13 * (float)num19)
			{
				num30 = num13;
			}
			snaps[n] *= num30;
		}
		if (num17 > 0)
		{
			Array.Copy(snaps, num2 - num17, snaps, num, num17);
			Array.Clear(snaps, num2 - num17, num17);
			for (int num31 = 0; num31 < num17; num31++)
			{
				snaps[num++] *= num13;
			}
		}
		return num;
	}

	public PlanetData planet;

	public PlanetGrid mainGrid;

	public List<PlanetGrid> customGrids;

	public int activeGridIndex;
}
