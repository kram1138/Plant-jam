using System.ComponentModel;
using System.Numerics;
using Raylib_cs;

namespace PlantsJam;

internal static class Program
{
	// STAThread is required if you deploy using NativeAOT on Windows
	// See https://github.com/raylib-cs/raylib-cs/issues/301
	[STAThread]
	public static void Main()
	{
		Raylib.InitWindow(800, 480, "Plant Jam");
		Raylib.SetTargetFPS(60);
		// Raylib.ToggleFullscreen();

		var bar1 = new Vector2(100, 200);
		var barHeight = 200;
		var barWidth = 10;

		var aimHeight = 40;
		var aimPercent = aimHeight / (float)barHeight;
		var aimPos = 0.5f;
		var aimSpeed = 0f;
		var aimAccel = 3f;
		var aimFastAccel = 6f;
		var aimGravity = 2f;
		var aimMaxSpeed = 1f;

		var target = 0f;
		var prevTarget = 0.5f;
		var nextTarget = 0.5f;
		var timeToNextTarget = 0f;
		var currentTime = 0f;
		var targetLimit = aimHeight / (float)barHeight / 2f;

		var plant = new Vector2(400, 400);
		var h = 20f;

		while (!Raylib.WindowShouldClose())
		{
			var delta = Raylib.GetFrameTime();

			if (currentTime >= timeToNextTarget)
			{
				target = nextTarget;

				// If we're moving up, the new target must be below and vice versa
				if (prevTarget < nextTarget)
					nextTarget = MathF.Max(targetLimit, nextTarget - Raylib.GetRandomValue(10, 50) / 100f);
				else
					nextTarget = MathF.Min(1 - targetLimit, nextTarget + Raylib.GetRandomValue(10, 50) / 100f);

				prevTarget = target;
				timeToNextTarget = MathF.Abs(nextTarget - prevTarget) * 2f + Raylib.GetRandomValue(80, 100) / 100f;
				currentTime = 0f;
			}
			else
			{
				currentTime += delta;
				var t = MathF.Min(1f, currentTime / timeToNextTarget);
				target = Interpolation.EaseInOutQuadratic(t) * (nextTarget - prevTarget) + prevTarget;
			}

			if (Raylib.IsKeyDown(Keys.P1B1))
			{
				if (aimSpeed < 0)
					aimSpeed += aimFastAccel * delta;
				else
					aimSpeed += aimAccel * delta;
			}

			aimSpeed -= aimGravity * delta;
			aimSpeed = MathF.Max(-aimMaxSpeed, MathF.Min(aimMaxSpeed, aimSpeed));

			aimPos += aimSpeed * delta;

			if (aimPos < targetLimit)
			{
				aimPos = targetLimit;
				aimSpeed = -aimSpeed * 0.5f;
				if (aimSpeed < 0.01f)
					aimSpeed = 0;
			}
			else if (aimPos > 1 - targetLimit)
			{
				aimPos = 1 - targetLimit;
				aimSpeed = -aimSpeed;
			}


			var aimDelta = MathF.Abs(aimPos - target);
			if (aimDelta < aimPercent / 2f)
			{
				h += delta * aimDelta * 100f;
			}

			Raylib.BeginDrawing();
			{
				Raylib.ClearBackground(Color.SkyBlue);
				Raylib.DrawText($"FPS: {Raylib.GetFPS()}", 10, 10, 12, Color.Black);
				Raylib.DrawText($"Target: {target:F2}", 10, 30, 12, Color.Black);
				Raylib.DrawText($"Next Target: {nextTarget:F2}", 10, 50, 12, Color.Black);
				Raylib.DrawText($"Target Limit: {targetLimit:F2}", 10, 70, 12, Color.Black);
				Raylib.DrawText($"Aim Position: {aimPos:F2}", 10, 90, 12, Color.Black);
				Raylib.DrawText($"Aim Speed: {aimSpeed:F2}", 10, 110, 12, Color.Black);
				Raylib.DrawText($"H: {h:F2}", 10, 130, 12, Color.Black);


				Raylib.DrawRectangleLinesEx(new Rectangle(bar1.X - 2, bar1.Y - 2, barWidth + 4, barHeight + 4), 2, Color.Gray);
				Raylib.DrawRectangle((int)bar1.X, (int)bar1.Y, (int)barWidth, (int)barHeight, Color.LightGray);

				Raylib.DrawRectangle((int)bar1.X, (int)(bar1.Y + barHeight - aimPos * barHeight - aimHeight / 2), barWidth, aimHeight, Color.Green);

				Raylib.DrawCircle((int)bar1.X + barWidth / 2, (int)(bar1.Y + barHeight - target * barHeight), 4, Color.Red);
				// Raylib.DrawCircle((int)bar1.X + barWidth / 2, (int)(bar1.Y + barHeight - nextTarget * barHeight), 4, Color.Blue);

				Raylib.DrawRectangleRounded(new Rectangle(plant.X, plant.Y - h, 20, h), 4, 4, Color.Green);
			}
			Raylib.EndDrawing();
		}

		Raylib.CloseWindow();
	}
}