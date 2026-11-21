public static class Interpolation
{
	public static float EaseInOutCubic(float t)
		=> t < 0.5f ? 4f * t * t * t : 1f - MathF.Pow(-2f * t + 2f, 3f) / 2f;

	public static float EaseInOutQuadratic(float t)
		=> t < 0.5f ? 2f * t * t : 1f - MathF.Pow(-2f * t + 2f, 2f) / 2f;
}