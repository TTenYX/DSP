using System;
using System.IO;
using UnityEngine;

public class PlanetGrid
{
	public PlanetGrid(EGridType _type, int _seg, Quaternion _rot)
	{
		this.type = _type;
		this.segment = _seg;
		this.rotation = _rot;
	}

	public Vector3 SnapTo(Vector3 pos)
	{
		pos.Normalize();
		float num = Mathf.Asin(pos.y);
		float num2 = Mathf.Atan2(pos.x, -pos.z);
		float num3 = num / 6.2831855f * (float)this.segment;
		float num4 = (float)PlanetGrid.DetermineLongitudeSegmentCount(Mathf.FloorToInt(Mathf.Max(0f, Mathf.Abs(num3) - 0.1f)), this.segment);
		float num5 = num2 / 6.2831855f * num4;
		num3 = Mathf.Round(num3 * 5f) / 5f;
		num5 = Mathf.Round(num5 * 5f) / 5f;
		float num6 = num3 / (float)this.segment * 6.2831855f;
		num2 = num5 / num4 * 6.2831855f;
		float num7 = Mathf.Sin(num6);
		float num8 = Mathf.Cos(num6);
		float num9 = Mathf.Sin(num2);
		float num10 = Mathf.Cos(num2);
		return new Vector3(num8 * num9, num7, num8 * -num10);
	}

	public Vector3 SnapTo(Vector3 pos, int gridSize)
	{
		pos.Normalize();
		float num = Mathf.Asin(pos.y);
		float num2 = Mathf.Atan2(pos.x, -pos.z);
		float num3 = num / 6.2831855f * (float)this.segment;
		float num4 = (float)PlanetGrid.DetermineLongitudeSegmentCount(Mathf.FloorToInt(Mathf.Max(0f, Mathf.Abs(num3) - 0.1f)), this.segment);
		float num5 = num2 / 6.2831855f * num4;
		num3 = Mathf.Round(num3 * 5f / (float)gridSize) * (float)gridSize / 5f;
		num5 = Mathf.Round(num5 * 5f / (float)gridSize) * (float)gridSize / 5f;
		float num6 = num3 / (float)this.segment * 6.2831855f;
		num2 = num5 / num4 * 6.2831855f;
		float num7 = Mathf.Sin(num6);
		float num8 = Mathf.Cos(num6);
		float num9 = Mathf.Sin(num2);
		float num10 = Mathf.Cos(num2);
		return new Vector3(num8 * num9, num7, num8 * -num10);
	}

	public Vector3 SnapTo(float longitude_rad, float latitude_rad)
	{
		float num = latitude_rad / 6.2831855f * (float)this.segment;
		float num2 = (float)PlanetGrid.DetermineLongitudeSegmentCount(Mathf.FloorToInt(Mathf.Max(0f, Mathf.Abs(num) - 0.1f)), this.segment);
		float num3 = longitude_rad / 6.2831855f * num2;
		num = Mathf.Round(num * 5f) / 5f;
		float num4 = Mathf.Round(num3 * 5f) / 5f;
		latitude_rad = num / (float)this.segment * 6.2831855f;
		longitude_rad = num4 / num2 * 6.2831855f;
		float num5 = Mathf.Sin(latitude_rad);
		float num6 = Mathf.Cos(latitude_rad);
		float num7 = Mathf.Sin(longitude_rad);
		float num8 = Mathf.Cos(longitude_rad);
		return new Vector3(num6 * num7, num5, num6 * -num8);
	}

	public int ReformSnapTo(Vector3 pos, int reformSize, int reformType, int reformColor, Vector3[] reformPoints, int[] reformIndices, PlatformSystem platform, out Vector3 reformCenter)
	{
		pos.Normalize();
		float num = Mathf.Asin(pos.y);
		float num2 = Mathf.Atan2(pos.x, -pos.z);
		float num3 = num / 6.2831855f * (float)this.segment;
		int num4 = Mathf.FloorToInt(Mathf.Abs(num3));
		int num5 = PlanetGrid.DetermineLongitudeSegmentCount(num4, this.segment);
		float num6 = (float)num5;
		float num7 = num2 / 6.2831855f * num6;
		float num8 = Mathf.Round(num3 * 10f);
		float num9 = Mathf.Round(num7 * 10f);
		float num10 = Mathf.Abs(num8);
		float num11 = Mathf.Abs(num9);
		int num12 = reformSize % 2;
		if (num10 % 2f != (float)num12)
		{
			num3 = Mathf.Abs(num3);
			num10 = (float)Mathf.FloorToInt(num3 * 10f);
			if (num10 % 2f != (float)num12)
			{
				num10 += 1f;
			}
		}
		num10 = ((num8 >= 0f) ? num10 : (-num10));
		if (num11 % 2f != (float)num12)
		{
			num7 = Mathf.Abs(num7);
			num11 = (float)Mathf.FloorToInt(num7 * 10f);
			if (num11 % 2f != (float)num12)
			{
				num11 += 1f;
			}
		}
		num11 = ((num9 >= 0f) ? num11 : (-num11));
		float num13 = num10 / 10f / (float)this.segment * 6.2831855f;
		num2 = num11 / 10f / num6 * 6.2831855f;
		float num14 = Mathf.Sin(num13);
		float num15 = Mathf.Cos(num13);
		float num16 = Mathf.Sin(num2);
		float num17 = Mathf.Cos(num2);
		reformCenter = new Vector3(num15 * num16, num14, num15 * -num17);
		int num18 = 1 - reformSize;
		int num19 = 1 - reformSize;
		int num20 = 0;
		int num21 = 0;
		float num22 = (float)(platform.latitudeCount / 10);
		for (int i = 0; i < reformSize * reformSize; i++)
		{
			num21++;
			num3 = (num10 + (float)num18) / 10f;
			num7 = (num11 + (float)num19) / 10f;
			num19 += 2;
			if (num21 % reformSize == 0)
			{
				num19 = 1 - reformSize;
				num18 += 2;
			}
			if (num3 >= num22 || num3 <= -num22)
			{
				reformIndices[i] = -1;
			}
			else
			{
				num4 = Mathf.FloorToInt(Mathf.Abs(num3));
				if (num5 != PlanetGrid.DetermineLongitudeSegmentCount(num4, this.segment))
				{
					reformIndices[i] = -1;
				}
				else
				{
					int reformIndexForSegment = platform.GetReformIndexForSegment(num3, num7);
					reformIndices[i] = reformIndexForSegment;
					int reformType2 = platform.GetReformType(reformIndexForSegment);
					int reformColor2 = platform.GetReformColor(reformIndexForSegment);
					if (!platform.IsTerrainReformed(reformType2) && (reformType2 != reformType || reformColor2 != reformColor))
					{
						float num23 = num3 / (float)this.segment * 6.2831855f;
						num2 = num7 / num6 * 6.2831855f;
						num14 = Mathf.Sin(num23);
						num15 = Mathf.Cos(num23);
						num16 = Mathf.Sin(num2);
						num17 = Mathf.Cos(num2);
						reformPoints[num20] = new Vector3(num15 * num16, num14, num15 * -num17);
						num20++;
					}
				}
			}
		}
		return num20;
	}

