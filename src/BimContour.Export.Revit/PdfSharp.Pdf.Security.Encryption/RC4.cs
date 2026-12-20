namespace PdfSharp.Pdf.Security.Encryption;

internal class RC4
{
	private readonly byte[] _state = new byte[256];

	public void SetKey(byte[] key)
	{
		SetKey(key, 0, key.Length);
	}

	public void SetKey(byte[] key, int length)
	{
		SetKey(key, 0, length);
	}

	public void SetKey(byte[] key, int offset, int length)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < 256; i++)
		{
			_state[i] = (byte)i;
		}
		for (int j = 0; j < 256; j++)
		{
			num2 = (key[num + offset] + _state[j] + num2) & 0xFF;
			byte b = _state[j];
			_state[j] = _state[num2];
			_state[num2] = b;
			num = (num + 1) % length;
		}
	}

	public void Encrypt(byte[] data)
	{
		Encrypt(data, data.Length);
	}

	public void Encrypt(byte[] data, int length)
	{
		Encrypt(data, 0, length);
	}

	public void Encrypt(byte[] data, int offset, int length)
	{
		Encrypt(data, offset, length, data);
	}

	public void Encrypt(byte[] inputData, byte[] outputData)
	{
		Encrypt(inputData, 0, inputData.Length, outputData);
	}

	public void Encrypt(byte[] inputData, int offset, int length, byte[] outputData)
	{
		length += offset;
		int num = 0;
		int num2 = 0;
		for (int i = offset; i < length; i++)
		{
			num = (num + 1) & 0xFF;
			num2 = (_state[num] + num2) & 0xFF;
			byte b = _state[num];
			_state[num] = _state[num2];
			_state[num2] = b;
			outputData[i] = (byte)(inputData[i] ^ _state[(_state[num] + _state[num2]) & 0xFF]);
		}
	}
}
