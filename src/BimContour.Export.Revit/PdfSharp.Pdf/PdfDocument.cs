using System;
using System.Diagnostics;
using System.IO;
using Microsoft.Extensions.Logging;
using PdfSharp.Drawing;
using PdfSharp.Events;
using PdfSharp.Fonts;
using PdfSharp.Fonts.Internal;
using PdfSharp.Logging;
using PdfSharp.Pdf.AcroForms;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Internal;
using PdfSharp.Pdf.Security;
using PdfSharp.UniversalAccessibility;

namespace PdfSharp.Pdf;

[DebuggerDisplay("(Name={Name})")]
internal sealed class PdfDocument : PdfObject, IDisposable
{
	[DebuggerDisplay("(ID={ID}, alive={IsAlive})")]
	internal class DocumentHandle(PdfDocument document)
	{
		private readonly WeakReference _weakRef = new WeakReference(document);

		public readonly string ID = document._guid.ToString("B").ToUpper();

		public bool IsAlive => _weakRef.IsAlive;

		public PdfDocument? Target => _weakRef.Target as PdfDocument;

		public override bool Equals(object? obj)
		{
			if (obj is DocumentHandle documentHandle)
			{
				return ID == documentHandle.ID;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return ID.GetHashCode();
		}

		public static bool operator ==(DocumentHandle? left, DocumentHandle? right)
		{
			return left?.Equals(right) ?? ((object)right == null);
		}

		public static bool operator !=(DocumentHandle? left, DocumentHandle? right)
		{
			return !(left == right);
		}
	}

	private DocumentEvents? _documentEvents;

	private RenderEvents? _renderEvents;

	private static int _nameCount;

	private PdfDocumentOptions? _options;

	private PdfDocumentSettings? _settings;

	internal int _version;

	internal long _fileSize;

	private readonly Guid _guid = Guid.NewGuid();

	private DocumentHandle? _handle;

	private PdfDocumentInformation? _info;

	private PdfCustomValues? _customValues;

	private PdfPages? _pages;

	internal PdfSecuritySettings? _securitySettings;

	private PdfFontTable? _fontTable;

	private PdfImageTable? _imageTable;

	private PdfFormXObjectTable? _formTable;

	private PdfExtGStateTable? _extGStateTable;

	private PdfFontDescriptorCache? _pdfFontDescriptorCache;

	private PdfCatalog? _catalog;

	private PdfInternals? _internals;

	internal Lexer? _lexer;

	internal DateTime _creation;

	[ThreadStatic]
	private static ThreadLocalStorage? tls;

	internal DocumentState _state;

	internal PdfDocumentOpenMode _openMode;

	internal UAManager? _uaManager;

	public object? Tag { get; set; }

	public DocumentEvents Events => _documentEvents ?? (_documentEvents = new DocumentEvents());

	public RenderEvents RenderEvents => _renderEvents ?? (_renderEvents = new RenderEvents());

	internal string Name { get; set; } = NewName();

	internal bool CanModify => _openMode == PdfDocumentOpenMode.Modify;

	public PdfDocumentOptions Options => _options ?? (_options = new PdfDocumentOptions(this));

	public PdfDocumentSettings Settings => _settings ?? (_settings = new PdfDocumentSettings(this));

	public int Version
	{
		get
		{
			return _version;
		}
		set
		{
			EnsureNotYetSaved();
			if (!CanModify)
			{
				throw new InvalidOperationException(PSSR.CannotModify);
			}
			if ((value < 12 || value > 20) ? true : false)
			{
				throw new ArgumentException(PSSR.InvalidVersionNumber, "value");
			}
			_version = value;
		}
	}

	public int PageCount
	{
		get
		{
			EnsureNotYetSaved();
			if (CanModify)
			{
				return Pages.Count;
			}
			return ((PdfDictionary)Catalog.Elements.GetObject("/Pages"))?.Elements.GetInteger("/Count") ?? 0;
		}
	}

	public long FileSize => _fileSize;

	public string FullPath { get; internal set; } = "";

	public Guid Guid => _guid;

	internal DocumentHandle Handle => _handle ?? (_handle = new DocumentHandle(this));

	public bool IsImported => (_state & DocumentState.Imported) != 0;

