namespace TJBX
{
	public abstract class AbstractOfsReq : Request
	{
		public AbstractOfsReq(byte cmd)
		{
			CmdGroup = 161;
			Cmd = cmd;
		}

		public abstract byte[] Serialize();
	}
}