	public int ReformSnapToExceptDisableCircle(Vector3 pos, int reformSize, int reformType, int reformColor, Vector3 disableCenter, float disableSqrRadius, Vector3[] reformPoints, int[] reformIndices, PlatformSystem platform, out Vector3 reformCenter)
	{
		pos.Normalize();
		float num = Mathf.Asin(pos.y);
		float num2 = Mathf.Atan2(pos.x, -pos.z);
		float num3 = num / 6.2831855f * (float)this.segment;
		int num4 = Mathf.FloorToInt(Mathf.Abs(num3));
		int num5 = PlanetGrid.DetermineLongitudeSegmentCount(num4, this.segment);
		float num6 = (float)num5;
		float num7 = num2 / 6.2831855f * num6;
		float num8 = Mathf.Round(num3 * 10f);
		float num9 = Mathf.Round(num7 * 10f);
		float num10 = Mathf.Abs(num8);
		float num11 = Mathf.Abs(num9);
		int num12 = reformSize % 2;
		if (num10 % 2f != (float)num12)
		{
			num3 = Mathf.Abs(num3);
			num10 = (float)Mathf.FloorToInt(num3 * 10f);
			if (num10 % 2f != (float)num12)
			{
				num10 += 1f;
			}
		}
		num10 = ((num8 >= 0f) ? num10 : (-num10));
		if (num11 % 2f != (float)num12)
		{
			num7 = Mathf.Abs(num7);
			num11 = (float)Mathf.FloorToInt(num7 * 10f);
			if (num11 % 2f != (float)num12)
			{
				num11 += 1f;
			}
		}
		num11 = ((num9 >= 0f) ? num11 : (-num11));
		float num13 = num10 / 10f / (float)this.segment * 6.2831855f;
		num2 = num11 / 10f / num6 * 6.2831855f;
		float num14 = Mathf.Sin(num13);
		float num15 = Mathf.Cos(num13);
		float num16 = Mathf.Sin(num2);
		float num17 = Mathf.Cos(num2);
		reformCenter = new Vector3(num15 * num16, num14, num15 * -num17);
		int num18 = 1 - reformSize;
		int num19 = 1 - reformSize;
		int num20 = 0;
		int num21 = 0;
		float num22 = (float)(platform.latitudeCount / 10);
		float realRadius = platform.factory.planet.realRadius;
		for (int i = 0; i < reformSize * reformSize; i++)
		{
			num21++;
			num3 = (num10 + (float)num18) / 10f;
			num7 = (num11 + (float)num19) / 10f;
			num19 += 2;
			if (num21 % reformSize == 0)
			{
				num19 = 1 - reformSize;
				num18 += 2;
			}
			if (num3 >= num22 || num3 <= -num22)
			{
				reformIndices[i] = -1;
			}
			else
			{
				num4 = Mathf.FloorToInt(Mathf.Abs(num3));
				if (num5 != PlanetGrid.DetermineLongitudeSegmentCount(num4, this.segment))
				{
					reformIndices[i] = -1;
				}
				else
				{
					int reformIndexForSegment = platform.GetReformIndexForSegment(num3, num7);
					reformIndices[i] = reformIndexForSegment;
					int reformType2 = platform.GetReformType(reformIndexForSegment);
					int reformColor2 = platform.GetReformColor(reformIndexForSegment);
					if (!platform.IsTerrainReformed(reformType2) && (reformType2 != reformType || reformColor2 != reformColor))
					{
						float num23 = num3 / (float)this.segment * 6.2831855f;
						num2 = num7 / num6 * 6.2831855f;
						num14 = Mathf.Sin(num23);
						num15 = Mathf.Cos(num23);
						num16 = Mathf.Sin(num2);
						num17 = Mathf.Cos(num2);
						Vector3 vector = new Vector3(num15 * num16, num14, num15 * -num17);
						if ((vector * realRadius - disableCenter).sqrMagnitude < disableSqrRadius)
						{
							reformIndices[i] = -1;
						}
						else
						{
							reformPoints[num20] = vector;
							num20++;
						}
					}
				}
			}
		}
		return num20;
	}

