using System;
using System.Drawing;

namespace ONYX.App.Services;

internal interface IHudSink
{
	bool Takes(string text);

	void Text(string t, Font f, Color c, RectangleF r, StringAlignment h, StringAlignment v, bool gdi, Graphics g);

	void Rect(RectangleF r, Color c, Graphics g, float radius = 0f, bool upward = false, bool squareBottom = false);

	void Meter(RectangleF track, float fillWidth, int step, Color c, Graphics g);

	void Line(PointF[] pts, float width, Color c, Graphics g);

	void Area(PointF[] pts, float bottomY, Color c, Graphics g);

	void Frame(float extent, Color tint, Graphics g, Action<Graphics> draw, Color? center = null);

	void Deco(RectangleF region, Color tint, Graphics g, Action<Graphics> draw);
}
