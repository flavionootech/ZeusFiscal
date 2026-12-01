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

    public class gIBSSN
    {
        [XmlElement(Order = 1)]
        public decimal pIBSSN { get; set; }

        [XmlElement(Order = 2)]
        public decimal vIBSSN { get; set; }
    }

    public class gCBSSN
    {
        [XmlElement(Order = 1)]
        public decimal pCBSSN { get; set; }

        [XmlElement(Order = 2)]
        public decimal vCBSSN { get; set; }
    }
}