	public int ReformSnapCircle(int reformSize, int reformType, int reformColor, Vector3 center, float sqrRadius, Vector3[] reformPoints, int[] reformIndices, int[] existIndices, PlatformSystem platform)
	{
		Vector3 vector = center;
		vector.Normalize();
		float num = Mathf.Asin(vector.y);
		float num2 = Mathf.Atan2(vector.x, -vector.z);
		float num3 = num / 6.2831855f * (float)this.segment;
		int num4 = PlanetGrid.DetermineLongitudeSegmentCount(Mathf.FloorToInt(Mathf.Abs(num3)), this.segment);
		float num5 = (float)num4;
		float num6 = num2 / 6.2831855f * num5;
		float num7 = Mathf.Round(num3 * 10f);
		float num8 = Mathf.Round(num6 * 10f);
		float num9 = Mathf.Abs(num7);
		float num10 = Mathf.Abs(num8);
		int num11 = reformSize % 2;
		if (num9 % 2f != (float)num11)
		{
			num3 = Mathf.Abs(num3);
			num9 = (float)Mathf.FloorToInt(num3 * 10f);
			if (num9 % 2f != (float)num11)
			{
				num9 += 1f;
			}
		}
		num9 = ((num7 >= 0f) ? num9 : (-num9));
		if (num10 % 2f != (float)num11)
		{
			num6 = Mathf.Abs(num6);
			num10 = (float)Mathf.FloorToInt(num6 * 10f);
			if (num10 % 2f != (float)num11)
			{
				num10 += 1f;
			}
		}
		num10 = ((num8 >= 0f) ? num10 : (-num10));
		int num12 = 1 - reformSize;
		int num13 = 1 - reformSize;
		int num14 = 0;
		int num15 = 0;
		float num16 = (float)(platform.latitudeCount / 10);
		float realRadius = platform.factory.planet.realRadius;
		bool flag = existIndices != null;
		int num17 = ((existIndices == null) ? 0 : existIndices.Length);
		for (int i = 0; i < reformSize * reformSize; i++)
		{
			num15++;
			num3 = (num9 + (float)num12) / 10f;
			int num18 = num13;
			num6 = (num10 + (float)num13) / 10f;
			num13 += 2;
			if (num15 % reformSize == 0)
			{
				num13 = 1 - reformSize;
				num12 += 2;
			}
			if (num3 >= num16 || num3 <= -num16)
			{
				reformIndices[num14] = -1;
			}
			else
			{
				int num19 = PlanetGrid.DetermineLongitudeSegmentCount(Mathf.FloorToInt(Mathf.Abs(num3)), this.segment);
				if (num4 != num19)
				{
					num6 = (num10 * ((float)num19 / (float)num4) + (float)num18) / 10f;
				}
				int reformIndexForSegment = platform.GetReformIndexForSegment(num3, num6);
				reformIndices[num14] = reformIndexForSegment;
				int reformType2 = platform.GetReformType(reformIndexForSegment);
				int reformColor2 = platform.GetReformColor(reformIndexForSegment);
				if (!platform.IsTerrainReformed(reformType2) && (reformType2 != reformType || reformColor2 != reformColor))
				{
					float num20 = num3 / (float)this.segment * 6.2831855f;
					num2 = num6 / (float)num19 * 6.2831855f;
					float num21 = Mathf.Sin(num20);
					float num22 = Mathf.Cos(num20);
					float num23 = Mathf.Sin(num2);
					float num24 = Mathf.Cos(num2);
					Vector3 vector2 = new Vector3(num22 * num23, num21, num22 * -num24);
					if ((vector2 * realRadius - center).sqrMagnitude > sqrRadius)
					{
						reformIndices[num14] = -1;
					}
					else
					{
						if (flag)
						{
							bool flag2 = false;
							int num25 = 0;
							while (num25 < num17 && existIndices[num25] != 0)
							{
								if (reformIndexForSegment == existIndices[num25])
								{
									flag2 = true;
									break;
								}
								num25++;
							}
							if (flag2)
							{
								reformIndices[num14] = -1;
								goto IL_02FA;
							}
						}
						reformPoints[num14] = vector2;
						num14++;
					}
				}
			}
			IL_02FA:;
		}
		return num14;
	}

	public int SnapDotsNonAlloc(Vector3 begin, Vector3 end, Vector2 interval, float yaw, float planetRadius, float gap, Vector3[] snaps)
	{
		int num = snaps.Length;
		if (num <= 0)
		{
			return 0;
		}
		begin.Normalize();
		end.Normalize();
		float num2 = Mathf.Asin(begin.y);
		float num3 = Mathf.Atan2(begin.x, -begin.z);
		float num4 = Mathf.Asin(end.y);
		float num5 = Mathf.Atan2(end.x, -end.z);
		float num6 = (begin.x * begin.x + begin.z * begin.z) * (float)this.segment * (float)this.segment;
		float num7 = (end.x * end.x + end.z * end.z) * (float)this.segment * (float)this.segment;
		if (num6 < 1f && num7 < 1f && begin.y * end.y >= 0f)
		{
			snaps[0] = new Vector3(0f, (begin.y >= 0f) ? 1f : (-1f), 0f);
			return 1;
		}
		if (num6 < 1f && num7 < 1f)
		{
			num5 = (num3 = 0f);
			num2 = Mathf.Sign(num2) * 3.1415927f * 0.5f;
			num4 = Mathf.Sign(num4) * 3.1415927f * 0.5f;
		}
		else if (num6 < 1f)
		{
			num3 = num5;
			num2 = Mathf.Sign(num2) * 3.1415927f * 0.5f;
		}
		else if (num7 < 1f)
		{
			num5 = num3;
			num4 = Mathf.Sign(num4) * 3.1415927f * 0.5f;
		}
		float num8 = num5 - num3;
		float num9 = num4 - num2;
		num8 = Mathf.Repeat(num8, 6.2831855f);
		if (num8 > 3.1415927f)
		{
			num8 -= 6.2831855f;
		}
		num5 = num3 + num8;
		float num10 = Mathf.Abs(num8);
		float num11 = Mathf.Abs(num9);
		float num12 = Mathf.Cos(num2);
		float num13 = Mathf.Cos(num4);
		float num14 = ((num12 < num13) ? num12 : num13);
		bool flag = Mathf.Repeat(yaw - 45f, 180f) <= 90f;
		if (num10 * num14 * 1.2f > num11 + 0.0001f)
		{
			float num15 = num12 * planetRadius;
			float num16 = (flag ? interval.y : interval.x) / num15;
			float num17 = num2 / 6.2831855f * (float)this.segment;
			float num18 = (float)PlanetGrid.DetermineLongitudeSegmentCount(Mathf.FloorToInt(Mathf.Max(0f, Mathf.Abs(num17) - 0.1f)), this.segment);
			float num19 = 6.2831855f / (num18 * 5f);
			num16 = Mathf.Ceil(num16 / num19) * num19;
			num16 += gap * num19;
			float num20 = num19 * 0.2f;
			int num21 = 0;
			if (num16 > num10)
			{
				snaps[num21++] = this.SnapTo(begin);
				return num21;
			}
			if (num8 > 0f)
			{
				for (float num22 = num3; num22 <= num5 + 0.0001f; num22 += num16)
				{
					snaps[num21++] = this.SnapTo(num22 - num20, num2);
					if (num21 == num)
					{
						return num21;
					}
				}
				return num21;
			}
			for (float num23 = num3; num23 >= num5 - 0.0001f; num23 -= num16)
			{
				snaps[num21++] = this.SnapTo(num23 + num20, num2);
				if (num21 == num)
				{
					return num21;
				}
			}
			return num21;
		}
		else
		{
			float num24 = (flag ? interval.x : interval.y) / planetRadius;
			float num25 = 6.2831855f / (float)(this.segment * 5);
			num24 = Mathf.Ceil(num24 / num25) * num25;
			num24 += gap * num25;
			float num26 = num25 * 0.2f;
			int num27 = 0;
			if (num24 > num11)
			{
				snaps[num27++] = this.SnapTo(begin);
				return num27;
			}
			if (num9 > 0f)
			{
				for (float num28 = num2; num28 <= num4 + 0.0001f; num28 += num24)
				{
					snaps[num27++] = this.SnapTo(num3, num28 - num26);
					if (num27 == num)
					{
						return num27;
					}
				}
				return num27;
			}
			for (float num29 = num2; num29 >= num4 - 0.0001f; num29 -= num24)
			{
				snaps[num27++] = this.SnapTo(num3, num29 + num26);
				if (num27 == num)
				{
					return num27;
				}
			}
			return num27;
		}
	}

