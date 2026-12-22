using ONYX.Rgb;

namespace ONYX.App.Services.Lighting;

public interface IRgbSceneSink
{
	RgbScene Scene { get; }

	void NoteWebRev(long webRev);

	void Commit(RgbScene next, long webRev);
}
