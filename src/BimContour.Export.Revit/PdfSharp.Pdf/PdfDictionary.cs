using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Text;
using PdfSharp.Diagnostics;
using PdfSharp.Drawing;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.Filters;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Internal;

namespace PdfSharp.Pdf;

[DebuggerDisplay("{DebuggerDisplay}")]
internal class PdfDictionary : PdfObject, IEnumerable<KeyValuePair<string, PdfItem?>>, IEnumerable
{
	[DebuggerDisplay("{DebuggerDisplay}")]
	public sealed class DictionaryElements : IDictionary<string, PdfItem?>, ICollection<KeyValuePair<string, PdfItem?>>, IEnumerable<KeyValuePair<string, PdfItem?>>, IEnumerable, ICloneable
	{
		private Dictionary<string, PdfItem?> _elements;

		private PdfDictionary _ownerDictionary;

		internal PdfDictionary Owner => _ownerDictionary ?? NRT.ThrowOnNull<PdfDictionary>();

		public bool IsReadOnly => false;

		public PdfItem? this[string key]
		{
			get
			{
				_elements.TryGetValue(key, out PdfItem value);
				return value;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value is PdfObject { IsIndirect: not false } pdfObject)
				{
					value = pdfObject.Reference;
				}
				_elements[key] = value;
			}
		}