	public int SnapDotsByGridNonAlloc(Vector3 begin, Vector3 end, IntVector2 interval, float yaw, float gap, Vector3[] snaps)
	{
		int num = snaps.Length;
		if (num <= 0)
		{
			return 0;
		}
		begin.Normalize();
		end.Normalize();
		float num2 = Mathf.Asin(begin.y);
		float num3 = Mathf.Atan2(begin.x, -begin.z);
		float num4 = Mathf.Asin(end.y);
		float num5 = Mathf.Atan2(end.x, -end.z);
		float num6 = (begin.x * begin.x + begin.z * begin.z) * (float)this.segment * (float)this.segment;
		float num7 = (end.x * end.x + end.z * end.z) * (float)this.segment * (float)this.segment;
		if (num6 < 1f && num7 < 1f && begin.y * end.y >= 0f)
		{
			snaps[0] = new Vector3(0f, (begin.y >= 0f) ? 1f : (-1f), 0f);
			return 1;
		}
		if (num6 < 1f && num7 < 1f)
		{
			num5 = (num3 = 0f);
			num2 = Mathf.Sign(num2) * 3.1415927f * 0.5f;
			num4 = Mathf.Sign(num4) * 3.1415927f * 0.5f;
		}
		else if (num6 < 1f)
		{
			num3 = num5;
			num2 = Mathf.Sign(num2) * 3.1415927f * 0.5f;
		}
		else if (num7 < 1f)
		{
			num5 = num3;
			num4 = Mathf.Sign(num4) * 3.1415927f * 0.5f;
		}
		float num8 = num5 - num3;
		float num9 = num4 - num2;
		num8 = Mathf.Repeat(num8, 6.2831855f);
		if (num8 > 3.1415927f)
		{
			num8 -= 6.2831855f;
		}
		num5 = num3 + num8;
		float num10 = Mathf.Abs(num8);
		float num11 = Mathf.Abs(num9);
		float num12 = Mathf.Cos(num2);
		float num13 = Mathf.Cos(num4);
		float num14 = ((num12 < num13) ? num12 : num13);
		bool flag = Mathf.Repeat(yaw - 45f, 180f) <= 90f;
		if (num10 * num14 * 1.2f > num11 + 0.0001f)
		{
			int num15 = (flag ? interval.y : interval.x) + Mathf.FloorToInt(gap + 0.5f);
			float num16 = num2 / 6.2831855f * (float)this.segment;
			float num17 = (float)PlanetGrid.DetermineLongitudeSegmentCount(Mathf.FloorToInt(Mathf.Max(0f, Mathf.Abs(num16) - 0.1f)), this.segment);
			float num18 = 6.2831855f / (num17 * 5f);
			float num19 = ((num15 < 1) ? num18 : ((float)num15 * num18));
			float num20 = num18 * 0.2f;
			int num21 = 0;
			if (num19 > num10)
			{
				snaps[num21++] = this.SnapTo(begin);
				return num21;
			}
			if (num8 > 0f)
			{
				for (float num22 = num3; num22 <= num5 + 0.0001f; num22 += num19)
				{
					snaps[num21++] = this.SnapTo(num22 - num20, num2);
					if (num21 == num)
					{
						return num21;
					}
				}
				return num21;
			}
			for (float num23 = num3; num23 >= num5 - 0.0001f; num23 -= num19)
			{
				snaps[num21++] = this.SnapTo(num23 + num20, num2);
				if (num21 == num)
				{
					return num21;
				}
			}
			return num21;
		}
		else
		{
			int num24 = (flag ? interval.x : interval.y) + Mathf.FloorToInt(gap + 0.5f);
			float num25 = 6.2831855f / (float)(this.segment * 5);
			float num26 = ((num24 < 1) ? num25 : ((float)num24 * num25));
			float num27 = num25 * 0.2f;
			int num28 = 0;
			if (num26 > num11)
			{
				snaps[num28++] = this.SnapTo(begin);
				return num28;
			}
			if (num9 > 0f)
			{
				for (float num29 = num2; num29 <= num4 + 0.0001f; num29 += num26)
				{
					snaps[num28++] = this.SnapTo(num3, num29 - num27);
					if (num28 == num)
					{
						return num28;
					}
				}
				return num28;
			}
			for (float num30 = num2; num30 >= num4 - 0.0001f; num30 -= num26)
			{
				snaps[num28++] = this.SnapTo(num3, num30 + num27);
				if (num28 == num)
				{
					return num28;
				}
			}
			return num28;
		}
	}

