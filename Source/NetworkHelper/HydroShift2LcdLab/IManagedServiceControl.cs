namespace ONYX.HydroShift2LcdLab;

public interface IManagedServiceControl
{
	ServiceSnapshot Query(string name);

	void Stop(string name);

	void Start(string name);
}
