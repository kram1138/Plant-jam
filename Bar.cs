using System.Numerics;
using PlantsJam;
using Raylib_cs;

public class Bar(
	Vector2 position,
	float height,
	float width,
	float aimHeight,
	KeyboardKey key)
{
	private static Sprite sunSprite = new("images/sun.png", 1, 1, Anchor.Center);
	private static Sprite barSprite = new("images/bar.png", 1, 1, Anchor.TopCenter);
	private static AnimatedSprite barColorSprite = new("images/bar-color.png", 3, 1, Anchor.TopCenter, 2);
	private const float AIM_ACCEL = 1.5f;
	private const float AIM_FAST_ACCEL = 4f;
	private const float AIM_GRAVITY = 1f;
	private const float AIM_MAX_SPEED = 1f;
	private const float GROWTH_RATE = 100f;
	private const float SWEET_SPOT_ACCEL = 0.5f;
	private const float SWEET_SPOT_DECEL = 0.5f;
	private const float SWEET_SPOT_MIN_SIZE = 0.4f;
	private const float SWEET_SPOT_MULTIPLIER = 3f;

	private float _aimSpeed;
	private float _aimPos;
	private float _aimLimit = aimHeight / height / 2f;
	private float _aimPercent = aimHeight / height;

	private float _sweetSpot = 1f;
	private bool _inSweetSpot = false;
	private bool _sweetSpotActive = false;
	private bool _wasInSweetSpot = false;

	public float Update(float delta, float target)
	{
		if (Raylib.IsKeyDown(key))
		{
			if (_aimSpeed < 0)
				_aimSpeed += AIM_FAST_ACCEL * delta;
			else
				_aimSpeed += AIM_ACCEL * delta;
		}

		_aimSpeed -= AIM_GRAVITY * delta;
		_aimSpeed = MathF.Max(-AIM_MAX_SPEED, MathF.Min(AIM_MAX_SPEED, _aimSpeed));

		_aimPos += _aimSpeed * delta;

		if (_aimPos < _aimLimit)
		{
			_aimPos = _aimLimit;
			_aimSpeed = -_aimSpeed * 0.5f;
			if (_aimSpeed < 0.01f)
				_aimSpeed = 0;
		}
		else if (_aimPos > 1 - _aimLimit)
		{
			_aimPos = 1 - _aimLimit;
			_aimSpeed = -_aimSpeed;
		}

		var aimDelta = MathF.Abs(_aimPos - target);

		// Not inside target
		if (aimDelta > _aimLimit)
		{

			if (_wasInSweetSpot) _sweetSpotActive = false;
			else if (!_sweetSpotActive && _sweetSpot < 1f)
			{
				_sweetSpot += SWEET_SPOT_DECEL * delta;
				_sweetSpot = MathF.Min(1f, _sweetSpot);
			}
			else if (!_sweetSpotActive)
			{
				_sweetSpotActive = true;
			}
			return 0f;
		}

		_inSweetSpot = aimDelta / _aimPercent < _sweetSpot / 2;
		if (_inSweetSpot && _sweetSpotActive)
		{
			_sweetSpot -= SWEET_SPOT_ACCEL * delta;
			_sweetSpot = MathF.Max(SWEET_SPOT_MIN_SIZE, _sweetSpot);
			_wasInSweetSpot = true;
			return delta * aimDelta * GROWTH_RATE * SWEET_SPOT_MULTIPLIER;
		}
		else
		{
			if (_wasInSweetSpot) _sweetSpotActive = false;
			else if (!_sweetSpotActive && _sweetSpot < 1f)
			{
				_sweetSpot += SWEET_SPOT_DECEL * delta;
				_sweetSpot = MathF.Min(1f, _sweetSpot);
			}
			else if (!_sweetSpotActive)
			{
				_sweetSpotActive = true;
			}
			_wasInSweetSpot = false;
			return delta * aimDelta * GROWTH_RATE;
		}
	}

	public void Draw(float target, float delta)
	{
		// Raylib.DrawRectangle((int)(position.X - width / 2), (int)position.Y, (int)width, (int)height, Color.LightGray);
		Raylib.DrawRectangle((int)(position.X - width / 2), (int)(position.Y + height - _aimPos * height - aimHeight / 2), (int)width, (int)aimHeight, Color.Green);
		Raylib.DrawRectangle((int)(position.X - width / 2), (int)(position.Y + height - _aimPos * height - aimHeight * _sweetSpot / 2f), (int)width, (int)(aimHeight * _sweetSpot), _sweetSpotActive ? _inSweetSpot ? Color.Purple : Color.Blue : Color.Gray);
		barColorSprite.Draw(position.X, position.Y - 263, delta);
		barSprite.Draw(position.X, position.Y - 263, 0);
		sunSprite.Draw(position.X, position.Y + height - target * height, 0);
	}
}