	public int SnapDotsByGratBoxNonAlloc(Vector3 begin, Vector3 end, BPGratBox gratBox, IntVector2 dotSize, bool alwaysHorz, float yaw, float planetRadius, int gap, Vector3[] snaps)
	{
		int num = snaps.Length;
		if (num <= 0)
		{
			return 0;
		}
		begin.Normalize();
		end.Normalize();
		if (Mathf.Repeat(yaw - 45f, 180f) <= 90f)
		{
			IntVector2 intVector = dotSize;
			dotSize.x = intVector.y;
			dotSize.y = intVector.x;
		}
		dotSize.x += gap;
		dotSize.y += gap;
		float num2 = Mathf.Asin(begin.y);
		float num3 = Mathf.Atan2(begin.x, -begin.z);
		float num4 = Mathf.Asin(end.y);
		float num5 = Mathf.Atan2(end.x, -end.z);
		float num6 = (begin.x * begin.x + begin.z * begin.z) * (float)this.segment * (float)this.segment;
		float num7 = (end.x * end.x + end.z * end.z) * (float)this.segment * (float)this.segment;
		if (num6 < 1f && num7 < 1f && begin.y * end.y >= 0f)
		{
			snaps[0] = new Vector3(0f, (begin.y >= 0f) ? 1f : (-1f), 0f);
			return 1;
		}
		if (num6 < 1f && num7 < 1f)
		{
			num3 = 0f;
			num2 = Mathf.Sign(num2) * 3.1415927f * 0.5f;
			num4 = Mathf.Sign(num4) * 3.1415927f * 0.5f;
			gratBox.x = (gratBox.z = 0f);
		}
		else if (num6 < 1f)
		{
			gratBox.x = (gratBox.z = (num3 = num5));
			num2 = Mathf.Sign(num2) * 3.1415927f * 0.5f;
		}
		else if (num7 < 1f)
		{
			gratBox.x = (gratBox.z = num3);
			num4 = Mathf.Sign(num4) * 3.1415927f * 0.5f;
		}
		float num8 = gratBox.z - gratBox.x;
		float num9 = num4 - num2;
		num8 = Mathf.Repeat(num8, 6.2831855f);
		if (num8 > 3.1415927f)
		{
			num8 -= 6.2831855f;
		}
		num5 = num3 + num8;
		float num10 = Mathf.Abs(num8);
		float num11 = Mathf.Abs(num9);
		float num12 = Mathf.Cos(num2);
		float num13 = Mathf.Cos(num4);
		float num14 = ((num12 < num13) ? num12 : num13);
		if (alwaysHorz || num10 * num14 * 1.2f > num11 + 0.0001f)
		{
			gratBox.w = gratBox.y;
			float num15 = num2 / 6.2831855f * (float)this.segment;
			float num16 = (float)PlanetGrid.DetermineLongitudeSegmentCount(Mathf.FloorToInt(Mathf.Max(0f, Mathf.Abs(num15) - 0.1f)), this.segment);
			float num17 = 6.2831855f / (num16 * 5f) * (float)dotSize.x;
			int num18 = 0;
			if (num17 > num10)
			{
				snaps[num18++] = this.SnapTo(begin);
				return num18;
			}
			if (gratBox.z < gratBox.x - 1E-05f)
			{
				gratBox.z += 6.2831855f;
			}
			double num19 = (double)(num3 - gratBox.x);
			double num20 = (double)(num3 - gratBox.z);
			if (num19 > 3.1415927410125732)
			{
				num19 -= 6.2831854820251465;
			}
			if (num19 < -3.1415927410125732)
			{
				num19 += 6.2831854820251465;
			}
			if (num19 < 0.0)
			{
				num19 = -num19;
			}
			if (num20 > 3.1415927410125732)
			{
				num20 -= 6.2831854820251465;
			}
			if (num20 < -3.1415927410125732)
			{
				num20 += 6.2831854820251465;
			}
			if (num20 < 0.0)
			{
				num20 = -num19;
			}
			if (num19 <= num20)
			{
				for (float num21 = gratBox.x; num21 <= gratBox.z + 0.0001f; num21 += num17)
				{
					snaps[num18++] = this.SnapTo(num21, num2);
					if (num18 == num)
					{
						return num18;
					}
				}
				return num18;
			}
			for (float num22 = gratBox.z; num22 >= gratBox.x - 0.0001f; num22 -= num17)
			{
				snaps[num18++] = this.SnapTo(num22, num2);
				if (num18 == num)
				{
					return num18;
				}
			}
			return num18;
		}
		else
		{
			float num23 = 6.2831855f / (float)(this.segment * 5);
			gratBox.x = gratBox.z;
			float num24 = num23 * (float)dotSize.y;
			int num25 = 0;
			if (num24 > num11)
			{
				snaps[num25++] = this.SnapTo(begin);
				return num25;
			}
			if (num9 > 0f)
			{
				for (float num26 = num2; num26 <= num4 + 0.0001f; num26 += num24)
				{
					snaps[num25++] = this.SnapTo(num3, num26);
					if (num25 == num)
					{
						return num25;
					}
				}
				return num25;
			}
			for (float num27 = num2; num27 >= num4 - 0.0001f; num27 -= num24)
			{
				snaps[num25++] = this.SnapTo(num3, num27);
				if (num25 == num)
				{
					return num25;
				}
			}
			return num25;
		}
	}