		public PdfItem? this[PdfName key]
		{
			get
			{
				return this[key.Value];
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value is PdfObject { IsIndirect: not false } pdfObject)
				{
					value = pdfObject.Reference;
				}
				_elements[key.Value] = value;
			}
		}

		public PdfName[] KeyNames
		{
			get
			{
				Dictionary<string, PdfItem?>.KeyCollection keys = _elements.Keys;
				int count = ((ICollection)keys).Count;
				string[] array = new string[count];
				((ICollection)keys).CopyTo((Array)array, 0);
				PdfName[] array2 = new PdfName[count];
				for (int i = 0; i < count; i++)
				{
					array2[i] = new PdfName(array[i]);
				}
				return array2;
			}
		}

		public ICollection<string> Keys
		{
			get
			{
				Dictionary<string, PdfItem?>.KeyCollection keys = _elements.Keys;
				string[] array = new string[((ICollection)keys).Count];
				((ICollection)keys).CopyTo((Array)array, 0);
				return array;
			}
		}

		public ICollection<PdfItem?> Values
		{
			get
			{
				Dictionary<string, PdfItem?>.ValueCollection values = _elements.Values;
				PdfItem[] array = new PdfItem[((ICollection)values).Count];
				((ICollection)values).CopyTo((Array)array, 0);
				return array;
			}
		}

		public bool IsFixedSize => false;

		public bool IsSynchronized => false;

		public int Count => _elements.Count;

		public object SyncRoot => null;

		public ArrayOrSingleItemHelper ArrayOrSingleItem => new ArrayOrSingleItemHelper(this);

		internal string DebuggerDisplay
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "key={0}:(", _elements.Count);
				bool flag = false;
				foreach (string item in (IEnumerable<string>)_elements.Keys)
				{
					if (flag)
					{
						stringBuilder.Append(' ');
					}
					flag = true;
					stringBuilder.Append(item);
				}
				stringBuilder.Append(')');
				return stringBuilder.ToString();
			}
		}

		internal DictionaryElements(PdfDictionary ownerDictionary)
		{
			_elements = new Dictionary<string, PdfItem>();
			_ownerDictionary = ownerDictionary;
		}

		object ICloneable.Clone()
		{
			DictionaryElements dictionaryElements = (DictionaryElements)MemberwiseClone();
			dictionaryElements._elements = new Dictionary<string, PdfItem>(dictionaryElements._elements);
			dictionaryElements._ownerDictionary = null;
			return dictionaryElements;
		}

		public DictionaryElements Clone()
		{
			return (DictionaryElements)((ICloneable)this).Clone();
		}

		internal void ChangeOwner(PdfDictionary ownerDictionary)
		{
			_ = _ownerDictionary;
			_ownerDictionary = ownerDictionary;
			ownerDictionary._elements = this;
		}

		public bool GetBoolean(string key, bool create)
		{
			object item = this[key];
			if (item == null)
			{
				if (create)
				{
					this[key] = new PdfBoolean();
				}
				return false;
			}
			PdfReference.Dereference(ref item);
			if (!(item is PdfBoolean { Value: var value }))
			{
				if (!(item is PdfBooleanObject { Value: var value2 }))
				{
					throw new InvalidCastException("GetBoolean: Object is not a boolean.");
				}
				return value2;
			}
			return value;
		}

		public bool GetBoolean(string key)
		{
			return GetBoolean(key, create: false);
		}

		public void SetBoolean(string key, bool value)
		{
			this[key] = new PdfBoolean(value);
		}

		public int GetInteger(string key, bool create)
		{
			object obj = this[key];
			if (obj == null)
			{
				if (create)
				{
					this[key] = new PdfInteger();
				}
				return 0;
			}
			if (obj is PdfNull)
			{
				return 0;
			}
			if (obj is PdfReference pdfReference)
			{
				obj = pdfReference.Value;
			}
			if (!(obj is PdfInteger { Value: var value }))
			{
				if (!(obj is PdfIntegerObject { Value: var value2 }))
				{
					throw new InvalidCastException("GetInteger: Object is not an integer.");
				}
				return value2;
			}
			return value;
		}

		public int GetInteger(string key)
		{
			return GetInteger(key, create: false);
		}

		public uint GetUnsignedInteger(string key, bool create)
		{
			object obj = this[key];
			if (obj == null)
			{
				if (create)
				{
					this[key] = new PdfInteger();
				}
				return 0u;
			}
			if (obj is PdfNull)
			{
				return 0u;
			}
			if (obj is PdfReference pdfReference)
			{
				obj = pdfReference.Value;
			}
			if (!(obj is PdfInteger pdfInteger))
			{
				if (!(obj is PdfIntegerObject pdfIntegerObject))
				{
					if (obj is PdfLongInteger { Value: var value } pdfLongInteger)
					{
						if (value < 0 || value > uint.MaxValue)
						{
							throw new InvalidCastException("GetUnsignedInteger: Long integer object is not an integer.");
						}
						return (uint)pdfLongInteger.Value;
					}
					throw new InvalidCastException("GetUnsignedInteger: Object is not an integer.");
				}
				return (uint)pdfIntegerObject.Value;
			}
			return (uint)pdfInteger.Value;
		}

		public uint GetUnsignedInteger(string key)
		{
			return GetUnsignedInteger(key, create: false);
		}

		public void SetInteger(string key, int value)
		{
			this[key] = new PdfInteger(value);
		}

		public double GetReal(string key, bool create)
		{
			object obj = this[key];
			if (obj == null)
			{
				if (create)
				{
					this[key] = new PdfReal();
				}
				return 0.0;
			}
			if (obj is PdfReference pdfReference)
			{
				obj = pdfReference.Value;
			}
			if (!(obj is PdfReal { Value: var value }))
			{
				if (!(obj is PdfRealObject { Value: var value2 }))
				{
					if (!(obj is PdfInteger pdfInteger))
					{
						if (obj is PdfIntegerObject pdfIntegerObject)
						{
							return pdfIntegerObject.Value;
						}
						throw new InvalidCastException("GetReal: Object is not a number.");
					}
					return pdfInteger.Value;
				}
				return value2;
			}
			return value;
		}

		public double GetReal(string key)
		{
			return GetReal(key, create: false);
		}

		public void SetReal(string key, double value)
		{
			this[key] = new PdfReal(value);
		}

		public string GetString(string key, bool create)
		{
			object obj = this[key];
			if (obj == null)
			{
				if (create)
				{
					this[key] = new PdfString();
				}
				return "";
			}
			if (obj is PdfReference pdfReference)
			{
				obj = pdfReference.Value;
			}
			if (!(obj is PdfString pdfString))
			{
				if (!(obj is PdfStringObject pdfStringObject))
				{
					if (!(obj is PdfName pdfName))
					{
						if (obj is PdfNameObject pdfNameObject)
						{
							return pdfNameObject.Value;
						}
						throw new InvalidCastException("GetString: Object is not a string.");
					}
					return pdfName.Value;
				}
				return pdfStringObject.Value;
			}
			return pdfString.Value;
		}

		public string GetString(string key)
		{
			return GetString(key, create: false);
		}

		public bool TryGetString(string key, [_003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003EMaybeNullWhen(false)] out string value)
		{
			value = null;
			PdfItem pdfItem = this[key];
			if (pdfItem == null)
			{
				return false;
			}
			if (pdfItem is PdfReference pdfReference)
			{
				pdfItem = pdfReference.Value;
			}
			if (!(pdfItem is PdfString pdfString))
			{
				if (!(pdfItem is PdfStringObject pdfStringObject))
				{
					if (!(pdfItem is PdfName pdfName))
					{
						if (pdfItem is PdfNameObject pdfNameObject)
						{
							value = pdfNameObject.Value;
							return true;
						}
						return false;
					}
					value = pdfName.Value;
					return true;
				}
				value = pdfStringObject.Value;
				return true;
			}
			value = pdfString.Value;
			return true;
		}

		public void SetString(string key, string value)
		{
			this[key] = new PdfString(value);
		}

		public string GetName(string key)
		{
			PdfItem pdfItem = this[key];
			if (pdfItem == null)
			{
				return "";
			}
			if (pdfItem is PdfReference pdfReference)
			{
				pdfItem = pdfReference.Value;
			}
			if (!(pdfItem is PdfName pdfName))
			{
				if (pdfItem is PdfNameObject pdfNameObject)
				{
					return pdfNameObject.Value;
				}
				throw new InvalidCastException("GetName: Object is not a name.");
			}
			return pdfName.Value;
		}

		public void SetName(string key, string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.Length == 0 || value[0] != '/')
			{
				value = "/" + value;
			}
			this[key] = new PdfName(value);
		}

		public PdfRectangle GetRectangle(string key, bool create)
		{
			PdfRectangle result = new PdfRectangle();
			PdfItem pdfItem = this[key];
			if (pdfItem == null)
			{
				if (create)
				{
					result = (PdfRectangle)(this[key] = new PdfRectangle());
				}
				return result;
			}
			if (pdfItem is PdfReference pdfReference)
			{
				pdfItem = pdfReference.Value;
			}
			if (pdfItem is PdfArray pdfArray)
			{
				PdfArray.ArrayElements elements = pdfArray.Elements;
				if (elements != null && elements.Count == 4)
				{
					result = (PdfRectangle)(this[key] = new PdfRectangle(pdfArray.Elements.GetReal(0), pdfArray.Elements.GetReal(1), pdfArray.Elements.GetReal(2), pdfArray.Elements.GetReal(3)));
					goto IL_009c;
				}
			}
			result = (PdfRectangle)pdfItem;
			goto IL_009c;
			IL_009c:
			return result;
		}

		public PdfRectangle GetRectangle(string key)
		{
			return GetRectangle(key, create: false);
		}

		public void SetRectangle(string key, PdfRectangle rect)
		{
			_elements[key] = rect;
		}

		public XMatrix GetMatrix(string key, bool create)
		{
			XMatrix result = default;
			PdfItem pdfItem = this[key];
			if (pdfItem == null)
			{
				if (create)
				{
					this[key] = new PdfLiteral("[1 0 0 1 0 0]");
				}
				return result;
			}
			if (pdfItem is PdfReference pdfReference)
			{
				pdfItem = pdfReference.Value;
			}
			if (pdfItem is PdfArray pdfArray)
			{
				PdfArray.ArrayElements elements = pdfArray.Elements;
				if (elements != null && elements.Count == 6)
				{
					return new XMatrix(pdfArray.Elements.GetReal(0), pdfArray.Elements.GetReal(1), pdfArray.Elements.GetReal(2), pdfArray.Elements.GetReal(3), pdfArray.Elements.GetReal(4), pdfArray.Elements.GetReal(5));
				}
			}
			else if (pdfItem is PdfLiteral)
			{
				throw new NotImplementedException("Parsing matrix from literal.");
			}
			throw new InvalidCastException("Element is not an array with 6 values.");
		}

		public XMatrix GetMatrix(string key)
		{
			return GetMatrix(key, create: false);
		}

		public void SetMatrix(string key, XMatrix matrix)
		{
			_elements[key] = PdfLiteral.FromMatrix(matrix);
		}

		public DateTime GetDateTime(string key, DateTime defaultValue)
		{
			PdfItem pdfItem = this[key];
			if (pdfItem == null)
			{
				return defaultValue;
			}
			if (pdfItem is PdfReference pdfReference)
			{
				pdfItem = pdfReference.Value;
			}
			if (pdfItem is PdfDate pdfDate)
			{
				return pdfDate.Value;
			}
			string value;
			if (pdfItem is PdfString pdfString)
			{
				value = pdfString.Value;
			}
			else
			{
				if (!(pdfItem is PdfStringObject pdfStringObject))
				{
					throw new InvalidCastException("GetName: Object is not a name.");
				}
				value = pdfStringObject.Value;
			}
			if (value != "")
			{
				try
				{
					defaultValue = Parser.ParseDateTime(value, defaultValue);
				}
				catch
				{
				}
			}
			return defaultValue;
		}

		public void SetDateTime(string key, DateTime value)
		{
			_elements[key] = new PdfDate(value);
		}

		internal int GetEnumFromName(string key, object defaultValue, bool create)
		{
			if (!(defaultValue is Enum))
			{
				throw new ArgumentException("defaultValue");
			}
			PdfItem pdfItem = this[key];
			if (pdfItem == null)
			{
				if (create)
				{
					this[key] = new PdfName(defaultValue.ToString());
				}
				return (int)defaultValue;
			}
			return (int)Enum.Parse(defaultValue.GetType(), pdfItem.ToString()?.Substring(1) ?? "", ignoreCase: false);
		}

		internal int GetEnumFromName(string key, object defaultValue)
		{
			return GetEnumFromName(key, defaultValue, create: false);
		}

		internal void SetEnumAsName(string key, object value)
		{
			if (!(value is Enum))
			{
				throw new ArgumentException("value");
			}
			_elements[key] = new PdfName("/" + value);
		}

		public PdfItem? GetValue(string key, VCF options)
		{
			PdfItem pdfItem = this[key];
			if ((pdfItem == null || pdfItem is PdfNull || (pdfItem is PdfReference pdfReference && pdfReference.Value is PdfNullObject)) ? true : false)
			{
				if (options != VCF.None)
				{
					Type valueType = GetValueType(key);
					if (!(valueType != null))
					{
						throw new NotImplementedException("Cannot create value for key: " + key);
					}
					PdfObject pdfObject;
					if (typeof(PdfDictionary).IsAssignableFrom(valueType))
					{
						pdfItem = (pdfObject = CreateDictionary(valueType, null));
					}
					else
					{
						if (!typeof(PdfArray).IsAssignableFrom(valueType))
						{
							throw new NotImplementedException("Type other than array or dictionary.");
						}
						pdfItem = (pdfObject = CreateArray(valueType, null));
					}
					if (options == VCF.CreateIndirect)
					{
						_ownerDictionary?.Owner.IrefTable.Add(pdfObject);
						this[key] = pdfObject.Reference;
					}
					else
					{
						this[key] = pdfObject;
					}
				}
			}
			else
			{
				if (pdfItem is PdfReference pdfReference2)
				{
					pdfItem = pdfReference2.Value;
					if (pdfItem == null)
					{
						throw new InvalidOperationException("Indirect reference without value.");
					}
					Type valueType2 = GetValueType(key);
					if (valueType2 != null && valueType2 != pdfItem.GetType())
					{
						if (typeof(PdfDictionary).IsAssignableFrom(valueType2))
						{
							pdfItem = CreateDictionary(valueType2, (PdfDictionary)pdfItem);
						}
						else
						{
							if (!typeof(PdfArray).IsAssignableFrom(valueType2))
							{
								throw new NotImplementedException("Type other than array or dictionary.");
							}
							pdfItem = CreateArray(valueType2, (PdfArray)pdfItem);
						}
					}
					return pdfItem;
				}
				PdfDictionary pdfDictionary = pdfItem as PdfDictionary;
				if (pdfDictionary != null)
				{
					Type valueType3 = GetValueType(key);
					if (pdfDictionary.GetType() != valueType3)
					{
						pdfDictionary = CreateDictionary(valueType3, pdfDictionary);
					}
					return pdfDictionary;
				}
				PdfArray pdfArray = pdfItem as PdfArray;
				if (pdfArray != null)
				{
					Type valueType4 = GetValueType(key);
					if (valueType4 != null && valueType4 != pdfArray.GetType())
					{
						pdfArray = CreateArray(valueType4, pdfArray);
					}
					return pdfArray;
				}
			}
			return pdfItem;
		}

		public PdfItem? GetValue(string key)
		{
			return GetValue(key, VCF.None);
		}

		private Type? GetValueType(string key)
		{
			Type result = null;
			DictionaryMeta meta = _ownerDictionary.Meta;
			if (meta != null)
			{
				KeyDescriptor keyDescriptor = meta[key];
				if (keyDescriptor != null)
				{
					result = keyDescriptor.GetValueType();
				}
			}
			return result;
		}

		private PdfArray CreateArray(Type type, PdfArray? oldArray)
		{
			PdfArray pdfArray = ((oldArray != null) ? (type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(PdfArray) }, null).Invoke(new object[1] { oldArray }) as PdfArray) : (type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(PdfDocument) }, null).Invoke(new object[1] { _ownerDictionary.Owner }) as PdfArray));
			return pdfArray ?? NRT.ThrowOnNull<PdfArray>();
		}

		private PdfDictionary CreateDictionary(Type type, PdfDictionary? oldDictionary)
		{
			PdfDictionary pdfDictionary = ((oldDictionary != null) ? (type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(PdfDictionary) }, null).Invoke(new object[1] { oldDictionary }) as PdfDictionary) : (type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(PdfDocument) }, null).Invoke(new object[1] { _ownerDictionary.Owner }) as PdfDictionary));
			return pdfDictionary ?? NRT.ThrowOnNull<PdfDictionary>();
		}

		private PdfItem CreateValue(Type type, PdfDictionary? oldValue)
		{
			PdfObject pdfObject = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(PdfDocument) }, null).Invoke(new object[1] { _ownerDictionary.Owner }) as PdfObject;
			if (oldValue != null)
			{
				pdfObject.Reference = oldValue.Reference;
				if (pdfObject.Reference != null)
				{
					pdfObject.Reference.Value = pdfObject;
					if (pdfObject is PdfDictionary pdfDictionary)
					{
						pdfDictionary._elements = oldValue._elements;
					}
				}
			}
			return pdfObject ?? NRT.ThrowOnNull<PdfItem>();
		}

		public void SetValue(string key, PdfItem value)
		{
			_elements[key] = value;
		}

		public PdfObject? GetObject(string key)
		{
			PdfItem pdfItem = this[key];
			if (pdfItem is PdfReference pdfReference)
			{
				return pdfReference.Value;
			}
			return pdfItem as PdfObject;
		}

		public PdfDictionary? GetDictionary(string key)
		{
			return GetObject(key) as PdfDictionary;
		}

		public PdfArray? GetArray(string key)
		{
			return GetObject(key) as PdfArray;
		}

		public PdfReference? GetReference(string key)
		{
			return this[key] as PdfReference;
		}

		public void SetObject(string key, PdfObject obj)
		{
			if (obj.Reference != null)
			{
				throw new ArgumentException("PdfObject must not be an indirect object.", "obj");
			}
			this[key] = obj;
		}

		public void SetReference(string key, PdfObject obj)
		{
			if (obj.Reference == null)
			{
				throw new ArgumentException("PdfObject must be an indirect object.", "obj");
			}
			this[key] = obj.Reference;
		}

		public void SetReference(string key, PdfReference? iref)
		{
			if (iref == null)
			{
				throw new ArgumentNullException("iref");
			}
			this[key] = iref;
		}

		public IEnumerator<KeyValuePair<string, PdfItem?>> GetEnumerator()
		{
			return _elements.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)_elements).GetEnumerator();
		}

		public bool Remove(string key)
		{
			return _elements.Remove(key);
		}

		public bool Remove(KeyValuePair<string, PdfItem?> item)
		{
			throw new NotImplementedException();
		}

		public bool ContainsKey(string key)
		{
			return _elements.ContainsKey(key);
		}

		public bool Contains(KeyValuePair<string, PdfItem?> item)
		{
			throw new NotImplementedException();
		}

		public void Clear()
		{
			_elements.Clear();
		}

		public void Add(string key, PdfItem? value)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (key[0] != '/')
			{
				throw new ArgumentException("The key must start with a slash '/'.");
			}
			if (value is PdfObject { IsIndirect: not false } pdfObject)
			{
				value = pdfObject.Reference;
			}
			_elements.Add(key, value);
		}

		public void Add(KeyValuePair<string, PdfItem?> item)
		{
			Add(item.Key, item.Value);
		}

		public bool TryGetValue(string key, out PdfItem? value)
		{
			return _elements.TryGetValue(key, out value);
		}

		public void CopyTo(KeyValuePair<string, PdfItem?>[] array, int arrayIndex)
		{
			throw new NotImplementedException();
		}
	}

	public sealed class PdfStream
	{
		public class Keys : KeysBase
		{
			[KeyInfo(KeyType.Integer | KeyType.Required)]
			public const string Length = "/Length";

			[KeyInfo(KeyType.NameOrArray | KeyType.Optional)]
			public const string Filter = "/Filter";

			[KeyInfo(KeyType.ArrayOrDictionary | KeyType.Optional)]
			public const string DecodeParms = "/DecodeParms";

			[KeyInfo("1.2", KeyType.String | KeyType.Optional)]
			public const string F = "/F";

			[KeyInfo("1.2", KeyType.NameOrArray | KeyType.Optional)]
			public const string FFilter = "/FFilter";

			[KeyInfo("1.2", KeyType.ArrayOrDictionary | KeyType.Optional)]
			public const string FDecodeParms = "/FDecodeParms";

			[KeyInfo("1.5", KeyType.Integer | KeyType.Optional)]
			public const string DL = "/DL";
		}

		private PdfDictionary _ownerDictionary;

		private byte[]? _value;

		public int Length => _value?.Length ?? 0;

		public byte[] Value
		{
			get
			{
				return _value ?? (_value = Array.Empty<byte>());
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				_value = value;
				_ownerDictionary.Elements.SetInteger("/Length", value.Length);
			}
		}

		public byte[] UnfilteredValue
		{
			get
			{
				byte[] array = null;
				if (_value != null)
				{
					PdfItem pdfItem = _ownerDictionary.Elements["/Filter"];
					if (pdfItem != null)
					{
						PdfItem decodeParms = _ownerDictionary.Elements["/DecodeParms"];
						array = Filtering.Decode(_value, pdfItem, decodeParms);
						if (array == null)
						{
							string s = $"«Cannot decode filter '{pdfItem}'»";
							array = PdfEncoders.RawEncoding.GetBytes(s);
						}
					}
					else
					{
						array = new byte[_value.Length];
						_value.CopyTo(array, 0);
					}
				}
				return array ?? Array.Empty<byte>();
			}
		}

		internal PdfStream(PdfDictionary ownerDictionary)
		{
			_ownerDictionary = ownerDictionary ?? throw new ArgumentNullException("ownerDictionary");
		}

		internal PdfStream(byte[] value, PdfDictionary owner)
			: this(owner)
		{
			_value = value;
		}

		public PdfStream Clone()
		{
			PdfStream pdfStream = (PdfStream)MemberwiseClone();
			pdfStream._ownerDictionary = null;
			if (pdfStream._value != null)
			{
				pdfStream._value = new byte[pdfStream._value.Length];
				_value.CopyTo(pdfStream._value, 0);
			}
			return pdfStream;
		}

		internal void ChangeOwner(PdfDictionary dict)
		{
			_ = _ownerDictionary;
			_ownerDictionary = dict;
			_ownerDictionary.Stream = this;
		}

		public bool TryUnfilter()
		{
			if (_value != null)
			{
				PdfItem pdfItem = _ownerDictionary.Elements["/Filter"];
				if (pdfItem != null)
				{
					PdfItem decodeParms = _ownerDictionary.Elements["/DecodeParms"];
					byte[] array = Filtering.Decode(_value, pdfItem, decodeParms);
					if (array == null)
					{
						return false;
					}
					_ownerDictionary.Elements.Remove("/Filter");
					_ownerDictionary.Elements.Remove("/DecodeParms");
					Value = array;
				}
			}
			return true;
		}

		public void Zip()
		{
			if (_value != null && !_ownerDictionary.Elements.ContainsKey("/Filter"))
			{
				_value = Filtering.FlateDecode.Encode(_value, _ownerDictionary._document.Options.FlateEncodeMode);
				_ownerDictionary.Elements["/Filter"] = new PdfName("/FlateDecode");
				_ownerDictionary.Elements["/Length"] = new PdfInteger(_value.Length);
			}
		}

		public override string ToString()
		{
			if (_value == null)
			{
				return "«null»";
			}
			PdfItem pdfItem = _ownerDictionary.Elements["/Filter"];
			if (pdfItem != null)
			{
				PdfItem decodeParms = _ownerDictionary.Elements["/DecodeParms"];
				byte[] array = Filtering.Decode(_value, pdfItem, decodeParms);
				if (array != null)
				{
					return PdfEncoders.RawEncoding.GetString(array, 0, array.Length);
				}
				throw new NotImplementedException("Unknown filter");
			}
			return PdfEncoders.RawEncoding.GetString(_value, 0, _value.Length);
		}
	}

	internal DictionaryElements? _elements;

	private PdfStream? _stream;

	public DictionaryElements Elements => _elements ?? (_elements = new DictionaryElements(this));

	public PdfStream Stream
	{
		get
		{
			return _stream;
		}
		set
		{
			_stream = value;
		}
	}

	internal virtual DictionaryMeta Meta => null;

	private string DebuggerDisplay => FormattableString.Invariant($"dictionary({ObjectID.DebuggerDisplay},[{Elements.Count}])={_elements?.DebuggerDisplay}");

	public PdfDictionary()
	{
	}

	public PdfDictionary(PdfDocument document)
		: base(document)
	{
	}

	protected PdfDictionary(PdfDictionary dict)
		: base(dict)
	{
		if (dict._elements != null)
		{
			dict._elements.ChangeOwner(this);
		}
		if (dict.Stream != null)
		{
			dict.Stream.ChangeOwner(this);
		}
	}

	public new PdfDictionary Clone()
	{
		return (PdfDictionary)Copy();
	}

	protected override object Copy()
	{
		PdfDictionary pdfDictionary = (PdfDictionary)base.Copy();
		if (pdfDictionary._elements != null)
		{
			pdfDictionary._elements = pdfDictionary._elements.Clone();
			pdfDictionary._elements.ChangeOwner(pdfDictionary);
			PdfName[] keyNames = pdfDictionary._elements.KeyNames;
			foreach (PdfName key in keyNames)
			{
				if (pdfDictionary._elements[key] is PdfObject pdfObject)
				{
					PdfObject value = pdfObject.Clone();
					pdfDictionary._elements[key] = value;
				}
			}
		}
		if (pdfDictionary.Stream != null)
		{
			pdfDictionary.Stream = pdfDictionary.Stream.Clone();
			pdfDictionary.Stream.ChangeOwner(pdfDictionary);
		}
		return pdfDictionary;
	}

	public IEnumerator<KeyValuePair<string, PdfItem?>> GetEnumerator()
	{
		return Elements.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public override string ToString()
	{
		PdfName[] keyNames = Elements.KeyNames;
		List<PdfName> list = new List<PdfName>(keyNames);
		list.Sort(PdfName.Comparer);
		list.CopyTo(keyNames, 0);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<< ");
		PdfName[] array = keyNames;
		foreach (PdfName pdfName in array)
		{
			stringBuilder.Append(pdfName?.ToString() + " " + Elements[pdfName]?.ToString() + " ");
		}
		stringBuilder.Append(">>");
		return stringBuilder.ToString();
	}

	internal override void WriteObject(PdfWriter writer)
	{
		writer.WriteBeginObject(this);
		PdfName[] keyNames = Elements.KeyNames;
		if (_stream != null && writer.EffectiveSecurityHandler != null)
		{
			byte[] bytes = (byte[])_stream.Value.Clone();
			writer.EffectiveSecurityHandler.EncryptStream(ref bytes, this);
			_stream.Value = bytes;
			Elements["/Length"] = new PdfInteger(_stream?.Length ?? 0);
		}
		PdfName[] array = keyNames;
		foreach (PdfName key in array)
		{
			WriteDictionaryElement(writer, key);
		}
		if (Stream != null)
		{
			WriteDictionaryStream(writer);
		}
		writer.WriteEndObject();
	}

	internal virtual void WriteDictionaryElement(PdfWriter writer, PdfName key)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		PdfItem? pdfItem = Elements[key];
		key.WriteObject(writer);
		pdfItem?.WriteObject(writer);
		writer.NewLine();
	}

	internal virtual void WriteDictionaryStream(PdfWriter writer)
	{
		writer.WriteStream(this, (writer.Options & PdfWriterOptions.OmitStream) == PdfWriterOptions.OmitStream);
	}

	public PdfStream CreateStream(byte[] value)
	{
		if (_stream != null)
		{
			throw new InvalidOperationException("The dictionary already has a stream.");
		}
		Stream = new PdfStream(value, this);
		Elements["/Length"] = new PdfInteger(Stream.Length);
		return Stream;
	}
}
