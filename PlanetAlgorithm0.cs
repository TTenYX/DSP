using System;

public class PlanetAlgorithm0 : PlanetAlgorithm
{
	public override void GenerateTerrain(double modX, double modY)
	{
		PlanetRawData data = this.planet.data;
		for (int i = 0; i < data.dataLength; i++)
		{
			data.heightData[i] = (ushort)((double)this.planet.radius * 100.0);
			data.biomoData[i] = 0;
		}
	}

	public override void GenerateVegetables()
	{
	}

	public override void GenerateVeins()
	{
	}
}