	public int SnapLineNonAlloc(Vector3 begin, Vector3 end, int path, Vector3[] snaps, out int swerveIndex)
	{
		int num = snaps.Length - 10;
		swerveIndex = 0;
		if (num <= 0)
		{
			return 0;
		}
		begin.Normalize();
		end.Normalize();
		float num2 = Mathf.Asin(begin.y);
		float num3 = Mathf.Atan2(begin.x, -begin.z);
		float num4 = Mathf.Asin(end.y);
		float num5 = Mathf.Atan2(end.x, -end.z);
		float num6 = (begin.x * begin.x + begin.z * begin.z) * (float)this.segment * (float)this.segment;
		float num7 = (end.x * end.x + end.z * end.z) * (float)this.segment * (float)this.segment;
		if (num6 < 1f && num7 < 1f && begin.y * end.y >= 0f)
		{
			snaps[0] = new Vector3(0f, (begin.y >= 0f) ? 1f : (-1f), 0f);
			return 1;
		}
		if (num6 < 1f && num7 < 1f)
		{
			num5 = (num3 = 0f);
			num2 = Mathf.Sign(num2) * 3.1415927f * 0.5f;
			num4 = Mathf.Sign(num4) * 3.1415927f * 0.5f;
		}
		else if (num6 < 1f)
		{
			num3 = num5;
			num2 = Mathf.Sign(num2) * 3.1415927f * 0.5f;
		}
		else if (num7 < 1f)
		{
			num5 = num3;
			num4 = Mathf.Sign(num4) * 3.1415927f * 0.5f;
		}
		float num8 = num5 - num3;
		num8 = Mathf.Repeat(num8, 6.2831855f);
		if (num8 > 3.1415927f)
		{
			num8 -= 6.2831855f;
		}
		if (num8 > 2f)
		{
			num8 -= 3.1415927f;
			if (num4 >= 0f)
			{
				num4 = 3.1415927f - num4;
			}
			else
			{
				num4 = -3.1415927f - num4;
			}
		}
		else if (num8 < -2f)
		{
			num8 += 3.1415927f;
			if (num4 >= 0f)
			{
				num4 = 3.1415927f - num4;
			}
			else
			{
				num4 = -3.1415927f - num4;
			}
		}
		num5 = num3 + num8;
		float num9 = num4 - num2;
		float num10 = 6.2831855f / ((float)this.segment * 5f);
		int num11 = 0;
		if (path == 1)
		{
			int num12 = 0;
			Vector3 zero = Vector3.zero;
			float num13 = num3;
			float num14 = num2;
			float num15 = Mathf.Abs(Mathf.Cos(num14));
			float num16 = 0.6f * Mathf.Sign(num8) * ((num15 > 0.001f) ? (num10 / num15) : (num10 / 0.001f));
			float num17 = 0.99f * Mathf.Sign(num9) * num10;
			this._snap_once(num13, num14, snaps, ref num12, ref zero);
			num13 = num3;
			while ((num13 - num5) * num16 < 0f && num12 < num && num11 < 20000)
			{
				this._snap_once(num13, num14, snaps, ref num12, ref zero);
				num13 += num16;
				num11++;
			}
			this._snap_once(num5, num14, snaps, ref num12, ref zero);
			swerveIndex = num12;
			num14 = num2;
			while ((num14 - num4) * num17 < 0f && num12 < num && num11 < 20000)
			{
				this._snap_once(num5, num14, snaps, ref num12, ref zero);
				num14 += num17;
				num11++;
			}
			this._snap_once(num5, num4, snaps, ref num12, ref zero);
			if (num11 > 19990)
			{
				Debug.LogError("SnapLineNonAlloc 遭遇死循环，已强制终止");
			}
			return num12;
		}
		int num18 = 0;
		Vector3 zero2 = Vector3.zero;
		float num19 = num3;
		float num20 = num2;
		float num21 = 0.99f * Mathf.Sign(num9) * num10;
		this._snap_once(num19, num20, snaps, ref num18, ref zero2);
		num20 = num2;
		while ((num20 - num4) * num21 < 0f && num18 < num && num11 < 20000)
		{
			this._snap_once(num19, num20, snaps, ref num18, ref zero2);
			num20 += num21;
			num11++;
		}
		this._snap_once(num19, num4, snaps, ref num18, ref zero2);
		swerveIndex = num18;
		float num22 = Mathf.Abs(Mathf.Cos(num4));
		float num23 = 0.6f * Mathf.Sign(num8) * ((num22 > 0.001f) ? (num10 / num22) : (num10 / 0.001f));
		num19 = num3;
		while ((num19 - num5) * num23 < 0f && num18 < num && num11 < 20000)
		{
			this._snap_once(num19, num4, snaps, ref num18, ref zero2);
			num19 += num23;
			num11++;
		}
		this._snap_once(num5, num4, snaps, ref num18, ref zero2);
		if (num11 > 19990)
		{
			Debug.LogError("SnapLineNonAlloc 遭遇死循环，已强制终止");
		}
		return num18;
	}

	private void _snap_once(float longitude, float latitude, Vector3[] snaps, ref int count, ref Vector3 lastPos)
	{
		if (count >= snaps.Length)
		{
			return;
		}
		float num = 0.7f / (float)this.segment * (0.7f / (float)this.segment);
		float num2 = latitude;
		float num3 = longitude;
		if (num2 > 1.5707964f)
		{
			num2 = 3.1415927f - num2;
			num3 = 3.1415927f + num3;
		}
		else if (num2 < -1.5707964f)
		{
			num2 = -3.1415927f - num2;
			num3 = 3.1415927f + num3;
		}
		float num4 = num2 / 6.2831855f * (float)this.segment;
		float num5 = (float)PlanetGrid.DetermineLongitudeSegmentCount(Mathf.FloorToInt(Mathf.Max(0f, Mathf.Abs(num4) - 0.1f)), this.segment);
		float num6 = num3 / 6.2831855f * num5;
		num4 = Mathf.Round(num4 * 5f) / 5f;
		float num7 = Mathf.Round(num6 * 5f) / 5f;
		num2 = num4 / (float)this.segment * 6.2831855f;
		num3 = num7 / num5 * 6.2831855f;
		float num8 = Mathf.Sin(num2);
		float num9 = Mathf.Cos(num2);
		float num10 = Mathf.Sin(num3);
		float num11 = Mathf.Cos(num3);
		Vector3 vector = new Vector3(num9 * num10, num8, num9 * -num11);
		if ((vector - lastPos).sqrMagnitude > num)
		{
			int num12 = count;
			count = num12 + 1;
			snaps[num12] = vector;
			lastPos = vector;
		}
	}

	public static int DetermineLongitudeSegmentCount(int latitudeIndex, int segment)
	{
		int num = Mathf.CeilToInt(Mathf.Abs(Mathf.Cos((float)latitudeIndex / ((float)segment / 4f) * 3.1415927f * 0.5f)) * (float)segment);
		if (num < 500)
		{
			return PlanetGrid.segmentTable[num];
		}
		return (num + 49) / 100 * 100;
	}

	public float CalcSegmentsAcross(Vector3 posR, Vector3 posA, Vector3 posB)
	{
		posR.Normalize();
		posA.Normalize();
		posB.Normalize();
		float num = Mathf.Asin(posR.y);
		float num2 = num / 6.2831855f * (float)this.segment;
		float num3 = (float)PlanetGrid.DetermineLongitudeSegmentCount(Mathf.FloorToInt(Mathf.Max(0f, Mathf.Abs(num2) - 0.1f)), this.segment);
		float num4 = Mathf.Max(0.0048f, Mathf.Cos(num) * 3.1415927f * 2f / (num3 * 5f));
		float num5 = 6.2831855f / ((float)this.segment * 5f);
		float num6 = Mathf.Asin(posA.y);
		float num7 = Mathf.Atan2(posA.x, -posA.z);
		float num8 = Mathf.Asin(posB.y);
		float num9 = Mathf.Atan2(posB.x, -posB.z);
		float num10 = Mathf.Abs(Mathf.DeltaAngle(num7 * 57.29578f, num9 * 57.29578f) * 0.017453292f);
		float num11 = Mathf.Abs(num6 - num8);
		float num12 = num11 + num10;
		float num13 = 0f;
		float num14 = 1f;
		if (num12 > 0f)
		{
			num13 = num10 / num12;
			num14 = num11 / num12;
		}
		float num15 = num4 * num13 + num5 * num14;
		return (posA - posB).magnitude / num15;
	}

