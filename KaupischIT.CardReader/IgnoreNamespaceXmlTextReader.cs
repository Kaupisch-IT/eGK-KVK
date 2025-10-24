using System.IO;
using System.Xml;

namespace KaupischIT.CardReader
{
	/// <summary>
	/// Ignoriert Namespaces beim Einlesen von XML-Daten
	/// </summary>
	internal class IgnoreNamespaceXmlTextReader : XmlTextReader
	{
		public IgnoreNamespaceXmlTextReader(TextReader reader) : base(reader)
		{
		}

		public override string NamespaceURI => "";
	}
}