	public bool IsReadOnly => _openMode != PdfDocumentOpenMode.Modify;

	public PdfDocumentInformation Info => _info ?? (_info = Trailer.Info);

	public PdfCustomValues? CustomValues
	{
		get
		{
			return _customValues ?? (_customValues = PdfCustomValues.Get(Catalog.Elements));
		}
		set
		{
			EnsureNotYetSaved();
			if (value != null)
			{
				throw new ArgumentException("Only null is allowed to clear all custom values.");
			}
			PdfCustomValues.Remove(Catalog.Elements);
			_customValues = null;
		}
	}

	public PdfPages Pages => _pages ?? (_pages = Catalog.Pages);

	public PdfPageLayout PageLayout
	{
		get
		{
			return Catalog.PageLayout;
		}
		set
		{
			if (!CanModify)
			{
				throw new InvalidOperationException(PSSR.CannotModify);
			}
			Catalog.PageLayout = value;
		}
	}

	public PdfPageMode PageMode
	{
		get
		{
			return Catalog.PageMode;
		}
		set
		{
			if (!CanModify)
			{
				throw new InvalidOperationException(PSSR.CannotModify);
			}
			Catalog.PageMode = value;
		}
	}

	public PdfViewerPreferences ViewerPreferences => Catalog.ViewerPreferences;

	public PdfOutlineCollection Outlines => Catalog.Outlines;

	public PdfAcroForm AcroForm => Catalog.AcroForm;

	public string Language
	{
		get
		{
			return Catalog.Language;
		}
		set
		{
			Catalog.Language = value;
		}
	}

	public PdfSecuritySettings SecuritySettings => _securitySettings ?? (_securitySettings = new PdfSecuritySettings(this));

	internal PdfFontTable FontTable => _fontTable ?? (_fontTable = new PdfFontTable(this));

	internal PdfImageTable ImageTable => _imageTable ?? (_imageTable = new PdfImageTable(this));

	internal PdfFormXObjectTable FormTable => _formTable ?? (_formTable = new PdfFormXObjectTable(this));

	internal PdfExtGStateTable ExtGStateTable => _extGStateTable ?? (_extGStateTable = new PdfExtGStateTable(this));

	internal PdfFontDescriptorCache PdfFontDescriptorCache => _pdfFontDescriptorCache ?? (_pdfFontDescriptorCache = new PdfFontDescriptorCache(this));

	internal PdfCatalog Catalog => _catalog ?? (_catalog = Trailer.Root);

	public new PdfInternals Internals => _internals ?? (_internals = new PdfInternals(this));

	public PdfStandardSecurityHandler SecurityHandler => Trailer.SecurityHandler;

	internal PdfStandardSecurityHandler? EffectiveSecurityHandler => Trailer.EffectiveSecurityHandler;

	internal PdfTrailer Trailer { get; set; }

	internal PdfCrossReferenceTable IrefTable { get; set; }

	internal Stream? OutStream { get; set; }

	internal static ThreadLocalStorage Tls => tls ?? (tls = new ThreadLocalStorage());

	public PdfDocument()
	{
		PdfSharpLogHost.Logger.PdfDocumentCreated(Name);
		_creation = DateTime.Now;
		_state = DocumentState.Created;
		_version = 17;
		Initialize();
		Info.CreationDate = _creation;
	}

	public PdfDocument(string outputFilename)
		: this()
	{
		OutStream = new FileStream(outputFilename, FileMode.Create);
	}

	public PdfDocument(Stream outputStream)
	{
		_creation = DateTime.Now;
		_state = DocumentState.Created;
		_version = 14;
		Initialize();
		Info.CreationDate = _creation;
		OutStream = outputStream;
	}

	internal PdfDocument(Lexer lexer)
	{
		_creation = DateTime.Now;
		_state = DocumentState.Imported;
		IrefTable = new PdfCrossReferenceTable(this);
		_lexer = lexer;
	}

	private void Initialize()
	{
		_fontTable = new PdfFontTable(this);
		_imageTable = new PdfImageTable(this);
		Trailer = new PdfTrailer(this);
		IrefTable = new PdfCrossReferenceTable(this);
		Trailer.CreateNewDocumentIDs();
	}

