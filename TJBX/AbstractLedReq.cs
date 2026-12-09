namespace TJBX
{
	public abstract class AbstractLedReq : Request
	{
		public AbstractLedReq(byte cmd)
		{
			CmdGroup = 162;
			Cmd = cmd;
		}

		public abstract byte[] Serialize();
	}
}
