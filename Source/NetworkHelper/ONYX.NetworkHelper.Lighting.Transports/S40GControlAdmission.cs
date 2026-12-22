namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class S40GControlAdmission
{
	private int _stage;

	private bool _dead;

	private readonly S40GReadEvidence _facts = new S40GReadEvidence();

	internal string Reason { get; private set; } = "os_identity_required";

	internal bool Permit(S40GRequest request)
	{
		if (_dead)
		{
			return false;
		}
		if (_stage == 3)
		{
			S40GProfile profile = _facts.Profile;
			if ((object)profile != null)
			{
				return S40GControlProtocol.Allowed(profile, request);
			}
			return false;
		}
		if (!S40GIdentityProtocol.Allowed(request))
		{
			return false;
		}
		int num = ((request.Ioctl == 3003328) ? 2 : ((S40GIdentityProtocol.U32(request.Buffer, 0) != 0) ? 1 : 0));
		if (num == _stage)
		{
			if (num == 2)
			{
				return _facts.MayRead(S40GControlProtocol.Register(request));
			}
			return true;
		}
		return false;
	}

	internal bool Observe(S40GRequest request, S40GReply reply)
	{
		if (!Permit(request))
		{
			return false;
		}
		bool flag;
		if (_stage == 0)
		{
			flag = S40GIdentityProtocol.Device(reply, out string firmware, out string why) && firmware != "unavailable";
			S40GControlAdmission s40GControlAdmission = this;
			string reason;
			if (flag)
			{
				reason = "effects_required";
			}
			else
			{
				reason = ((firmware == "unavailable") ? "firmware_missing" : why);
			}
			s40GControlAdmission.Reason = reason;
		}
		else if (_stage == 1)
		{
			flag = S40GControlProtocol.Capability(reply, out uint _, out uint _, out string why2);
			Reason = (flag ? "stable_ene_identity_required" : why2);
		}
		else if (_stage == 2)
		{
			flag = S40GIdentityProtocol.Byte(reply, request, out byte value, out string why3);
			if (flag)
			{
				_facts.Observe(S40GControlProtocol.Register(request), value);
				Reason = _facts.Reason;
			}
			else
			{
				Reason = why3;
			}
		}
		else
		{
			flag = S40GControlProtocol.Completion(reply, request, out string why4);
			Reason = why4;
		}
		if (!flag)
		{
			_dead = true;
			return false;
		}
		if (_stage < 2)
		{
			_stage++;
		}
		else if (_stage == 2 && _facts.Ready)
		{
			_stage = 3;
		}
		return true;
	}
}