	~PdfDocument()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (_state != DocumentState.Disposed && disposing && OutStream != null)
		{
			((IDisposable)OutStream).Dispose();
		}
		_state = DocumentState.Disposed | DocumentState.Saved;
	}

	private static string NewName()
	{
		int num = ++_nameCount;
		return "Document #" + num;
	}

	public void Close()
	{
		if (!CanModify)
		{
			throw new InvalidOperationException(PSSR.CannotModify);
		}
		if (OutStream != null)
		{
			EnsureNotYetSaved();
			PdfStandardSecurityHandler effectiveSecurityHandler = SecuritySettings.EffectiveSecurityHandler;
			PdfWriter pdfWriter = new PdfWriter(OutStream, effectiveSecurityHandler);
			try
			{
				DoSave(pdfWriter);
			}
			finally
			{
				pdfWriter.Close();
			}
		}
	}

	public void Save(string path)
	{
		EnsureNotYetSaved();
		if (!CanModify)
		{
			throw new InvalidOperationException(PSSR.CannotModify);
		}
		using Stream stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
		Save(stream);
	}

	public void Save(Stream stream, bool closeStream)
	{
		EnsureNotYetSaved();
		if (!CanModify)
		{
			throw new InvalidOperationException(PSSR.CannotModify);
		}
		string message = "";
		if (!CanSave(ref message))
		{
			throw new PdfSharpException(message);
		}
		PdfStandardSecurityHandler effectiveSecurityHandler = SecuritySettings.EffectiveSecurityHandler;
		PdfWriter pdfWriter = null;
		try
		{
			pdfWriter = new PdfWriter(stream, effectiveSecurityHandler);
			DoSave(pdfWriter);
		}
		finally
		{
			if (stream != null)
			{
				if (closeStream)
				{
					stream.Close();
				}
				else if (stream != null && stream.CanRead && stream.CanSeek)
				{
					stream.Position = 0L;
				}
			}
			pdfWriter?.Close(closeStream);
		}
	}

	public void Save(Stream stream)
	{
		Save(stream, closeStream: false);
	}

	private void DoSave(PdfWriter writer)
	{
		PdfSharpLogHost.Logger.PdfDocumentSaved(Name);
		if (_pages == null || _pages.Count == 0)
		{
			if (OutStream != null)
			{
				throw new InvalidOperationException("Cannot save a PDF document with no pages. Do not use \"public PdfDocument(string filename)\" or \"public PdfDocument(Stream outputStream)\" if you want to open an existing PDF document from a file or stream; use PdfReader.Open() for that purpose.");
			}
			throw new InvalidOperationException("Cannot save a PDF document with no pages.");
		}
		try
		{
			if (Trailer is PdfCrossReferenceStream trailer)
			{
				Trailer = new PdfTrailer(trailer);
			}
			PdfStandardSecurityHandler pdfStandardSecurityHandler = _securitySettings?.EffectiveSecurityHandler;
			if (pdfStandardSecurityHandler != null)
			{
				if (pdfStandardSecurityHandler.Reference == null)
				{
					IrefTable.Add(pdfStandardSecurityHandler);
				}
				Trailer.Elements["/Encrypt"] = _securitySettings.SecurityHandler.Reference;
			}
			else
			{
				Trailer.Elements.Remove("/Encrypt");
			}
			PrepareForSave();
			pdfStandardSecurityHandler?.PrepareForWriting();
			writer.WriteFileHeader(this);
			PdfReference[] allReferences = IrefTable.AllReferences;
			int num = allReferences.Length;
			for (int i = 0; i < num; i++)
			{
				PdfReference obj = allReferences[i];
				obj.Position = writer.Position;
				obj.Value.WriteObject(writer);
			}
			long position = writer.Position;
			IrefTable.WriteObject(writer);
			writer.WriteRaw("trailer\n");
			Trailer.Elements.SetInteger("/Size", num + 1);
			Trailer.WriteObject(writer);
			writer.WriteEof(this, position);
		}
		finally
		{
			writer?.Stream.Flush();
			_state |= DocumentState.Saved;
		}
	}

