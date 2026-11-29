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
		Raylib.InitWindow(1920, 1080, "Plant Jam");
		Raylib.SetTargetFPS(60);
		Raylib.ToggleFullscreen();

		var barHeight = 500 * 2;
		var barWidth = 30;
		var aimHeight = 120 * 2;

		var bar1 = new Bar(new Vector2(100, Raylib.GetRenderHeight() - barHeight - 100), barHeight, barWidth, aimHeight, Keys.P1B1);
		var bar2 = new Bar(new Vector2(Raylib.GetRenderWidth() - barWidth - 100, Raylib.GetRenderHeight() - barHeight - 100), barHeight, barWidth, aimHeight, Keys.P2B1);

		var target = 0f;
		var prevTarget = 0.5f;
		var nextTarget = 0.5f;
		var timeToNextTarget = 0f;
		var currentTime = 0f;
		var maxTime = 10f;
		var targetLimit = aimHeight / (float)barHeight / 2f;

		var plant1 = new Vector2(500, 400);
		var plant2 = new Vector2(200, 400);
		var h1 = 20f;
		var h2 = 20f;

		while (!Raylib.WindowShouldClose())
		{
			var delta = Raylib.GetFrameTime();

			if (currentTime >= timeToNextTarget)
			{
				target = nextTarget;

				// If we're moving up, the new target must be below and vice versa
				if (prevTarget < nextTarget)
					nextTarget = Raylib.GetRandomValue((int)(targetLimit * 100), 50) / 100f;
				else
					nextTarget = Raylib.GetRandomValue(50, 100 - (int)(targetLimit * 100)) / 100f;

				prevTarget = target;
				timeToNextTarget = MathF.Abs(nextTarget - prevTarget) * Raylib.GetRandomValue(80, 100) / 100f * maxTime;
				currentTime = 0f;
			}
			else
			{
				currentTime += delta;
				var t = MathF.Min(1f, currentTime / timeToNextTarget);
				target = Utils.EaseInOutQuadratic(t) * (nextTarget - prevTarget) + prevTarget;
			}

			h1 += bar1.Update(delta, target);
			h2 += bar2.Update(delta, target);

			Raylib.BeginDrawing();
			{
				Raylib.ClearBackground(Color.SkyBlue);
				Raylib.DrawText($"FPS: {Raylib.GetFPS()}", 10, 10, 12, Color.Black);
				Raylib.DrawText($"Target: {target:F2}", 10, 30, 12, Color.Black);
				Raylib.DrawText($"Next Target: {nextTarget:F2}", 10, 50, 12, Color.Black);
				Raylib.DrawText($"H1: {h1:F2}", 10, 130, 12, Color.Black);
				Raylib.DrawText($"H2: {h2:F2}", 10, 150, 12, Color.Black);

				bar1.Draw(target);
				bar2.Draw(target);

				Raylib.DrawRectangleRounded(new Rectangle(plant1.X, plant1.Y - h1, 20, h1), 4, 4, Color.Green);
				Raylib.DrawRectangleRounded(new Rectangle(plant2.X, plant2.Y - h2, 20, h2), 4, 4, Color.Green);
			}
			Raylib.EndDrawing();
		}

		Raylib.CloseWindow();
	}
}