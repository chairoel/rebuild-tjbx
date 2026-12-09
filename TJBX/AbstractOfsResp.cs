namespace TJBX
{
	public abstract class AbstractOfsResp : Response
	{
		public AbstractOfsResp(byte cmd)
		{
			CmdGroup = 161;
			Cmd = cmd;
		}

		public abstract void Deserialize(byte[] bytes);
	}
}
