using System.Xml.Serialization;

namespace NFe.Classes.Informacoes.Detalhe.Tributacao
{
    public class gCBSSN
    {
        [XmlElement(Order = 1)]
        public decimal pCBSSN { get; set; }

        [XmlElement(Order = 2)]
        public decimal vCBSSN { get; set; }
    }
}
