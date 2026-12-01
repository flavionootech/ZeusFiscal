using System.Xml.Serialization;

namespace NFe.Classes.Informacoes.Detalhe.Tributacao
{
    public class gTribSN
    {
        [XmlElement(Order = 1)]
        public gIBSSN gIBSSN { get; set; }

        [XmlElement(Order = 2)]
        public gCBSSN gCBSSN { get; set; }
    }
}