	public float CalcLocalGridSize(Vector3 posR, Vector3 dir)
	{
		float num = Vector3.Dot(Vector3.Cross(posR, Vector3.up).normalized, dir);
		float magnitude = posR.magnitude;
		posR.Normalize();
		if ((double)Mathf.Abs(num) < 0.7)
		{
			return magnitude * 3.1415927f * 2f / (float)(this.segment * 5);
		}
		float num2 = Mathf.Asin(posR.y);
		float num3 = num2 / 6.2831855f * (float)this.segment;
		float num4 = (float)PlanetGrid.DetermineLongitudeSegmentCount(Mathf.FloorToInt(Mathf.Max(0f, Mathf.Abs(num3) - 0.1f)), this.segment);
		float num5 = Mathf.Max(0.0031415927f, Mathf.Cos(num2) * 3.1415927f * 2f / (num4 * 5f));
		return magnitude * num5;
	}

	public double CalcGeodesicPathSegmentLength(VectorLF3 nbegin, VectorLF3 nend)
	{
		double num = 3.141592653589793;
		double magnitude = (nend - nbegin).magnitude;
		double num2 = num * 2.0 / ((double)this.segment * 5.0);
		double num3 = magnitude;
		if (magnitude > 0.01)
		{
			num3 = Math.Acos(VectorLF3.Dot(nbegin, nend));
		}
		VectorLF3 normalized = (nend - nbegin).normalized;
		VectorLF3 normalized2 = VectorLF3.Cross(nbegin, new VectorLF3(0f, 1f, 0f)).normalized;
		VectorLF3 normalized3 = VectorLF3.Cross(nend, new VectorLF3(0f, 1f, 0f)).normalized;
		double num4 = VectorLF3.Dot(normalized2, normalized);
		double num5 = VectorLF3.Dot(normalized3, normalized);
		bool flag = Math.Abs(num4) < 0.707 || Math.Abs(num5) < 0.707;
		double num6 = Math.Asin(nbegin.y);
		double num7 = Math.Atan2(nbegin.x, -nbegin.z);
		double num8 = Math.Asin(nend.y);
		double num9 = Math.Atan2(nend.x, -nend.z);
		double num10 = (nbegin.x * nbegin.x + nbegin.z * nbegin.z) * (double)this.segment * (double)this.segment;
		double num11 = (nend.x * nend.x + nend.z * nend.z) * (double)this.segment * (double)this.segment;
		if (num10 < 1.0 || num11 < 1.0)
		{
			return num2;
		}
		double num12 = num9 - num7;
		if (num12 < 0.0)
		{
			num12 += num * 2.0;
		}
		if (num12 > num)
		{
			num12 -= num * 2.0;
		}
		if (num12 > 2.0)
		{
			num12 -= 3.1415927410125732;
			if (num8 >= 0.0)
			{
				num8 = 3.1415927410125732 - num8;
			}
			else
			{
				num8 = -3.1415927410125732 - num8;
			}
		}
		else if (num12 < -2.0)
		{
			num12 += 3.1415927410125732;
			if (num8 >= 0.0)
			{
				num8 = 3.1415927410125732 - num8;
			}
			else
			{
				num8 = -3.1415927410125732 - num8;
			}
		}
		num9 = num7 + num12;
		double num13 = num8 - num6;
		if (flag)
		{
			num13 = Math.Abs(num13);
			double num14 = Math.Round(num13 / num2);
			if (num14 < 1.0)
			{
				num14 = 1.0;
			}
			double num15 = num3 / num14;
			if (num15 > num2 * 1.41421)
			{
				num15 = num2 * 1.41421;
			}
			return num15;
		}
		double num16 = num6 / (num * 2.0) * (double)this.segment;
		double num17 = (double)(PlanetGrid.DetermineLongitudeSegmentCount((int)Math.Max(0.0, Math.Abs(num16) - 0.1), this.segment) * 5);
		double num18 = num8 / (num * 2.0) * (double)this.segment;
		double num19 = (double)(PlanetGrid.DetermineLongitudeSegmentCount((int)Math.Max(0.0, Math.Abs(num18) - 0.1), this.segment) * 5);
		double num20 = (num17 + num19) / 2.0;
		num12 = Math.Abs(num12);
		double num21 = Math.Round(num12 / (2.0 * num) * num20);
		if (num21 < 1.0)
		{
			num21 = 1.0;
		}
		return num3 / num21;
	}

	public bool IsPointInGratbox(Vector3 point, Vector4 gratbox)
	{
		point.Normalize();
		Vector2 vector = new Vector2((float)Math.Atan2((double)point.x, (double)(-(double)point.z)), (float)Math.Asin((double)point.y));
		if (vector.y <= gratbox.w && vector.y >= gratbox.y)
		{
			if ((double)gratbox.z > (double)gratbox.x + 1E-05)
			{
				if (vector.x <= gratbox.z && vector.x >= gratbox.x)
				{
					return true;
				}
			}
			else if ((double)gratbox.z < (double)gratbox.x - 1E-05 && (vector.x <= gratbox.z || vector.x >= gratbox.x))
			{
				return true;
			}
		}
		return false;
	}