	internal override void PrepareForSave()
	{
		PdfDocumentInformation info = Info;
		if (info.Elements["/Creator"] == null)
		{
			info.Creator = PdfSharpProductVersionInformation.Producer;
		}
		string creator = PdfSharpProductVersionInformation.Creator;
		string text = info.Producer;
		if (text.Length == 0)
		{
			text = creator;
		}
		else if (!text.StartsWith("PDFsharp", StringComparison.Ordinal))
		{
			text = creator + " (Original: " + text + ")";
		}
		info.Elements.SetString("/Producer", text);
		_fontTable?.PrepareForSave();
		Catalog.PrepareForSave();
		int num = IrefTable.Compact();
		if (num != 0 && PdfSharpLogHost.Logger.IsEnabled(LogLevel.Information))
		{
			PdfSharpLogHost.Logger.LogInformation($"\"PrepareForSave: Number of deleted unreachable objects: {num}");
		}
		IrefTable.Renumber();
		Catalog.Elements.SetReference("/Metadata", new PdfMetadata(this));
	}

	public bool CanSave(ref string message)
	{
		if (!SecuritySettings.CanSave(ref message))
		{
			return false;
		}
		if ((_state & DocumentState.Saved) != 0)
		{
			return false;
		}
		return true;
	}

	internal bool HasVersion(string version)
	{
		return string.CompareOrdinal(Catalog.Version, version) >= 0;
	}

	public bool SetRequiredVersion(int requiredVersion)
	{
		EnsureNotYetSaved();
		if (requiredVersion > Version && CanModify)
		{
			Version = requiredVersion;
			return true;
		}
		return false;
	}

	internal Exception DocumentNotImported()
	{
		return new InvalidOperationException("Document not imported.");
	}

	public void AddCharacters(XFont font, string chars)
	{
		PdfFont orCreateFont = FontTable.GetOrCreateFont(font.GlyphTypeface, FontType.Type0Unicode);
		int[] codePoints = UnicodeHelper.Utf32FromString(chars, coerceAnsi: false, 63);
		CodePointGlyphIndexPair[] codePoints2 = font.OpenTypeDescriptor.GlyphIndicesFromCodePoints(codePoints);
		orCreateFont.AddChars(codePoints2);
	}

	public PdfPage AddPage()
	{
		EnsureNotYetSaved();
		if (!CanModify)
		{
			throw new InvalidOperationException(PSSR.CannotModify);
		}
		return Catalog.Pages.Add();
	}

	public PdfPage AddPage(PdfPage page)
	{
		EnsureNotYetSaved();
		if (!CanModify)
		{
			throw new InvalidOperationException(PSSR.CannotModify);
		}
		return Catalog.Pages.Add(page);
	}

	public PdfPage InsertPage(int index)
	{
		EnsureNotYetSaved();
		if (!CanModify)
		{
			throw new InvalidOperationException(PSSR.CannotModify);
		}
		return Catalog.Pages.Insert(index);
	}

	public PdfPage InsertPage(int index, PdfPage page)
	{
		EnsureNotYetSaved();
		if (!CanModify)
		{
			throw new InvalidOperationException(PSSR.CannotModify);
		}
		return Catalog.Pages.Insert(index, page);
	}

	public void AddNamedDestination(string destinationName, int destinationPage, PdfNamedDestinationParameters parameters)
	{
		Internals.Catalog.Names.AddNamedDestination(destinationName, destinationPage, parameters);
	}

	public void AddEmbeddedFile(string name, string path)
	{
		FileStream stream = new FileStream(path, FileMode.Open);
		AddEmbeddedFile(name, stream);
	}

	public void AddEmbeddedFile(string name, Stream stream)
	{
		Internals.Catalog.Names.AddEmbeddedFile(name, stream);
	}

	public void Flatten()
	{
		for (int i = 0; i < AcroForm.Fields.Count; i++)
		{
			AcroForm.Fields[i].ReadOnly = true;
		}
	}

	internal void OnExternalDocumentFinalized(DocumentHandle handle)
	{
		tls?.DetachDocument(handle);
		_formTable?.DetachDocument(handle);
	}

	internal void EnsureNotYetSaved()
	{
		if ((_state & DocumentState.Saved) == 0)
		{
			return;
		}
		throw new InvalidOperationException("The document was already saved and cannot be modified anymore. Saving a document converts its in memory representation into a PDF file or stream. This can only be done once. After that process the in memory representation is outdated and protected against further modification.");
	}
}
