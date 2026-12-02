using System.Formats.Asn1;
using System.Numerics;
using System.Runtime.InteropServices;
using Raylib_cs;

namespace PlantsJam;

public class AnimatedSprite : Sprite
{
	private float FrameTime;
	private float TimeToNextFrame = 0;
	private int Frame = 0;
	private int NumFrames;

	private int Step = 1;

	public AnimatedSprite(
		string filename,
		int sizeX,
		int sizeY,
		Anchor origin,
		float framerate,
		int step = 1
	) : base(filename, sizeX, sizeY, origin)
	{
		NumFrames = sizeX * sizeY / step;
		FrameTime = 1 / framerate;
		TimeToNextFrame = FrameTime;
		Step = step;
	}

	public void Draw(Vector2 position, float delta, int offset = 0)
	{
		UpdateFrame(delta);
		base.Draw(position, offset + Frame * Step);
	}

	public void Draw(int x, int y, float delta, int offset = 0)
	{
		UpdateFrame(delta);
		base.Draw(x, y, offset + Frame * Step);
	}

	public void Draw(float x, float y, float delta, int offset = 0)
	{
		UpdateFrame(delta);
		base.Draw(x, y, offset + Frame * Step);
	}

	private void UpdateFrame(float delta)
	{
		TimeToNextFrame -= delta;
		
		if (TimeToNextFrame < 0)
		{
			TimeToNextFrame += FrameTime;
			Frame = (Frame + 1) % NumFrames;
		}
	}
}