	public Vector4 GratboxByCenterSize(Vector3 center, int size)
	{
		float num = ((size % 2 == 1) ? 0f : 0.5f);
		center.Normalize();
		float num2 = Mathf.Asin(center.y);
		float num3 = Mathf.Atan2(center.x, -center.z);
		float num4 = num2 / 6.2831855f * (float)this.segment;
		float num5 = (float)PlanetGrid.DetermineLongitudeSegmentCount(Mathf.FloorToInt(Mathf.Max(0f, Mathf.Abs(num4) - 0.1f)), this.segment);
		float num6 = num3 / 6.2831855f * num5;
		num4 = (Mathf.Round(num4 * 5f + num) - num) / 5f;
		float num7 = num4 - ((float)size * 0.5f + 0.05f) / 5f;
		float num8 = num4 + ((float)size * 0.5f + 0.05f) / 5f;
		float num9 = (Mathf.Round(num6 * 5f + num) - num) / 5f;
		float num10 = num9 - ((float)size * 0.5f + 0.05f) / 5f;
		float num11 = num9 + ((float)size * 0.5f + 0.05f) / 5f;
		float num12 = num4 / (float)this.segment;
		float num13 = num7 / (float)this.segment * 6.2831855f;
		float num14 = num8 / (float)this.segment * 6.2831855f;
		num3 = num9 / num5 * 6.2831855f;
		float num15 = num10 / num5 * 6.2831855f;
		float num16 = num11 / num5 * 6.2831855f;
		if (num15 < -3.1415927f)
		{
			num15 += 6.2831855f;
		}
		if (num16 > 3.1415927f)
		{
			num16 -= 6.2831855f;
		}
		return new Vector4(num15, num13, num16, num14);
	}

	public static void GenSegmentTablePNG()
	{
		Texture2D texture2D = new Texture2D(512, 4, TextureFormat.ARGB32, false);
		for (int i = 0; i < 512; i++)
		{
			float num = ((float)(PlanetGrid.segmentTable[i] / 4) + 0.05f) / 255f;
			texture2D.SetPixel(i, 0, new Color(num, num, num, 1f));
			texture2D.SetPixel(i, 1, new Color(num, num, num, 1f));
			texture2D.SetPixel(i, 2, new Color(num, num, num, 1f));
			texture2D.SetPixel(i, 3, new Color(num, num, num, 1f));
		}
		texture2D.Apply();
		FileStream fileStream = new FileStream("D:/segment-table.png", FileMode.Create);
		byte[] array = texture2D.EncodeToPNG();
		fileStream.Write(array, 0, array.Length);
		fileStream.Close();
		Object.Destroy(texture2D);
	}

	public EGridType type;

	public int segment;

	public Quaternion rotation;

	public const float kAltGrid = 1.3333333f;

	public const float kAltShift = 0.2f;

	public static int[] segmentTable = new int[]
	{
		1, 4, 4, 4, 4, 4, 4, 4, 8, 8,
		8, 8, 8, 8, 8, 8, 16, 16, 16, 16,
		20, 20, 20, 20, 20, 20, 20, 20, 32, 32,
		32, 32, 32, 32, 32, 32, 32, 32, 32, 32,
		40, 40, 40, 40, 40, 40, 40, 40, 40, 40,
		40, 40, 40, 40, 60, 60, 60, 60, 60, 60,
		60, 60, 60, 60, 60, 60, 60, 60, 60, 60,
		60, 60, 60, 80, 80, 80, 80, 80, 80, 80,
		80, 80, 80, 80, 80, 80, 80, 80, 80, 80,
		80, 100, 100, 100, 100, 100, 100, 100, 100, 100,
		100, 100, 100, 100, 100, 100, 100, 100, 100, 100,
		100, 100, 100, 100, 120, 120, 120, 120, 120, 120,
		120, 120, 120, 120, 120, 120, 120, 120, 120, 120,
		120, 120, 120, 120, 120, 120, 120, 120, 120, 120,
		160, 160, 160, 160, 160, 160, 160, 160, 160, 160,
		160, 160, 160, 160, 160, 160, 160, 160, 160, 160,
		160, 160, 160, 160, 160, 160, 160, 160, 160, 160,
		160, 160, 160, 160, 160, 160, 160, 200, 200, 200,
		200, 200, 200, 200, 200, 200, 200, 200, 200, 200,
		200, 200, 200, 200, 200, 200, 200, 200, 200, 200,
		200, 200, 200, 200, 200, 200, 200, 200, 200, 200,
		200, 200, 200, 200, 200, 200, 200, 200, 200, 200,
		200, 240, 240, 240, 240, 240, 240, 240, 240, 240,
		240, 240, 240, 240, 240, 240, 240, 240, 240, 240,
		240, 240, 240, 240, 240, 240, 240, 240, 240, 240,
		240, 240, 240, 240, 240, 240, 240, 240, 240, 240,
		240, 240, 240, 240, 240, 240, 240, 240, 240, 240,
		240, 300, 300, 300, 300, 300, 300, 300, 300, 300,
		300, 300, 300, 300, 300, 300, 300, 300, 300, 300,
		300, 300, 300, 300, 300, 300, 300, 300, 300, 300,
		300, 300, 300, 300, 300, 300, 300, 300, 300, 300,
		300, 300, 300, 300, 300, 300, 300, 300, 300, 300,
		300, 300, 300, 300, 300, 300, 300, 300, 300, 300,
		300, 300, 300, 300, 300, 300, 300, 300, 300, 300,
		300, 300, 300, 300, 300, 300, 300, 300, 300, 300,
		300, 400, 400, 400, 400, 400, 400, 400, 400, 400,
		400, 400, 400, 400, 400, 400, 400, 400, 400, 400,
		400, 400, 400, 400, 400, 400, 400, 400, 400, 400,
		400, 400, 400, 400, 400, 400, 400, 400, 400, 400,
		400, 400, 400, 400, 400, 400, 400, 400, 400, 400,
		400, 400, 400, 400, 400, 400, 400, 400, 400, 400,
		400, 400, 400, 400, 400, 400, 400, 400, 400, 400,
		400, 400, 400, 400, 400, 400, 400, 400, 400, 400,
		400, 400, 400, 400, 400, 400, 400, 400, 400, 400,
		400, 400, 400, 400, 400, 400, 400, 400, 400, 400,
		400, 500, 500, 500, 500, 500, 500, 500, 500, 500,
		500, 500, 500, 500, 500, 500, 500, 500, 500, 500,
		500, 500, 500, 500, 500, 500, 500, 500, 500, 500,
		500, 500, 500, 500, 500, 500, 500, 500, 500, 500,
		500, 500, 500, 500, 500, 500, 500, 500, 500, 500,
		500, 500, 500, 500, 500, 500, 500, 500, 500, 500,
		500, 500
	};
}
