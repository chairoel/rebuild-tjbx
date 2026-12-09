namespace TJBX
{
	public abstract class AbstractLedResp : Response
	{
		public AbstractLedResp(byte cmd)
		{
			CmdGroup = 162;
			Cmd = cmd;
		}

		public abstract void Deserialize(byte[] bytes);
	}
}
