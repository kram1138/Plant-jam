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
		Raylib.InitWindow(1000, 1000, "Plant Jam");
		Raylib.SetTargetFPS(60);
		// Raylib.ToggleFullscreen();

		var screenHeight = Raylib.GetRenderHeight();
		var screenWidth = Raylib.GetRenderWidth();

		var barHeight = 821-263 - 20;
		var barWidth = 50;
		var aimHeight = 120;

		var bar1 = new Bar(new Vector2(600, screenHeight - barHeight - 100), barHeight, barWidth, aimHeight, Keys.P1B1);
		var bar2 = new Bar(new Vector2(screenWidth - barWidth - 600, screenHeight - barHeight - 100), barHeight, barWidth, aimHeight, Keys.P2B1);

		var target = 0f;
		var prevTarget = 0.5f;
		var nextTarget = 0.5f;
		var timeToNextTarget = 0f;
		var currentTime = 0f;
		var maxTime = 10f;
		var targetLimit = aimHeight / (float)barHeight / 2f;

		var plant1Pos = new Vector2(800, screenHeight - 200);
		var plant2Pos = new Vector2(1300, screenHeight - 200);
		var h1 = 0f;
		var h2 = 0f;

		var goal = 300f;

		var plantSprite = new Sprite("images/plant_spritesheet.png", 9, 1, Anchor.BottomCenter);
		var plantColorSprite = new AnimatedSprite("images/plant-color.png", 9, 2, Anchor.BottomCenter, 2, 9);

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
				Raylib.ClearBackground(Color.Black);
				Raylib.DrawRectangle((screenWidth - screenHeight) / 2, 0, screenHeight, screenHeight, new Color(235, 224, 211));
				
				Raylib.DrawText($"FPS: {Raylib.GetFPS()}", 10, 10, 12, Color.Black);
				Raylib.DrawText($"Target: {target:F2}", 10, 30, 12, Color.Black);
				Raylib.DrawText($"Next Target: {nextTarget:F2}", 10, 50, 12, Color.Black);
				Raylib.DrawText($"H1: {h1:F2}", 10, 130, 12, Color.Black);
				Raylib.DrawText($"H2: {h2:F2}", 10, 150, 12, Color.Black);

				bar1.Draw(target, delta);
				bar2.Draw(target, delta);

				plantSprite.Draw(plant1Pos, (int)(h1 / goal * 9));
				plantSprite.Draw(plant2Pos, (int)(h2 / goal * 9));
				plantColorSprite.Draw(plant1Pos, delta, (int)(h1 / goal * 9));
				plantColorSprite.Draw(plant2Pos, delta, (int)(h2 / goal * 9));
			}
			Raylib.EndDrawing();
		}

		Raylib.CloseWindow();
	}
}