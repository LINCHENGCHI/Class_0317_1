using System;

public class Test
{
	public int Mid;
	public int final;

    public object Console { get; internal set; }

    public double GetAvg()
	{
		return (Mid + final) / 2.0;
	}
	public void SetGrade(int m, int f)
	{ 
		Mid = m;
		final = f;
	}
}
