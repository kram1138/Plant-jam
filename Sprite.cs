using System.Formats.Asn1;
using System.Numerics;
using Raylib_cs;

namespace PlantsJam;

public enum Anchor
{
	Center,
	TopLeft,
	TopCenter,
	TopRight,
	BottomLeft,
	BottomCenter,
	BottomRight,
	LeftCenter,
	RightCenter
}

public class Sprite
{
	private Texture2D tex;
	private int SizeX;
	private int SizeY;
	private int FrameWidth;
	private int FrameHeight;
	private Vector2 Offset;

	public Sprite(string filename, int sizeX, int sizeY, Anchor origin)
	{
		tex = Raylib.LoadTexture(filename);
		SizeX = sizeX;
		SizeY = sizeY;
		FrameWidth = tex.Width / sizeX;
		FrameHeight = tex.Height / sizeY;

		Offset = origin switch
		{
			Anchor.Center => new Vector2(FrameWidth / 2, FrameHeight / 2),
			Anchor.TopLeft => new Vector2(0, 0),
			Anchor.TopCenter => new Vector2(FrameWidth / 2, 0),
			Anchor.TopRight => new Vector2(FrameWidth, 0),
			Anchor.BottomLeft => new Vector2(0, FrameHeight),
			Anchor.BottomCenter => new Vector2(FrameWidth / 2, FrameHeight),
			Anchor.BottomRight => new Vector2(FrameWidth, FrameHeight),
			Anchor.LeftCenter => new Vector2(0, FrameHeight / 2),
			Anchor.RightCenter => new Vector2(FrameWidth, FrameHeight / 2),
			_ =>new Vector2(0, 0)
		};
	}

	public void Draw(Vector2 position, int frame)
	{
		var rect = new Rectangle(
			frame % SizeX * FrameWidth,
			frame / SizeX * FrameHeight,
			FrameWidth,
			FrameHeight);

		if (rect.Y > SizeY * FrameHeight) throw new IndexOutOfRangeException($"Frame {frame} is outside of the image. x: {frame % SizeX * FrameWidth}, y: {frame / SizeX * FrameHeight} ");

		Raylib.DrawTextureRec(tex, rect, position - Offset, Color.White);
		Raylib.DrawCircle((int)position.X, (int)position.Y, 3f, Color.Blue);
		Raylib.DrawRectangleLines((int)(position - Offset).X, (int)(position - Offset).Y, FrameWidth, FrameHeight, Color.Pink);
	}

	public void Draw(int x, int y, int frame)
	{
		var rect = new Rectangle(
			frame % SizeX * FrameWidth,
			frame / SizeX * FrameHeight,
			FrameWidth,
			FrameHeight);

		if (rect.Y > SizeY) throw new IndexOutOfRangeException("Frame is outside of the image");

		var position = new Vector2(x, y);
		Raylib.DrawTextureRec(tex, rect, position - Offset, Color.White);
		Raylib.DrawCircle(x, y, 3f, Color.Blue);
		Raylib.DrawRectangleLines((int)(position - Offset).X, (int)(position - Offset).Y, FrameWidth, FrameHeight, Color.Pink);
	}

	public void Draw(float x, float y, int frame)
	{
		var rect = new Rectangle(
			frame % SizeX * FrameWidth,
			frame / SizeX * FrameHeight,
			FrameWidth,
			FrameHeight);

		if (rect.Y > SizeY) throw new IndexOutOfRangeException("Frame is outside of the image");

		var position = new Vector2(x, y);
		Raylib.DrawTextureRec(tex, rect, position - Offset, Color.White);
		Raylib.DrawCircle((int)x, (int)y, 3f, Color.Blue);
		Raylib.DrawRectangleLines((int)(position - Offset).X, (int)(position - Offset).Y, FrameWidth, FrameHeight, Color.Pink);
	}
}